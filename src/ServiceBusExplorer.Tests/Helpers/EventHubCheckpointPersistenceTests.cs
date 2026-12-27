using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using EventHubsModelFactory = Azure.Messaging.EventHubs.EventHubsModelFactory;
using Microsoft.ServiceBus.Messaging;
using Newtonsoft.Json;
using ServiceBusExplorer.Controls;
using ServiceBusExplorer.Forms;
using ServiceBusExplorer.Helpers;
using ServiceBusExplorer.UIHelpers;
using Xunit;

namespace ServiceBusExplorer.Tests.Helpers
{
    [CollectionDefinition("Checkpoint file", DisableParallelization = true)]
    public class CheckpointFileCollection { }

    [Collection("Checkpoint file")]
    public class EventHubCheckpointPersistenceTests : IDisposable
    {
        private readonly string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        private readonly Dictionary<string, object> saved = new Dictionary<string, object>();
        private readonly Dictionary<string, EventProcessorCheckpointInfo> savedMap;
        private string FilePath => Path.Combine(directory, "checkpoints.json");
        private static FieldInfo Field(string name) => typeof(EventProcessorCheckpointHelper)
            .GetField(name, BindingFlags.NonPublic | BindingFlags.Static);
        private static Dictionary<string, EventProcessorCheckpointInfo> Map =>
            (Dictionary<string, EventProcessorCheckpointInfo>)Field("mapDictionary").GetValue(null);

        public EventHubCheckpointPersistenceTests()
        {
            Directory.CreateDirectory(directory);
            foreach (var name in new[] { "filePath", "itemList", "canWriteCheckpoints", "pendingSanitizedWrite", "lastReadHash", "lastReadLeases", "lastReadGroups", "pendingReaderChecks" })
                saved[name] = Field(name).GetValue(null);
            savedMap = new Dictionary<string, EventProcessorCheckpointInfo>(Map);
            Map.Clear();
            Field("filePath").SetValue(null, FilePath);
            Field("itemList").SetValue(null, null);
            Field("canWriteCheckpoints").SetValue(null, false);
            Field("pendingSanitizedWrite").SetValue(null, false);
            Field("lastReadHash").SetValue(null, null);
            Field("lastReadLeases").SetValue(null, null);
            Field("lastReadGroups").SetValue(null, null);
            Field("pendingReaderChecks").SetValue(null, null);
        }

        [Theory]
        [InlineData("Endpoint=sb://synthetic.servicebus.windows.net/", "synthetic.servicebus.windows.net")]
        [InlineData("HostName=synthetic.azure-devices.net", "legacy-iot:synthetic.azure-devices.net")]
        public void ReadAndSaveMergeEveryPartitionWithStableHighestSequence(string prefix, string identity)
        {
            var first = Item(prefix + ";SharedAccessKeyName=one;SharedAccessKey=synthetic-one",
                ("0", 5, "50"), ("1", 7, "70"), ("2", 9, "90"));
            var second = Item(prefix + ";SharedAccessKeyName=two;SharedAccessKey=synthetic-two",
                ("0", 8, "80"), ("3", 4, "40"), ("2", 9, "90"));
            string previous = null;
            foreach (var records in new[] { new[] { first, second }, new[] { second, first } })
            {
                File.WriteAllText(FilePath, JsonConvert.SerializeObject(records));
                EventProcessorCheckpointHelper.ReadCheckpoints();
                var leases = EventProcessorCheckpointHelper.GetLease(identity, "hub", "$Default");
                Assert.Equal(4, leases.Count);
                Assert.Equal(8, leases["0"].SequenceNumber);
                Assert.Equal("70", leases["1"].Offset);
                Assert.Equal("40", leases["3"].Offset);
                Assert.Equal("90", leases["2"].Offset);
                var snapshot = JsonConvert.SerializeObject(leases.OrderBy(pair => pair.Key));
                if (previous != null) Assert.Equal(previous, snapshot);
                previous = snapshot;
                EventProcessorCheckpointHelper.WriteCheckpoints();
                var text = File.ReadAllText(FilePath);
                Assert.DoesNotContain("SharedAccessKey", text);
                Assert.DoesNotContain("synthetic-one", text);
                Assert.Single(JsonConvert.DeserializeObject<List<EventProcessorCheckpointInfo>>(text));
                EventProcessorCheckpointHelper.ReadCheckpoints();
                Assert.Equal(4, EventProcessorCheckpointHelper.GetLease(identity, "hub", "$Default").Count);
            }
        }

        [Fact]
        public void HighestSequenceIgnoresOlderConflictsAndCollapsesEquivalentCopies()
        {

            const string older = """{"Offset":"10","SequenceNumber":1}""";
            const string otherOlder = """{"Offset":"11","SequenceNumber":1}""";
            const string newest = """{"Offset":"20","SequenceNumber":2,"Meta":{"A":1,"B":[2,3]}}""";
            const string sameNewest = """{"Meta":{"B":[2,3],"A":1},"SequenceNumber":2,"Offset":"20","PartitionId":"0"}""";
            File.WriteAllText(FilePath, "[" + TieRecord(older) + "," + TieRecord(otherOlder) + "," +
                TieRecord(newest) + "," + TieRecord(sameNewest) + "]");

            EventProcessorCheckpointHelper.ReadCheckpoints();
            EventProcessorCheckpointHelper.WriteCheckpoints();

            var saved = Assert.Single(Newtonsoft.Json.Linq.JArray.Parse(File.ReadAllText(FilePath)));
            Assert.Equal("20", (string)saved["leases"]["0"]["Offset"]);
            Assert.Equal(3, (int)saved["leases"]["0"]["Meta"]["B"][1]);
        }

        [Theory]
        [InlineData(false, """{"Offset":"10","SequenceNumber":1,"Meta":{"A":2}}""")]
        [InlineData(true, """{"Offset":"10","SequenceNumber":1,"Meta":{"A":2}}""")]
        [InlineData(false, """{"Offset":"11","SequenceNumber":1,"Meta":{"A":1}}""")]
        [InlineData(true, """{"Offset":"11","SequenceNumber":1,"Meta":{"A":1}}""")]
        [InlineData(false, """{"Offset":"-1","SequenceNumber":1,"Meta":{"A":1}}""")]
        [InlineData(true, """{"Offset":"-1","SequenceNumber":1,"Meta":{"A":1}}""")]
        public void ConflictingNewestCheckpointsRejectLoadWithoutChangingFile(bool reverse, string conflicting)
        {

            const string original = """{"Offset":"10","SequenceNumber":1,"Meta":{"A":1}}""";
            var first = TieRecord(reverse ? conflicting : original);
            var second = TieRecord(reverse ? original : conflicting);
            File.WriteAllText(FilePath, "[" + first + "," + second + "]");
            var before = File.ReadAllBytes(FilePath);

            var error = Assert.Throws<AmbiguousCheckpointException>(EventProcessorCheckpointHelper.ReadCheckpoints);
            Assert.Contains("same sequence number", error.Message);
            EventProcessorCheckpointHelper.WriteCheckpointsOnClose();
            Assert.Equal(before, File.ReadAllBytes(FilePath));
        }

        [Fact]
        public void ConflictIntroducedBeforeSavePreservesFileAndPendingUnrelatedPartition()
        {

            const string original = """{"Offset":"10","SequenceNumber":1}""";
            const string conflicting = """{"Offset":"11","SequenceNumber":1}""";
            var clean = "[" + TieRecord(original) + "]";
            File.WriteAllText(FilePath, clean);
            EventProcessorCheckpointHelper.ReadCheckpoints();
            EventProcessorCheckpointHelper.SetLease("plain", "hub", "group", "1",
                new Lease { PartitionId = "1", SequenceNumber = 2, Offset = "20" });

            File.WriteAllText(FilePath, "[" + TieRecord(original) + "," + TieRecord(conflicting) + "]");
            var before = File.ReadAllBytes(FilePath);
            Assert.Throws<AmbiguousCheckpointException>(EventProcessorCheckpointHelper.WriteCheckpointsOnClose);
            Assert.Equal(before, File.ReadAllBytes(FilePath));
            Assert.Equal("20", EventProcessorCheckpointHelper.GetLease("plain", "hub", "group", "1").Offset);

            File.WriteAllText(FilePath, clean);
            EventProcessorCheckpointHelper.WriteCheckpointsOnClose();
            var saved = Assert.Single(Newtonsoft.Json.Linq.JArray.Parse(File.ReadAllText(FilePath)));
            Assert.Equal("10", (string)saved["leases"]["0"]["Offset"]);
            Assert.Equal("20", (string)saved["leases"]["1"]["Offset"]);
        }

        private static string TieRecord(string lease) =>
            """{"namespace":"plain","eventHub":"hub","consumerGroup":"group","leases":{"0":""" + lease + "}}";

        [Fact]
        public void RemovedIdentitiesPersistAsEmptyArrayAndClearOldMap()
        {
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { Item("plain", ("0", 1, "1")) }));
            EventProcessorCheckpointHelper.ReadCheckpoints();
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { Item("SharedAccessKey=synthetic", ("0", 2, "2")) }));
            EventProcessorCheckpointHelper.ReadCheckpoints();
            Assert.Null(EventProcessorCheckpointHelper.GetLease("plain", "hub", "$Default"));
            EventProcessorCheckpointHelper.WriteCheckpoints();
            Assert.Equal("[]", File.ReadAllText(FilePath));
        }

        [Fact]
        public void FailedReadDoesNotOverwriteFileEvenAfterEarlierSuccessfulRead()
        {
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { Item("plain", ("0", 1, "1")) }));
            EventProcessorCheckpointHelper.ReadCheckpoints();
            File.WriteAllText(FilePath, "invalid synthetic json");
            Assert.ThrowsAny<JsonException>(() => EventProcessorCheckpointHelper.ReadCheckpoints());
            EventProcessorCheckpointHelper.WriteCheckpoints();
            Assert.Equal("invalid synthetic json", File.ReadAllText(FilePath));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async System.Threading.Tasks.Task FileDisabledCheckpointingRetainsLeasesWithoutPersisting(bool existingFile)
        {
            if (existingFile) File.WriteAllText(FilePath, "untouched synthetic file");
            var lease = new Lease { PartitionId = "0", SequenceNumber = 4, Offset = "4" };
            EventProcessorCheckpointHelper.SetLease("synthetic", "hub", "$Default", "0", lease);
            await EventProcessorCheckpointHelper.CheckpointAsync("synthetic", "hub", "$Default", lease, "5");
            Assert.Equal("5", EventProcessorCheckpointHelper.GetLease("synthetic", "hub", "$Default", "0").Offset);
            EventProcessorCheckpointHelper.WriteCheckpoints();
            Assert.Throws<IOException>(EventProcessorCheckpointHelper.WriteCheckpointsOnClose);
            if (existingFile) Assert.Equal("untouched synthetic file", File.ReadAllText(FilePath));
            else Assert.False(File.Exists(FilePath));
            Assert.False((bool)Field("canWriteCheckpoints").GetValue(null));
            EventProcessorCheckpointHelper.SetLease("synthetic", "hub", "$Default", "0", null);
            Assert.Null(EventProcessorCheckpointHelper.GetLease("synthetic", "hub", "$Default", "0").Offset);
        }

        [Fact]
        public void NeverLoadedFileIsNotOverwritten()
        {
            File.WriteAllText(FilePath, "untouched synthetic file");
            EventProcessorCheckpointHelper.WriteCheckpoints();
            Assert.Equal("untouched synthetic file", File.ReadAllText(FilePath));
        }

        [Fact]
        public void MissingFileAllowsNewCheckpointsWithoutCreatingAnEmptyFile()
        {
            EventProcessorCheckpointHelper.ReadCheckpoints();
            EventProcessorCheckpointHelper.WriteCheckpoints();
            Assert.False(File.Exists(FilePath));
            EventProcessorCheckpointHelper.SetLease("plain", "hub", "$Default", "0", new Lease { PartitionId = "0", SequenceNumber = 3, Offset = "3" });
            EventProcessorCheckpointHelper.WriteCheckpoints();
            Assert.Single(JsonConvert.DeserializeObject<List<EventProcessorCheckpointInfo>>(File.ReadAllText(FilePath)));
        }

        [Fact]
        public void FrameworkRequiresConsentBeforeStartingAnyPartitionWithAnAmbiguousShortKey()
        {
            const string host = "sample.servicebus.windows.net";
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[]
            {
                Item("sample", ("0", 99, "990"), ("1", 4, "40"), ("2", 3, "30")),
                Item(host, ("0", 2, "20"), ("1", 5, "50"))
            }));
            EventProcessorCheckpointHelper.ReadCheckpoints();
            var before = File.ReadAllBytes(FilePath);
            var status = new List<string>();
            var prompts = new List<string>();
            IReadOnlyDictionary<string, EventProcessorCheckpointHelper.ReaderCheckpoint> Resolve(Func<string, DialogResult> confirm) =>
                PartitionListenerControl.ResolveCheckpointNamespaces(host, "sample", "hub", "$Default",
                    new[] { "0", "1", "2", "3" }, confirm, status.Add);

            Assert.Null(Resolve(null));
            Assert.Contains("No reader started", Assert.Single(status));
            status.Clear();
            Assert.Null(Resolve(question => { prompts.Add(question); return DialogResult.Cancel; }));
            Assert.Contains("No reader started", Assert.Single(status));
            status.Clear();
            var prompt = Assert.Single(prompts);
            Assert.Contains("'sample'", prompt);
            Assert.Contains(host + "/hub", prompt);
            Assert.Contains("group $Default, partitions 0, 2)", prompt);
            var confirmed = Resolve(_ => DialogResult.Yes);
            Assert.Equal("sample", confirmed["0"].Namespace);
            Assert.Equal(host, confirmed["1"].Namespace);
            Assert.Equal("sample", confirmed["2"].Namespace);
            Assert.Equal(host, confirmed["3"].Namespace);
            var declined = Resolve(_ => DialogResult.No);
            Assert.All(declined.Values, reader => Assert.Equal(host, reader.Namespace));
            Assert.Equal(Azure.Messaging.EventHubs.Consumer.EventPosition.Earliest, declined["2"].OpenFrameworkReader().StartingPosition);
            var exact = PartitionListenerControl.ResolveCheckpointNamespaces(host, "sample", "hub", "$Default",
                new[] { "1", "3" }, _ => throw new InvalidOperationException(), status.Add);
            Assert.All(exact.Values, reader => Assert.Equal(host, reader.Namespace));
            var explicitStartOrIoT = PartitionListenerControl.ResolveCheckpointNamespaces(host, null, "hub", "$Default",
                new[] { "0", "2" }, _ => throw new InvalidOperationException(), status.Add);
            Assert.All(explicitStartOrIoT.Values, reader => Assert.Equal(host, reader.Namespace));
            Assert.Empty(status);
            Assert.Equal(before, File.ReadAllBytes(FilePath));
        }

        [Fact]
        public async System.Threading.Tasks.Task FrameworkResumesPilotHostAndSavesBackToTheSelectedPartitionIdentity()
        {
            const string host = "sample.servicebus.windows.net";
            string Select(string name, string legacy, string id) =>
                EventProcessorCheckpointHelper.GetCheckpointNamespace(name, legacy, "hub", "$Default", id);
            // The pilot uses the full host for new entries. The old short key may refer to a different cloud.
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[]
            {
                Item("sample", ("0", 1, "10"), ("1", 4, "40")), Item(host, ("0", 2, "20"))
            }));
            EventProcessorCheckpointHelper.ReadCheckpoints();
            var ns = Select(host, "sample", "0");
            Assert.Equal(host, ns);
            Assert.Equal("sample", Select(host, "sample", "1"));
            Assert.Equal(host, Select(host, null, "1")); // IoT uses the Event Hubs-compatible host only.
            Assert.Equal(host, Select(host, "sample", "2"));
            const string other = "sample.servicebus.chinacloudapi.cn";
            Assert.Equal(other, Select(other, null, "0"));
            Assert.Equal(host, Select(host, "unrelated", "1"));
            var lease = EventProcessorCheckpointHelper.GetLease(ns, "hub", "$Default", "0");
            Assert.Equal(Azure.Messaging.EventHubs.Consumer.EventPosition.FromOffset("20", false),
                EventHubCheckpointIdentity.ResumeAfter(lease));
            await EventProcessorCheckpointHelper.CheckpointAsync(ns, "hub", "$Default", lease, "30");
            EventProcessorCheckpointHelper.WriteCheckpoints();
            EventProcessorCheckpointHelper.ReadCheckpoints();
            Assert.Equal("30", EventProcessorCheckpointHelper.GetLease(host, "hub", "$Default", "0").Offset);
            Assert.Equal("10", EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "0").Offset);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void PartialSaveRebasesOnlyCommittedPartitionsAndAllowsAnotherAdvance(bool interactive)
        {
            const string host = "sample.servicebus.windows.net";
            void External(string conflict, string independent) => File.WriteAllText(FilePath, JsonConvert.SerializeObject(
                new[] { Item(host, ("0", 1, conflict), ("1", 1, independent)) }));
            Lease Local(string id) => EventProcessorCheckpointHelper.GetLease(host, "hub", "$Default", id);
            string Disk(string id) => Assert.Single(JsonConvert.DeserializeObject<List<EventProcessorCheckpointInfo>>(
                File.ReadAllText(FilePath))).Leases[id].Offset;
            void Advance(string value) => EventProcessorCheckpointHelper.WriteCheckpoint(host, "hub", "$Default",
                new Lease { PartitionId = "1", Offset = value, SequenceNumber = 1 });

            External("base", "10");
            EventProcessorCheckpointHelper.ReadCheckpoints();
            Local("0").Offset = "pending";
            External("external", "10");
            if (interactive) Advance("20");
            else
            {
                Local("1").Offset = "20";
                Assert.Throws<IOException>(EventProcessorCheckpointHelper.WriteCheckpoints);
            }
            Assert.Equal("20", Disk("1"));
            Assert.Equal("20", Local("1").Offset);
            Advance("30");
            Assert.Equal("30", Disk("1"));
            Assert.Equal("30", Local("1").Offset);
            Assert.Equal("external", Disk("0"));
            Assert.Equal("pending", Local("0").Offset);
            Assert.Throws<IOException>(EventProcessorCheckpointHelper.WriteCheckpoints);
            External("external", "40");
            Assert.ThrowsAny<IOException>(() => Advance("50"));
            Assert.Equal("40", Disk("1"));
            Assert.Equal("30", Local("1").Offset);
            Assert.Equal("pending", Local("0").Offset);
        }

        [Fact]
        public void HubCaseMatchesWithoutCombiningCloudsGroupsOrAmbiguousSavedVariants()
        {
            const string host = "sample.servicebus.windows.net";
            var first = Item(host, ("0", 1, "10"));
            first.EventHub = "Orders";
            var other = Item(host, ("0", 2, "20"));
            other.EventHub = "orders";
            other.ConsumerGroup = "$default";
            var cloud = Item("sample.servicebus.chinacloudapi.cn", ("0", 3, "30"));
            cloud.EventHub = "orders";
            void Save() => File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { first, other, cloud }));
            Save();
            EventProcessorCheckpointHelper.ReadCheckpoints();
            Lease Get(string ns, string group) => EventProcessorCheckpointHelper.GetLease(ns, "ORDERS", group, "0");
            Assert.Equal("10", Get(host, "$Default").Offset);
            Assert.Equal("20", Get(host, "$default").Offset);
            Assert.Equal("30", Get(cloud.Namespace, "$Default").Offset);
            Get(host, "$Default").Offset = "pending";
            other.ConsumerGroup = "$Default";
            Save();
            var unchanged = File.ReadAllBytes(FilePath);
            Assert.Throws<IOException>(EventProcessorCheckpointHelper.WriteCheckpoints);
            Assert.Throws<IOException>(EventProcessorCheckpointHelper.ReadCheckpoints);
            Assert.Equal("pending", Get(host, "$Default").Offset);
            Assert.Equal(unchanged, File.ReadAllBytes(FilePath));
        }

        [Fact]
        public void FrameworkKeepsUnknownDateTextOnUnrelatedSave()
        {
            const string stamp = "2025-01-02T03:04:05.1234000+05:30";
            var data = new[] { Item("sample", ("0", 1, "10"), ("1", 1, "20")) };
            var json = Newtonsoft.Json.Linq.JArray.FromObject(data);
            json[0]["leases"]["0"]["Future"] = new Newtonsoft.Json.Linq.JObject { ["Time"] = stamp };
            File.WriteAllText(FilePath, json.ToString());
            EventProcessorCheckpointHelper.ReadCheckpoints();
            EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "1").Offset = "30";
            EventProcessorCheckpointHelper.WriteCheckpoints();
            Assert.Contains(stamp, File.ReadAllText(FilePath));
        }

        [Theory]
        [InlineData(11)]
        [InlineData(13)] // A higher sequence does not prove the reader saw the new baseline.
        public async System.Threading.Tasks.Task ListenerRefreshCannotAuthorizeAStalePendingBatch(int pending)
        {
            const string host = "sample.servicebus.windows.net";
            void External(int sequence) => File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[]
            {
                Item(host, ("0", sequence, sequence.ToString()), ("1", 20, "20"))
            }));
            EventHubCheckpointBatch Open(string id) => new EventHubCheckpointBatch(2, TimeSpan.FromHours(1),
                EventProcessorCheckpointHelper.OpenReaderCheckpoint(host, "hub", "$Default", id).CheckpointAsync);
            Lease Position(string id, int sequence) =>
                new Lease { PartitionId = id, SequenceNumber = sequence, Offset = sequence.ToString() };

            External(10);
            EventProcessorCheckpointHelper.ReadCheckpoints();
            var stale = Open("0");
            var independent = Open("1");
            await stale.ProcessedAsync(Position("0", pending), true);
            await independent.ProcessedAsync(Position("1", 21), true);
            Assert.Equal("10", EventProcessorCheckpointHelper.GetLease(host, "hub", "$Default", "0").Offset);

            External(12);
            Assert.NotNull(PartitionListenerControl.ResolveCheckpointNamespaces(host, "sample", "hub", "$Default",
                new[] { "1" }, _ => throw new InvalidOperationException(), _ => throw new InvalidOperationException(),
                refreshFromFile: true));
            Assert.Equal("12", EventProcessorCheckpointHelper.GetLease(host, "hub", "$Default", "0").Offset);
            await Assert.ThrowsAnyAsync<IOException>(() => stale.FlushAsync(true));
            await independent.FlushAsync(true);
            EventProcessorCheckpointHelper.WriteCheckpoints();
            Assert.Equal("21", EventProcessorCheckpointHelper.GetLease(host, "hub", "$Default", "1").Offset);

            await independent.ProcessedAsync(Position("1", 22), true);
            var close = new ListenerShutdownCoordinator();
            close.Register(() => stale.FlushAsync(true)); // The rejected position must not block shutdown.
            close.Register(() => independent.FlushAsync(true));
            await close.StopAndPersistAsync(EventProcessorCheckpointHelper.WriteCheckpointsOnClose, error => throw error);
            Assert.True(close.CanClose);
            var saved = Assert.Single(JsonConvert.DeserializeObject<List<EventProcessorCheckpointInfo>>(File.ReadAllText(FilePath)));
            Assert.Equal("12", saved.Leases["0"].Offset);
            Assert.Equal("22", saved.Leases["1"].Offset);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ConflictingPartitionIdIsRejectedBeforeInstallationOrDuplicateSelection(bool duplicate)
        {
            var original = Item("sample", ("0", 10, "10"), ("1", 20, "20"));
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { original }));
            EventProcessorCheckpointHelper.ReadCheckpoints();

            var invalid = Item("sample", ("0", 9, "9"));
            invalid.Leases["0"].PartitionId = "1";
            var json = Newtonsoft.Json.Linq.JArray.FromObject(duplicate ? new[] { original, invalid } : new[] { invalid });
            json.Last["leases"]["0"]["Future"] = "foreign metadata";
            File.WriteAllText(FilePath, json.ToString());
            var before = File.ReadAllBytes(FilePath);

            Assert.Throws<IOException>(EventProcessorCheckpointHelper.ReadCheckpoints);
            var leases = EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default");
            Assert.Equal("10", leases["0"].Offset);
            Assert.Equal("20", leases["1"].Offset);
            EventProcessorCheckpointHelper.WriteCheckpoints();
            Assert.Equal(before, File.ReadAllBytes(FilePath));
        }

        [Fact]
        public async System.Threading.Tasks.Task OmittedPartitionIdUsesDictionaryKeyForCheckpointUpdates()
        {
            var json = Newtonsoft.Json.Linq.JArray.FromObject(new[] { Item("sample", ("0", 10, "10"), ("1", 20, "20")) });
            ((Newtonsoft.Json.Linq.JObject)json[0]["leases"]["0"]).Remove("PartitionId");
            File.WriteAllText(FilePath, json.ToString());
            EventProcessorCheckpointHelper.ReadCheckpoints();
            var lease = EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "0");
            Assert.Equal("0", lease.PartitionId);
            await EventProcessorCheckpointHelper.CheckpointAsync("sample", "hub", "$Default", lease, "11");
            EventProcessorCheckpointHelper.WriteCheckpoints();
            var saved = Assert.Single(JsonConvert.DeserializeObject<List<EventProcessorCheckpointInfo>>(File.ReadAllText(FilePath)));
            Assert.Equal("11", saved.Leases["0"].Offset);
            Assert.Equal("20", saved.Leases["1"].Offset);
        }

        [Fact]
        public void ConflictingPartitionIdCannotBeInstalledThroughEitherSetter()
        {
            var leases = Item("sample", ("0", 10, "10"), ("1", 20, "20")).Leases;
            EventProcessorCheckpointHelper.SetLease("sample", "hub", "$Default", leases);
            var foreign = new Lease { PartitionId = "1", Offset = "wrong" };
            Assert.Throws<IOException>(() => EventProcessorCheckpointHelper.SetLease("sample", "hub", "$Default", "0", foreign));
            Assert.Throws<IOException>(() => EventProcessorCheckpointHelper.SetLease("sample", "hub", "$Default",
                new Dictionary<string, Lease> { ["0"] = foreign }));
            var current = EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default");
            Assert.Equal("10", current["0"].Offset);
            Assert.Equal("20", current["1"].Offset);
        }

        [Fact]
        public async System.Threading.Tasks.Task ListenerRefreshCannotAdvanceLegacyWhenAFullHostEntryAppears()
        {
            const string host = "sample.servicebus.windows.net";
            var legacy = Item("sample", ("0", 10, "10"));
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { legacy }));
            EventProcessorCheckpointHelper.ReadCheckpoints();
            var reader = EventProcessorCheckpointHelper.OpenReaderCheckpoint("sample", "hub", "$Default", "0", host);
            Assert.Equal(Azure.Messaging.EventHubs.Consumer.EventPosition.FromOffset("10", false), reader.StartingPosition);
            var batch = new EventHubCheckpointBatch(2, TimeSpan.FromHours(1), reader.CheckpointAsync);
            await batch.ProcessedAsync(new Lease { PartitionId = "0", SequenceNumber = 11, Offset = "11" }, true);

            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { legacy, Item(host, ("0", 12, "12")) }));
            var before = File.ReadAllBytes(FilePath);
            EventProcessorCheckpointHelper.ReadCheckpoints();
            await Assert.ThrowsAnyAsync<IOException>(() => batch.FlushAsync(true));
            await batch.FlushAsync(true);
            Assert.Equal("10", EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "0").Offset);
            Assert.Equal("12", EventProcessorCheckpointHelper.GetLease(host, "hub", "$Default", "0").Offset);
            Assert.Equal(before, File.ReadAllBytes(FilePath));
        }

        [Fact]
        public async System.Threading.Tasks.Task MutatedPartitionIdCannotAdvanceOrOverwriteAnotherPartition()
        {
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { Item("sample", ("0", 10, "10"), ("1", 20, "20")) }));
            var before = File.ReadAllBytes(FilePath);
            EventProcessorCheckpointHelper.ReadCheckpoints();
            var lease = EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "0");
            lease.PartitionId = "1"; // GetLease returns a live, mutable object.

            await Assert.ThrowsAsync<IOException>(() =>
                EventProcessorCheckpointHelper.CheckpointAsync("sample", "hub", "$Default", lease, "11"));
            Assert.Equal("20", EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "1").Offset);
            Assert.Throws<IOException>(EventProcessorCheckpointHelper.WriteCheckpoints);
            Assert.Equal(before, File.ReadAllBytes(FilePath));
        }

        [Fact]
        public void FrameworkStartRefreshesOnlyWhenEnabledAndStopsOnConflict()
        {
            const string host = "sample.servicebus.windows.net";
            void Save(string offset) => File.WriteAllText(FilePath, JsonConvert.SerializeObject(
                new[] { Item(host, ("0", 1, offset), ("1", 2, "20")) }));
            Lease Get(string id) => EventProcessorCheckpointHelper.GetLease(host, "hub", "$Default", id);
            var status = new List<string>();
            IReadOnlyDictionary<string, EventProcessorCheckpointHelper.ReaderCheckpoint> Start(bool enabled) =>
                PartitionListenerControl.ResolveCheckpointNamespaces(host, "sample", "hub", "$Default",
                    new[] { "0", "1" }, _ => throw new InvalidOperationException(), status.Add, enabled);
            Save("10");
            EventProcessorCheckpointHelper.ReadCheckpoints();
            Get("1").Offset = "pending";
            Save("15");
            Assert.NotNull(Start(false));
            Assert.Equal("10", Get("0").Offset);
            Assert.NotNull(Start(true));
            Assert.Equal("15", Get("0").Offset);
            Assert.Equal("pending", Get("1").Offset);
            Assert.Empty(status);
            Get("0").Offset = "local";
            Save("private");
            Assert.Null(Start(true));
            Assert.Equal("No reader started. Check checkpoint file access and reconcile changes from other sessions before starting again.",
                Assert.Single(status));
            Assert.Equal("local", Get("0").Offset);
            Assert.Equal("pending", Get("1").Offset);
        }

        [Fact]
        public void TreeListenerRequiresConfirmationForTheLegacyPartition() => RunSta(() =>
        {
            var helper = new ServiceBusHelper((_, __) => { }) { NamespaceUri = new Uri("sb://" + OfflineMetadata.Host) };
            typeof(ServiceBusHelper).GetProperty(nameof(ServiceBusHelper.Namespace)).SetValue(helper, "sample");
            using var listener = new PartitionListenerControl((_, __) => { }, null, null, helper,
                new ConsumerGroupDescription("hub", "$Default"),
                new[] { new PartitionDescription("hub", "0"), new PartitionDescription("hub", "1") },
                new OfflineMetadata());
            CheckListenerIdentity(listener, iotHub: false);
        });

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void DirectListenerUsesConnectionKindForLegacyConfirmation(bool iotHub) => RunSta(() =>
        {
            // Both direct dialogs supply an Event Hubs-compatible endpoint. The flag must reach the listener.
            using var form = new ContainerForm(null, OfflineMetadata.Connection, "hub", "$Default", iotHub, new OfflineMetadata());
            _ = form.Handle;
            try
            {
                var listener = Assert.IsType<PartitionListenerControl>(
                    Assert.Single(form.Controls.Find("PartitionListenerControl", true)));
                CheckListenerIdentity(listener, iotHub);
            }
            finally { form.Close(); }
        });

        private void CheckListenerIdentity(PartitionListenerControl listener, bool iotHub)
        {
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[]
            {
                Item("sample", ("0", 9, "90"), ("1", 4, "40")),
                Item(OfflineMetadata.Host, ("0", 2, "20"))
            }));
            var before = File.ReadAllBytes(FilePath);
            var prompts = new List<string>();
            var messages = new List<string>();
            IReadOnlyDictionary<string, EventProcessorCheckpointHelper.ReaderCheckpoint> Resolve(bool accept) =>
                listener.ResolveListenerCheckpoints(question => { prompts.Add(question); return accept ? DialogResult.Yes : DialogResult.Cancel; },
                    messages.Add, refreshFromFile: true);

            if (!iotHub)
            {
                Assert.Null(Resolve(false));
                Assert.Contains("No reader started", Assert.Single(messages));
                messages.Clear();
                prompts.Clear();
            }
            var keys = Resolve(true);
            Assert.Equal(iotHub ? OfflineMetadata.Host : "sample", keys["0"].Namespace);
            Assert.Equal(iotHub ? OfflineMetadata.Host : "sample", keys["1"].Namespace);
            if (iotHub) Assert.Empty(prompts);
            else
            {
                var question = Assert.Single(prompts);
                Assert.Contains(OfflineMetadata.Host + "/hub", question);
                Assert.Contains("partitions 0, 1)", question);
            }
            Assert.Empty(messages);
            Assert.Equal(before, File.ReadAllBytes(FilePath));
        }

        private sealed class OfflineMetadata : Azure.Messaging.EventHubs.Consumer.EventHubConsumerClient
        {
            internal const string Host = "sample.servicebus.windows.net";
            internal const string Connection = "Endpoint=sb://" + Host + "/;SharedAccessKeyName=fixture;SharedAccessKey=fixture";
            public OfflineMetadata() : base("$Default", Connection, "hub") { }

            public override Task<Azure.Messaging.EventHubs.EventHubProperties> GetEventHubPropertiesAsync(
                CancellationToken cancellationToken = default) =>
                Task.FromResult(EventHubsModelFactory.EventHubProperties("hub", DateTimeOffset.UtcNow, new[] { "0", "1" }));

            public override Task<Azure.Messaging.EventHubs.PartitionProperties> GetPartitionPropertiesAsync(
                string partitionId, CancellationToken cancellationToken = default) =>
                Task.FromResult(EventHubsModelFactory.PartitionProperties("hub", partitionId, false, 0, 1, "1", DateTimeOffset.UtcNow));
        }

        [Fact]
        public void CloseAfterFailedRefreshRefusesToRecreateTheMissingFile()
        {
            // A new partition has no conflicting prior lease. The missing file itself must prevent saving.
            WriteExternal("base", "old");
            EventProcessorCheckpointHelper.ReadCheckpoints();
            EventProcessorCheckpointHelper.SetLease("sample", "hub", "$Default", "2",
                new Lease { PartitionId = "2", Offset = "pending" });
            using (File.Open(FilePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                Assert.Throws<IOException>(EventProcessorCheckpointHelper.ReadCheckpoints);
            File.Delete(FilePath);
            Assert.Throws<IOException>(EventProcessorCheckpointHelper.WriteCheckpointsOnClose);
            Assert.False(File.Exists(FilePath));
            Assert.Equal("pending", EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "2").Offset);
        }

        [Fact]
        public void CanceledCloseKeepsTheMainFormLogPumpRunning()
        {
            WithMainForm(form =>
            {
                var prompts = new List<string>();
                form.CheckpointDiscardConfirmation = question => { prompts.Add(question); return false; };
                var log = Assert.IsType<ListBox>(Assert.Single(form.Controls.Find("lstLog", true)));
                var write = typeof(MainForm).GetMethod("WriteToLog", BindingFlags.NonPublic | BindingFlags.Instance);
                void Queue(string message) => write.Invoke(form, new object[] { message, true });

                Queue("before close");
                PumpUntil(() => log.Items.Cast<string>().Any(line => line.Contains("before close")));
                using (LockAfterFailedRefresh())
                {
                    form.Close();
                    Assert.False(form.IsDisposed);
                    Assert.True(form.Enabled);
                    Assert.Single(prompts);
                    // An already waiting TryTake could deliver one last entry even after cancellation.
                    Queue("after cancel 1");
                    Queue("after cancel 2");
                    PumpUntil(() => log.Items.Cast<string>().Any(line => line.Contains("after cancel 2")));
                    Assert.Contains(log.Items.Cast<string>(), line => line.Contains("after cancel 1"));
                    Assert.DoesNotContain(log.Items.Cast<string>(), line => line.Contains(FilePath));
                }
            });
        }

        [Fact]
        public void RetryCloseReconcilesRepairedFileWithoutLosingPendingOrExternalChanges()
        {
            WithMainForm(form =>
            {
                var prompts = new List<string>();
                form.CheckpointDiscardConfirmation = question => { prompts.Add(question); return false; };
                void AssertVeto(int count)
                {
                    form.Close();
                    Assert.False(form.IsDisposed);
                    Assert.True(form.Enabled);
                    Assert.False(ListenerShutdownCoordinator.Shared.CanClose);
                    Assert.Equal(count, prompts.Count);
                    Assert.Equal("pending", EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "0").Offset);
                }

                using (LockAfterFailedRefresh()) AssertVeto(1);

                // Recovered access alone cannot authorize overwriting another session's change.
                WriteExternal("private-conflict", "external");
                var before = File.ReadAllBytes(FilePath);
                AssertVeto(2);
                Assert.Equal(before, File.ReadAllBytes(FilePath));
                Assert.Contains("changed", prompts[1]);
                Assert.DoesNotContain("private-conflict", prompts[1]);

                WriteExternal("base", "external");
                form.Close(); // No explicit refresh or listener restart.
                Assert.Equal(2, prompts.Count);
                PumpUntil(() => form.IsDisposed);
                var saved = Assert.Single(JsonConvert.DeserializeObject<List<EventProcessorCheckpointInfo>>(
                    File.ReadAllText(FilePath))).Leases;
                Assert.Equal("pending", saved["0"].Offset);
                Assert.Equal("external", saved["1"].Offset);
            });
        }

        [Fact]
        public void CloseRetainsFileFailureCauseButOffersOnlySafeRecoveryGuidance()
        {
            WithMainForm(form =>
            {
                var prompts = new List<string>();
                form.CheckpointDiscardConfirmation = question => { prompts.Add(question); return false; };
                using (LockAfterFailedRefresh())
                {
                    var persist = typeof(MainForm).GetMethod("PersistOnClose", BindingFlags.NonPublic | BindingFlags.Instance);
                    var error = Assert.Throws<TargetInvocationException>(() => persist.Invoke(form, null));
                    var failure = Assert.IsType<IOException>(error.InnerException);
                    var cause = Assert.IsType<IOException>(failure.InnerException);
                    Assert.Equal(32, cause.HResult & 0xffff); // ERROR_SHARING_VIOLATION
                    Assert.DoesNotContain(FilePath, failure.Message);
                    form.Close();
                    var prompt = Assert.Single(prompts);
                    Assert.Contains("locked", prompt, StringComparison.OrdinalIgnoreCase);
                    Assert.DoesNotContain(FilePath, prompt);
                    Assert.DoesNotContain(cause.Message, prompt);

                    var shutdown = new FormClosingEventArgs(System.Windows.Forms.CloseReason.WindowsShutDown, false);
                    typeof(MainForm).GetMethod("MainForm_FormClosing", BindingFlags.NonPublic | BindingFlags.Instance)
                        .Invoke(form, new object[] { form, shutdown });
                    Assert.False(shutdown.Cancel);
                    Assert.Single(prompts);
                    var log = Assert.IsType<ListBox>(Assert.Single(form.Controls.Find("lstLog", true)));
                    var last = log.Items.Cast<string>().Last();
                    Assert.Contains(failure.Message, last);
                    Assert.DoesNotContain(FilePath, last);
                    Assert.DoesNotContain(cause.Message, last);
                }
            });
        }

        private void WriteExternal(string local, string other) => File.WriteAllText(FilePath,
            JsonConvert.SerializeObject(new[] { Item("sample", ("0", 1, local), ("1", 1, other)) }));

        private FileStream LockAfterFailedRefresh()
        {
            WriteExternal("base", "old");
            EventProcessorCheckpointHelper.ReadCheckpoints();
            EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "0").Offset = "pending";
            var held = File.Open(FilePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            try
            {
                Assert.Throws<IOException>(EventProcessorCheckpointHelper.ReadCheckpoints);
                return held;
            }
            catch { held.Dispose(); throw; }
        }

        private static void WithMainForm(Action<MainForm> test) => RunSta(() =>
        {
            const BindingFlags instance = BindingFlags.NonPublic | BindingFlags.Instance;
            var singleton = typeof(MainForm).GetField("mainSingletonMainForm", BindingFlags.NonPublic | BindingFlags.Static);
            var previous = singleton.GetValue(null);
            var task = typeof(ListenerShutdownCoordinator).GetField("closeTask", instance);
            var coordinator = ListenerShutdownCoordinator.Shared;
            var previousTask = task.GetValue(coordinator);
            try
            {
                task.SetValue(coordinator, null);
                // The desktop constructor wires FormClosing without loading saved profiles.
                using var form = (MainForm)Activator.CreateInstance(typeof(MainForm), nonPublic: true);
                typeof(MainForm).GetField("saveMessageToFile", instance).SetValue(form, false);
                typeof(MainForm).GetField("savePropertiesToFile", instance).SetValue(form, false);
                _ = form.Handle;
                typeof(MainForm).GetMethod("StartLog", instance).Invoke(form, null);
                try { test(form); }
                finally { typeof(MainForm).GetMethod("StopLog", instance).Invoke(form, null); }
            }
            finally
            {
                task.SetValue(coordinator, previousTask);
                singleton.SetValue(null, previous);
            }
        });

        private static void PumpUntil(Func<bool> done) =>
            Assert.True(SpinWait.SpinUntil(() => { Application.DoEvents(); return done(); }, TimeSpan.FromSeconds(5)),
                "The expected form or log update did not arrive.");

        private static void RunSta(Action action)
        {
            Exception error = null;
            var thread = new Thread(() =>
            {
                try { action(); }
                catch (Exception ex) { error = ex; }
            }) { IsBackground = true };
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            Assert.True(thread.Join(TimeSpan.FromSeconds(20)), "The desktop test did not finish.");
            if (error != null) ExceptionDispatchInfo.Capture(error).Throw();
        }

        [Fact]
        public async System.Threading.Tasks.Task NormalCloseRetainsConflictsUntilExplicitDiscard()
        {
            void Save(string value) => File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { Item("sample", ("0", 1, value)) }));
            Save("base");
            EventProcessorCheckpointHelper.ReadCheckpoints();
            EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "0").Offset = "pending";
            Save("private");
            var before = File.ReadAllBytes(FilePath);
            var coordinator = new ListenerShutdownCoordinator();
            var prompts = new List<string>();
            System.Threading.Tasks.Task Close(bool discard) => coordinator.StopAndPersistAsync(
                EventProcessorCheckpointHelper.WriteCheckpointsOnClose, _ =>
                    MainForm.ConfirmCheckpointDiscard(question => { prompts.Add(question); return discard; }));
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Close(false));
            Assert.False(coordinator.CanClose);
            Assert.Equal("pending", EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "0").Offset);
            Assert.DoesNotContain("private", Assert.Single(prompts));
            await Close(true);
            Assert.True(coordinator.CanClose);
            Assert.Equal(2, prompts.Count);
            Assert.Equal(before, File.ReadAllBytes(FilePath));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ClosePreservesIndependentUpdatesAndNeverOverwritesAConflictingPartition(bool conflict)
        {
            const string host = "sample.servicebus.windows.net";
            void WriteExternal(int sequence) => File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[]
            {
                Item(host, ("0", sequence, sequence.ToString()), ("1", 1, "1")), Item("other", ("0", sequence, "other"))
            }));
            Lease Get(string id) => EventProcessorCheckpointHelper.GetLease(host, "hub", "$Default", id);

            WriteExternal(1);
            EventProcessorCheckpointHelper.ReadCheckpoints();
            Get("1").Offset = "local";
            if (conflict) Get("0").Offset = "pending";
            WriteExternal(2);
            if (conflict)
            {
                Assert.Throws<IOException>(() => EventProcessorCheckpointHelper.WriteCheckpoints());
                Assert.Equal("pending", Get("0").Offset);
                Assert.Throws<IOException>(EventProcessorCheckpointHelper.ReadCheckpoints);
                Assert.Equal("pending", Get("0").Offset);
                Assert.Throws<IOException>(() => EventProcessorCheckpointHelper.WriteCheckpoints());
                // Explicitly withdraw this edit before adopting the other session's value.
                Get("0").Offset = "1";
            }
            else
            {
                EventProcessorCheckpointHelper.WriteCheckpoints();
                Assert.Equal("2", Get("0").Offset);
                EventProcessorCheckpointHelper.WriteCheckpoints();
            }
            EventProcessorCheckpointHelper.ReadCheckpoints();
            Assert.Equal("2", Get("0").Offset);
            Assert.Equal("local", Get("1").Offset);
            Assert.Equal(2, EventProcessorCheckpointHelper.GetLease("other", "hub", "$Default", "0").SequenceNumber);
            Assert.Single(Directory.GetFiles(directory));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ExplicitGroupRemovalSurvivesUnrelatedChangesWithoutPruningEmptyGroups(bool reloadFirst)
        {
            const string ns = "sample";
            var deleted = Item(ns, ("0", 1, "10"));
            var empty = Item(ns);
            empty.ConsumerGroup = "empty";
            var last = Item(ns, ("0", 1, "10"));
            last.ConsumerGroup = "last";
            var retained = Item(ns);
            retained.ConsumerGroup = "retained";
            void External(int sequence) => File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[]
                { retained, deleted, empty, last, Item("other", ("0", sequence, "external")) }));

            External(1);
            EventProcessorCheckpointHelper.ReadCheckpoints();
            EventProcessorCheckpointHelper.SetLease(ns, "hub", "$Default", null);
            EventProcessorCheckpointHelper.SetLease(ns, "hub", "empty", null);
            EventProcessorCheckpointHelper.SetLease(ns, "hub", "last", "0", null);
            EventProcessorCheckpointHelper.SetLease(ns, "hub", "created", new Dictionary<string, Lease>());
            External(2);
            if (reloadFirst)
            {
                EventProcessorCheckpointHelper.ReadCheckpoints();
                Assert.Null(EventProcessorCheckpointHelper.GetLease(ns, "hub", "$Default"));
                Assert.Null(EventProcessorCheckpointHelper.GetLease(ns, "hub", "empty"));
                External(3);
            }

            EventProcessorCheckpointHelper.WriteCheckpoints();
            var saved = JsonConvert.DeserializeObject<List<EventProcessorCheckpointInfo>>(File.ReadAllText(FilePath));
            Assert.Equal(new[] { "created", "last", "retained" }, saved.Where(item => item.Namespace == ns)
                .Select(item => item.ConsumerGroup).OrderBy(name => name, StringComparer.Ordinal));
            EventProcessorCheckpointHelper.ReadCheckpoints();
            Assert.Null(EventProcessorCheckpointHelper.GetLease(ns, "hub", "$Default"));
            Assert.Null(EventProcessorCheckpointHelper.GetLease(ns, "hub", "empty"));
            Assert.Empty(EventProcessorCheckpointHelper.GetLease(ns, "hub", "last"));
            Assert.Empty(EventProcessorCheckpointHelper.GetLease(ns, "hub", "retained"));
            Assert.Empty(EventProcessorCheckpointHelper.GetLease(ns, "hub", "created"));
            Assert.Equal(reloadFirst ? 3 : 2, EventProcessorCheckpointHelper.GetLease("other", "hub", "$Default", "0").SequenceNumber);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void GroupRemovalKeepsExternalAdditionsAndRejectsConflictingChanges(bool conflict)
        {
            const string ns = "sample";
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { Item(ns, ("0", 1, "10")) }));
            EventProcessorCheckpointHelper.ReadCheckpoints();
            EventProcessorCheckpointHelper.SetLease(ns, "hub", "$Default", null);
            var external = Item(ns, ("0", 1, conflict ? "changed" : "10"), ("1", 2, "added"));
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { external }));

            if (conflict)
            {
                Assert.Throws<IOException>(EventProcessorCheckpointHelper.WriteCheckpoints);
                Assert.Throws<IOException>(EventProcessorCheckpointHelper.ReadCheckpoints);
                Assert.Throws<IOException>(EventProcessorCheckpointHelper.WriteCheckpoints);
                Assert.Null(EventProcessorCheckpointHelper.GetLease(ns, "hub", "$Default"));
            }
            else
            {
                EventProcessorCheckpointHelper.WriteCheckpoints();
                EventProcessorCheckpointHelper.ReadCheckpoints();
                Assert.Equal("added", Assert.Single(EventProcessorCheckpointHelper.GetLease(ns, "hub", "$Default")).Value.Offset);
            }

            var saved = Assert.Single(JsonConvert.DeserializeObject<List<EventProcessorCheckpointInfo>>(File.ReadAllText(FilePath)));
            Assert.Equal("added", saved.Leases["1"].Offset);
            if (conflict) Assert.Equal("changed", saved.Leases["0"].Offset);
            else Assert.False(saved.Leases.ContainsKey("0"));
        }

        [Fact]
        public void ReloadKeepsUnsavedEditsAdditionsAndRemovalsAcrossIndependentDiskChanges()
        {
            const string ns = "sample";
            void External(int other) => File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[]
            {
                Item(ns, ("0", 1, "base"), ("1", 1, "remove"), ("2", other, other.ToString()))
            }));
            Dictionary<string, Lease> Local() => EventProcessorCheckpointHelper.GetLease(ns, "hub", "$Default");

            External(1);
            EventProcessorCheckpointHelper.ReadCheckpoints();
            Local()["0"].Offset = "pending";
            EventProcessorCheckpointHelper.SetLease(ns, "hub", "$Default", "1", null);
            EventProcessorCheckpointHelper.SetLease(ns, "hub", "$Default", "3", new Lease { PartitionId = "3", Offset = "added" });
            External(2);
            var before = File.ReadAllBytes(FilePath);
            EventProcessorCheckpointHelper.ReadCheckpoints();
            EventProcessorCheckpointHelper.ReadCheckpoints();
            Assert.Equal(before, File.ReadAllBytes(FilePath));
            Assert.Equal("pending", Local()["0"].Offset);
            Assert.False(Local().ContainsKey("1"));
            Assert.Equal("2", Local()["2"].Offset);
            Assert.Equal("added", Local()["3"].Offset);

            External(3);
            EventProcessorCheckpointHelper.WriteCheckpoints();
            var saved = Assert.Single(JsonConvert.DeserializeObject<List<EventProcessorCheckpointInfo>>(File.ReadAllText(FilePath))).Leases;
            Assert.Equal("pending", saved["0"].Offset);
            Assert.False(saved.ContainsKey("1"));
            Assert.Equal("3", saved["2"].Offset);
            Assert.Equal("added", saved["3"].Offset);
        }

        [Fact]
        public void ReloadRefusesConflictsAndKeepsTheOriginalComparisonAfterAReadFailure()
        {
            void External(string offset) => File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[]
                { Item("sample", ("0", 1, offset)) }));
            Lease Local() => EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "0");
            External("base");
            EventProcessorCheckpointHelper.ReadCheckpoints();
            Local().Offset = "pending";
            File.WriteAllText(FilePath, "invalid");
            Assert.ThrowsAny<JsonException>(EventProcessorCheckpointHelper.ReadCheckpoints);
            Assert.Equal("pending", Local().Offset);
            EventProcessorCheckpointHelper.WriteCheckpoints();
            Assert.Equal("invalid", File.ReadAllText(FilePath));

            External("base");
            EventProcessorCheckpointHelper.ReadCheckpoints();
            Assert.Equal("pending", Local().Offset);
            External("different");
            var before = File.ReadAllBytes(FilePath);
            Assert.Throws<IOException>(EventProcessorCheckpointHelper.ReadCheckpoints);
            Assert.Throws<IOException>(EventProcessorCheckpointHelper.WriteCheckpoints);
            Assert.Equal("pending", Local().Offset);
            Assert.Equal(before, File.ReadAllBytes(FilePath));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void FailedAdvanceRestoresOnlyThePriorPositionBeforeTheNextRead(bool existing)
        {
            const string ns = "sample";
            if (existing) File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { Item(ns, ("0", 1, "10")) }));
            EventProcessorCheckpointHelper.ReadCheckpoints();
            EventProcessorCheckpointHelper.SetLease(ns, "hub", "$Default", "1", new Lease { PartitionId = "1", Offset = "pending" });
            var next = new Lease { PartitionId = "0", Offset = "20", SequenceNumber = 2 };
            var backup = FilePath + ".backup";
            if (existing) File.Move(FilePath, backup);
            Directory.CreateDirectory(FilePath);
            Assert.Throws<IOException>(() => EventProcessorCheckpointHelper.WriteCheckpoint(ns, "hub", "$Default", next));
            Directory.Delete(FilePath);
            if (existing) File.Move(backup, FilePath);

            EventProcessorCheckpointHelper.ReadCheckpoints();
            var leases = EventProcessorCheckpointHelper.GetLease(ns, "hub", "$Default");
            Assert.Equal("pending", leases["1"].Offset);
            if (existing) Assert.Equal("10", leases["0"].Offset);
            else Assert.False(leases.ContainsKey("0"));
            EventProcessorCheckpointHelper.WriteCheckpoint(ns, "hub", "$Default", next);
            var saved = Assert.Single(JsonConvert.DeserializeObject<List<EventProcessorCheckpointInfo>>(File.ReadAllText(FilePath))).Leases;
            Assert.Equal("20", saved["0"].Offset);
            Assert.Equal("pending", saved["1"].Offset);
        }

        [Fact]
        public void FailedFirstAdvanceDropsOnlyTheNewGroupBeforeALaterSave()
        {
            const string ns = "sample";
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { Item(ns) }));
            EventProcessorCheckpointHelper.ReadCheckpoints();
            var empty = EventProcessorCheckpointHelper.GetLease(ns, "hub", "$Default");
            Assert.Empty(empty);
            EventProcessorCheckpointHelper.SetLease(ns, "hub", "other", "1", new Lease { PartitionId = "1", Offset = "pending" });

            var backup = FilePath + ".backup";
            File.Move(FilePath, backup);
            Directory.CreateDirectory(FilePath);
            foreach (var group in new[] { "$Default", "new" })
            {
                var next = new Lease { PartitionId = "0", Offset = "20", SequenceNumber = 2 };
                Assert.Throws<IOException>(() => EventProcessorCheckpointHelper.WriteCheckpoint(ns, "hub", group, next));
            }
            Directory.Delete(FilePath);
            File.Move(backup, FilePath);

            // A reload could discard an empty group and hide the failed rollback.
            var failedGroup = EventProcessorCheckpointHelper.GetLease(ns, "hub", "new");
            Assert.Same(empty, EventProcessorCheckpointHelper.GetLease(ns, "hub", "$Default"));
            EventProcessorCheckpointHelper.WriteCheckpoints();
            var saved = JsonConvert.DeserializeObject<List<EventProcessorCheckpointInfo>>(File.ReadAllText(FilePath))
                .ToDictionary(item => item.ConsumerGroup);
            Assert.Empty(saved["$Default"].Leases);
            Assert.Equal("pending", saved["other"].Leases["1"].Offset);
            Assert.False(saved.ContainsKey("new"));
            Assert.Null(failedGroup);
        }

        [Fact]
        public async System.Threading.Tasks.Task CheckpointFileWriteFailureIsReportedToTheClosingCaller()
        {
            EventProcessorCheckpointHelper.ReadCheckpoints();
            EventProcessorCheckpointHelper.SetLease("sample", "hub", "$Default", "0",
                new Lease { PartitionId = "0", Offset = "10" });
            Directory.CreateDirectory(FilePath);
            Assert.Throws<IOException>(EventProcessorCheckpointHelper.WriteCheckpoints);

            var coordinator = new ListenerShutdownCoordinator();
            Exception reported = null;
            await coordinator.StopAndPersistAsync(EventProcessorCheckpointHelper.WriteCheckpoints, error => reported = error);
            Assert.IsType<IOException>(reported);
            Assert.True(coordinator.CanClose);
            Assert.True(Directory.Exists(FilePath));
        }

        [Fact]
        public void WaitingForAnotherWriterAllowsLeaseUpdatesAndSavesThemWithExternalChanges()
        {
            EventProcessorCheckpointHelper.ReadCheckpoints();
            EventProcessorCheckpointHelper.SetLease("sample", "hub", "$Default", "0",
                new Lease { PartitionId = "0", Offset = "10" });
            Exception failure = null;
            var writer = new Thread(() =>
            {
                try { EventProcessorCheckpointHelper.WriteCheckpoints(); }
                catch (Exception error) { failure = error; }
            }) { IsBackground = true };

            var held = new FileStream(FilePath + ".lock", FileMode.CreateNew, FileAccess.ReadWrite,
                FileShare.None, 1, FileOptions.DeleteOnClose);
            writer.Start();
            try
            {
                // Wait for the writer to enter its retry sleep while this process owns the file.
                Assert.True(SpinWait.SpinUntil(() => (writer.ThreadState & ThreadState.WaitSleepJoin) != 0,
                    TimeSpan.FromSeconds(3)));
                Assert.True(Monitor.TryEnter(Map), "The writer blocked lease updates while waiting for the file.");
                try
                {
                    Assert.Equal("10", EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "0").Offset);
                    EventProcessorCheckpointHelper.SetLease("sample", "hub", "$Default", "1",
                        new Lease { PartitionId = "1", Offset = "20" });
                }
                finally { Monitor.Exit(Map); }
                File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { Item("sample", ("2", 3, "30")) }));
            }
            finally
            {
                held.Dispose();
                Assert.True(writer.Join(TimeSpan.FromSeconds(5)));
            }

            Assert.Null(failure);
            EventProcessorCheckpointHelper.ReadCheckpoints();
            var leases = EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default");
            Assert.Equal("10", leases["0"].Offset);
            Assert.Equal("20", leases["1"].Offset);
            Assert.Equal("30", leases["2"].Offset);
            Assert.Single(Directory.GetFiles(directory));
        }

        [Fact]
        public void FileCreatedBetweenReadAndSaveMergesDistinctGroupsAndPreservesUnreadableReplacement()
        {
            EventProcessorCheckpointHelper.ReadCheckpoints();
            EventProcessorCheckpointHelper.SetLease("sample", "hub", "new", "1",
                new Lease { PartitionId = "1", Offset = "3" });
            // Stage the other writer's completed creation after our missing-file read, before our save.
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { Item("sample", ("1", 1, "1")) }));
            EventProcessorCheckpointHelper.WriteCheckpoints();
            EventProcessorCheckpointHelper.ReadCheckpoints();
            Assert.Equal("3", EventProcessorCheckpointHelper.GetLease("sample", "hub", "new", "1").Offset);
            Assert.Equal("1", EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "1").Offset);
            File.WriteAllText(FilePath, "invalid private data");
            var error = Assert.Throws<IOException>(() => EventProcessorCheckpointHelper.WriteCheckpoints());
            Assert.DoesNotContain("private", error.Message);
            Assert.Equal("invalid private data", File.ReadAllText(FilePath));
        }

        [Fact]
        public void DirectoryAtCheckpointPathDoesNotPermitAnEmptyRead()
        {
            Directory.CreateDirectory(FilePath);
            var error = Record.Exception(EventProcessorCheckpointHelper.ReadCheckpoints);
            Assert.True(error is IOException || error is UnauthorizedAccessException);
            Assert.False((bool)Field("canWriteCheckpoints").GetValue(null));
        }

        [Fact]
        public void LegacyAdvanceDoesNotOverwriteOrDuplicateANewFullHostCheckpoint()
        {
            const string fullHost = "sample.servicebus.windows.net";
            var legacy = Item("sample", ("0", 10, "10"));
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { legacy }));
            EventProcessorCheckpointHelper.ReadCheckpoints();
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[] { legacy, Item(fullHost, ("0", 11, "11")) }));
            var before = File.ReadAllBytes(FilePath);

            var error = Assert.ThrowsAny<IOException>(() =>
                EventProcessorCheckpointHelper.WriteCheckpoint("sample", "hub", "$Default",
                    new Lease { PartitionId = "0", Offset = "12", SequenceNumber = 12 }, fullHost));

            Assert.Contains("checkpoint changed", error.Message);
            Assert.Equal(before, File.ReadAllBytes(FilePath));
            Assert.Equal("10", EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "0").Offset);
        }

        [Fact]
        public void LateExternalWriteIsNotOverwrittenByReconciliation()
        {
            File.WriteAllText(FilePath, "first");
            Assert.Throws<IOException>(() => EventProcessorCheckpointHelper.SaveSnapshot(FilePath,
                System.Text.Encoding.UTF8.GetBytes("ours"), new byte[0], _ =>
                {
                    File.WriteAllText(FilePath, "late");
                    return System.Text.Encoding.UTF8.GetBytes("reconciled");
                }));
            Assert.Equal("late", File.ReadAllText(FilePath));
        }

        [Fact]
        public async System.Threading.Tasks.Task FrameworkResumeUsesPilotCheckpointAndKeepsLegacyAndOtherCloudUnchanged()
        {
            const string host = "synthetic.servicebus.windows.net";
            const string other = "synthetic.servicebus.usgovcloudapi.net";
            const string group = "$Default";
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[]
            {
                Item("synthetic", ("0", 10, "100"), ("1", 11, "110")),
                Item(host, ("0", 12, "120")),
                Item(other, ("0", 99, "990"), ("2", 90, "900"))
            }));
            EventProcessorCheckpointHelper.ReadCheckpoints();

            var key = EventProcessorCheckpointHelper.SelectCheckpointNamespace(host, "synthetic", "hub", group, "0");
            Assert.Equal(host, key);
            var lease = EventProcessorCheckpointHelper.GetLease(key, "hub", group, "0");
            Assert.Equal(Azure.Messaging.EventHubs.Consumer.EventPosition.FromOffset("120", false),
                EventHubCheckpointIdentity.ResumeAfter(lease));
            Assert.Equal("synthetic",
                EventProcessorCheckpointHelper.SelectCheckpointNamespace(host, "synthetic", "hub", group, "1"));
            Assert.Equal(host,
                EventProcessorCheckpointHelper.SelectCheckpointNamespace(host, null, "hub", group, "1"));
            Assert.Equal(host,
                EventProcessorCheckpointHelper.SelectCheckpointNamespace(host, "synthetic", "hub", group, "2"));
            Assert.Equal(host,
                EventProcessorCheckpointHelper.SelectCheckpointNamespace(host, "synthetic", "hub", "other-group", "1"));

            await EventProcessorCheckpointHelper.CheckpointAsync(key, "hub", group,
                new Lease { PartitionId = "0", SequenceNumber = 13 }, "130");
            EventProcessorCheckpointHelper.WriteCheckpoints();
            EventProcessorCheckpointHelper.ReadCheckpoints();

            Assert.Equal("130", EventProcessorCheckpointHelper.GetLease(host, "hub", group, "0").Offset);
            Assert.Equal("100", EventProcessorCheckpointHelper.GetLease("synthetic", "hub", group, "0").Offset);
            Assert.Equal("110", EventProcessorCheckpointHelper.GetLease("synthetic", "hub", group, "1").Offset);
            Assert.Equal("990", EventProcessorCheckpointHelper.GetLease(other, "hub", group, "0").Offset);
        }

        [Theory]
        [InlineData(100, 5000, "synthetic")]
        [InlineData(5000, 100, "synthetic.servicebus.windows.net")]
        [InlineData(5000, 5000, "synthetic.servicebus.windows.net")]
        public void FrameworkResumeConsidersNewerShortNameCheckpointForConfirmation(long hostSequence, long legacySequence, string expected)
        {
            const string host = "synthetic.servicebus.windows.net";
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[]
            {
                Item(host, ("0", hostSequence, "100")),
                Item("synthetic", ("0", legacySequence, "5000"))
            }));
            EventProcessorCheckpointHelper.ReadCheckpoints();

            Assert.Equal(expected, EventProcessorCheckpointHelper.SelectCheckpointNamespace(host, "synthetic", "hub", "$Default", "0"));
            Assert.Equal(host, EventProcessorCheckpointHelper.SelectCheckpointNamespace(host, null, "hub", "$Default", "0"));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task NewerLegacyFrameworkAdvanceRequiresUnchangedCounterpartAtFinalWrite(bool externalChange)
        {
            const string host = "sample.servicebus.windows.net";
            void External(long seq) => File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[]
            {
                Item(host, ("0", seq, seq.ToString()), ("1", 20, "20")),
                Item("sample", ("0", 12, "12"))
            }));
            External(10);
            EventProcessorCheckpointHelper.ReadCheckpoints();
            var reader = EventProcessorCheckpointHelper.CaptureReaderCheckpoint(host, "sample", "hub", "$Default", "0");
            Assert.Equal("sample", reader.Candidate);
            reader.SelectNamespace(LegacyCheckpointChoice.UseLegacy);
            reader.ValidateSelection(refreshFromFile: true);
            var checkpoint = reader.OpenFrameworkReader();
            Assert.Equal(Azure.Messaging.EventHubs.Consumer.EventPosition.FromOffset("12", false), checkpoint.StartingPosition);
            await checkpoint.CheckpointAsync(new Lease { PartitionId = "0", SequenceNumber = 13, Offset = "13" });
            if (externalChange)
            {
                External(14); // Change after successful batch staging, before durable close.
                var before = File.ReadAllBytes(FilePath);
                Assert.ThrowsAny<IOException>(EventProcessorCheckpointHelper.WriteCheckpoints);
                Assert.Equal(before, File.ReadAllBytes(FilePath));
                Assert.ThrowsAny<IOException>(EventProcessorCheckpointHelper.ReadCheckpoints); // discard stale reader edit, require restart
                Assert.Equal(before, File.ReadAllBytes(FilePath));
                EventProcessorCheckpointHelper.ReadCheckpoints();
                Assert.Equal("14", EventProcessorCheckpointHelper.GetLease(host, "hub", "$Default", "0").Offset);
                Assert.Equal("12", EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "0").Offset);
                return;
            }

            EventProcessorCheckpointHelper.WriteCheckpoints();
            EventProcessorCheckpointHelper.ReadCheckpoints();
            Assert.Equal("10", EventProcessorCheckpointHelper.GetLease(host, "hub", "$Default", "0").Offset);
            Assert.Equal("13", EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "0").Offset);
        }

        [Fact]
        public void FrameworkConfirmationCannotAuthorizeAChangedCheckpoint()
        {
            const string host = "sample.servicebus.windows.net";
            void External(long sequence) => File.WriteAllText(FilePath, JsonConvert.SerializeObject(new[]
            {
                Item(host, ("0", sequence, sequence.ToString())), Item("sample", ("0", 12, "12"))
            }));
            External(10);
            var reports = new List<string>();
            var selection = PartitionListenerControl.ResolveCheckpointNamespaces(host, "sample", "hub", "$Default",
                new[] { "0" }, _ => { External(14); return DialogResult.Yes; }, reports.Add, refreshFromFile: true);
            Assert.Null(selection);
            Assert.Contains("No reader started", Assert.Single(reports));
            Assert.Equal("14", EventProcessorCheckpointHelper.GetLease(host, "hub", "$Default", "0").Offset);
            Assert.Equal("12", EventProcessorCheckpointHelper.GetLease("sample", "hub", "$Default", "0").Offset);
        }

        private static EventProcessorCheckpointInfo Item(string identity, params (string partition, long sequence, string offset)[] leases) =>
            new EventProcessorCheckpointInfo
            {
                Namespace = identity, EventHub = "hub", ConsumerGroup = "$Default",
                Leases = leases.ToDictionary(x => x.partition, x => new Lease
                    { PartitionId = x.partition, SequenceNumber = x.sequence, Offset = x.offset })
            };

        public void Dispose()
        {
            foreach (var pair in saved) Field(pair.Key).SetValue(null, pair.Value);
            Map.Clear();
            foreach (var pair in savedMap) Map.Add(pair.Key, pair.Value);
            Directory.Delete(directory, true);
        }
    }
}
