using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Consumer;
using Newtonsoft.Json;
using ServiceBusExplorer.Helpers;
using Xunit;

namespace ServiceBusExplorer.Pilot.Tests;

[CollectionDefinition("Pilot checkpoint file", DisableParallelization = true)]
public class PilotCheckpointFileCollection { }

[Collection("Pilot checkpoint file")]
public class EventHubResumeTests
{
    [Fact]
    public void HighestSequenceIgnoresOlderConflictsAndCollapsesEquivalentCopies()
    {
        using var file = new IsolatedCheckpoints();
        const string older = """{"Offset":"10","SequenceNumber":1}""";
        const string otherOlder = """{"Offset":"11","SequenceNumber":1}""";
        const string newest = """{"Offset":"20","SequenceNumber":2,"Meta":{"A":1,"B":[2,3]}}""";
        const string sameNewest = """{"Meta":{"B":[2,3],"A":1},"SequenceNumber":2,"Offset":"20","PartitionId":"0"}""";
        File.WriteAllText(file.Path, "[" + TieRecord(older) + "," + TieRecord(otherOlder) + "," +
            TieRecord(newest) + "," + TieRecord(sameNewest) + "]");

        EventProcessorCheckpointHelper.ReadCheckpoints();
        EventProcessorCheckpointHelper.WriteCheckpoints();

        var saved = Assert.Single(Newtonsoft.Json.Linq.JArray.Parse(File.ReadAllText(file.Path)));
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
        using var file = new IsolatedCheckpoints();
        const string original = """{"Offset":"10","SequenceNumber":1,"Meta":{"A":1}}""";
        var first = TieRecord(reverse ? conflicting : original);
        var second = TieRecord(reverse ? original : conflicting);
        File.WriteAllText(file.Path, "[" + first + "," + second + "]");
        var before = File.ReadAllBytes(file.Path);

        var error = Assert.Throws<AmbiguousCheckpointException>(EventProcessorCheckpointHelper.ReadCheckpoints);
        Assert.Contains("same sequence number", error.Message);
        EventProcessorCheckpointHelper.WriteCheckpointsOnClose();
        Assert.Equal(before, File.ReadAllBytes(file.Path));
    }

    [Fact]
    public void ConflictIntroducedBeforeSavePreservesFileAndPendingUnrelatedPartition()
    {
        using var file = new IsolatedCheckpoints();
        const string original = """{"Offset":"10","SequenceNumber":1}""";
        const string conflicting = """{"Offset":"11","SequenceNumber":1}""";
        var clean = "[" + TieRecord(original) + "]";
        File.WriteAllText(file.Path, clean);
        EventProcessorCheckpointHelper.ReadCheckpoints();
        EventProcessorCheckpointHelper.SetLease("plain", "hub", "group", "1",
            new PartitionCheckpoint { PartitionId = "1", SequenceNumber = 2, Offset = "20" });

        File.WriteAllText(file.Path, "[" + TieRecord(original) + "," + TieRecord(conflicting) + "]");
        var before = File.ReadAllBytes(file.Path);
        Assert.Throws<AmbiguousCheckpointException>(EventProcessorCheckpointHelper.WriteCheckpointsOnClose);
        Assert.Equal(before, File.ReadAllBytes(file.Path));
        Assert.Equal("20", EventProcessorCheckpointHelper.GetLease("plain", "hub", "group", "1").Offset);

        File.WriteAllText(file.Path, clean);
        EventProcessorCheckpointHelper.WriteCheckpointsOnClose();
        var saved = Assert.Single(Newtonsoft.Json.Linq.JArray.Parse(File.ReadAllText(file.Path)));
        Assert.Equal("10", (string)saved["leases"]["0"]["Offset"]);
        Assert.Equal("20", (string)saved["leases"]["1"]["Offset"]);
    }

    private static string TieRecord(string lease) =>
        """{"namespace":"plain","eventHub":"hub","consumerGroup":"group","leases":{"0":""" + lease + "}}";

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(false, true)]
    public async Task LegacyIdentityRequiresConfirmationOnlyForShortOnlyPartition(bool full, bool legacy)
    {
        const string host = "sample.servicebus.windows.net";
        long? Found(string name) => (name == host ? full : legacy) ? 10L : null;
        var selected = EventHubCheckpointIdentity.SelectNamespace(host, "sample", Found);
        var prompts = new List<string>();
        Task<LegacyCheckpointChoice> Confirm(string name) { prompts.Add(name); return Task.FromResult(LegacyCheckpointChoice.UseLegacy); }
        Assert.Equal(!full && legacy ? "sample" : host, await DesktopEventHubReader.ConfirmNamespaceAsync(host, selected, Confirm, TestContext.Current.CancellationToken));
        Assert.Equal(!full && legacy ? new[] { "sample" } : Array.Empty<string>(), prompts);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void MissingHostFailsBeforeAnyPartitionLookup(string host)
    {
        var lookups = new List<string>();
        var error = Assert.ThrowsAny<ArgumentException>(() =>
            EventHubCheckpointIdentity.SelectNamespace(host, "sample", key => { lookups.Add(key); return 1L; }));
        Assert.Equal("host", error.ParamName);
        Assert.Empty(lookups);
    }

    [Fact]
    public async Task MissingConsentAndExplicitDeclineDifferFromCancellation()
    {
        const string host = "sample.servicebus.windows.net";
        var missing = await Assert.ThrowsAsync<CheckpointConfirmationException>(() =>
            DesktopEventHubReader.ConfirmNamespaceAsync(host, "sample", null, TestContext.Current.CancellationToken));
        Assert.Contains("requires explicit namespace confirmation", missing.Message);
        Assert.Equal(host, await DesktopEventHubReader.ConfirmNamespaceAsync(host, "sample",
            _ => Task.FromResult(LegacyCheckpointChoice.UseExactHost), TestContext.Current.CancellationToken));
        var cancel = await Assert.ThrowsAsync<CheckpointConfirmationException>(() =>
            DesktopEventHubReader.ConfirmNamespaceAsync(host, "sample", _ => Task.FromResult(LegacyCheckpointChoice.Cancel),
                TestContext.Current.CancellationToken));
        Assert.Contains("canceled", cancel.Message);

        using var stop = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var cancelled = await Assert.ThrowsAsync<OperationCanceledException>(() =>
            DesktopEventHubReader.ConfirmNamespaceAsync(host, "sample", _ =>
            {
                stop.Cancel();
                return Task.FromResult(LegacyCheckpointChoice.Cancel);
            }, stop.Token));
        Assert.Equal(stop.Token, cancelled.CancellationToken);
    }

    private static async IAsyncEnumerable<PartitionEvent> Events(Action reading = null)
    {
        await Task.Yield();
        for (int i = 1; i <= 2; i++)
        {
            reading?.Invoke();
            yield return new PartitionEvent(EventHubsModelFactory.PartitionContext("0", default),
                EventHubsModelFactory.EventData(new BinaryData("sample"), sequenceNumber: i, offsetString: $"{i}0"));
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task SuccessfulCallbackSavesBeforeStopping(int limit)
    {
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var steps = new List<string>();
        var read = DesktopEventHubReader.ProcessEventsAsync(Events(() => steps.Add("read")), limit, data =>
        {
            steps.Add("process " + data.OffsetString);
            stop.Cancel();
            return Task.CompletedTask;
        }, data => steps.Add("save " + data.OffsetString), stop.Token);
        if (limit == 1) Assert.Equal(1, await read);
        else await Assert.ThrowsAsync<OperationCanceledException>(() => read);
        Assert.Equal(new[] { "read", "process 10", "save 10" }, steps);
    }

    [Fact]
    public async Task CancellationBeforeProcessingSkipsCallbackAndSave()
    {
        var cancelled = new CancellationToken(true);
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            DesktopEventHubReader.ProcessEventsAsync(Events(), 1, _ => throw new InvalidOperationException(),
                _ => throw new InvalidOperationException(), cancelled));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ASecondUnconfirmedEventKeepsTheFirstSave(bool cancel)
    {
        var saved = new List<string>();
        var read = DesktopEventHubReader.ProcessEventsAsync(Events(), 2, data =>
        {
            if (data.SequenceNumber == 1) return Task.CompletedTask;
            Assert.Equal(new[] { "10" }, saved);
            if (cancel) throw new OperationCanceledException();
            throw new InvalidOperationException();
        }, data => saved.Add(data.OffsetString), TestContext.Current.CancellationToken);
        if (cancel) await Assert.ThrowsAsync<OperationCanceledException>(() => read);
        else await Assert.ThrowsAsync<InvalidOperationException>(() => read);
        Assert.Equal(new[] { "10" }, saved);
    }

    [Fact]
    public async Task ConflictingPartitionIdBlocksReadingEvenAnUnrelatedPartition()
    {
        using var file = new IsolatedCheckpoints();
        await using var consumer = new OfflineConsumer();
        File.WriteAllText(file.Path, """
            [{"namespace":"offline.servicebus.windows.net","eventHub":"hub","consumerGroup":"group",
              "leases":{"0":{"PartitionId":"1","Offset":"5"},"1":{"PartitionId":"1","Offset":"8"}}}]
            """);
        var before = File.ReadAllBytes(file.Path);
        await Assert.ThrowsAsync<IOException>(() =>
            DesktopEventHubReader.ReadAsync(consumer, "1", 1, _ => throw new InvalidOperationException(), TestContext.Current.CancellationToken));
        Assert.Null(EventProcessorCheckpointHelper.GetLease(consumer.FullyQualifiedNamespace, "hub", "group"));
        Assert.Equal(before, File.ReadAllBytes(file.Path));
    }

    [Fact]
    public async Task EventHubAuthorizationFailureEscapesTheFileAccessBoundary()
    {
        using var file = new IsolatedCheckpoints();
        var denied = new UnauthorizedAccessException("private service details");
        await using var consumer = new OfflineConsumer { ReadFailure = denied };
        var error = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            DesktopEventHubReader.ReadAsync(consumer, "0", 1, _ => throw new InvalidOperationException(), TestContext.Current.CancellationToken));
        Assert.Same(denied, error);
        Assert.False(File.Exists(file.Path));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task LocalDenialRetainsCauseWithoutExposingTheCheckpointPath(bool onSave)
    {
        using var file = new IsolatedCheckpoints();
        await using var consumer = new OfflineConsumer();
        // On Windows a directory refuses FileStream.Open and a read-only file refuses replacement.
        if (onSave)
        {
            File.WriteAllText(file.Path, "[]");
            File.SetAttributes(file.Path, FileAttributes.ReadOnly);
        }
        else Directory.CreateDirectory(file.Path);

        var processed = false;
        try
        {
            var error = await Assert.ThrowsAsync<IOException>(() =>
                DesktopEventHubReader.ReadAsync(consumer, "0", 1, _ =>
                {
                    processed = true;
                    return Task.CompletedTask;
                }, TestContext.Current.CancellationToken));
            Assert.Equal(onSave, processed);
            Assert.IsType<UnauthorizedAccessException>(error.InnerException);
            Assert.DoesNotContain(file.Path, error.Message);
            if (onSave) Assert.Equal("[]", File.ReadAllText(file.Path));
        }
        finally
        {
            if (onSave) File.SetAttributes(file.Path, FileAttributes.Normal);
        }
    }

    [Fact]
    public async Task NestedReadReturnsBeforeOuterCallbackFinishes()
    {
        using var file = new IsolatedCheckpoints();
        await using var consumer = new OfflineConsumer();
        Task<int> Read(Func<EventData, Task> callback) => DesktopEventHubReader.ReadAsync(consumer, "0", 1, callback, TestContext.Current.CancellationToken);
        await Assert.ThrowsAsync<OperationCanceledException>(() => Read(async _ =>
        {
            var failure = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                Read(_ => Task.CompletedTask).WaitAsync(TimeSpan.FromSeconds(2), TestContext.Current.CancellationToken));
            Assert.Contains("already active", failure.Message);
            throw new OperationCanceledException();
        }));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AdapterResumesExclusivelyAndOnlyPersistsAdvance(bool legacy)
    {
        using var file = new IsolatedCheckpoints();
        await using var consumer = new OfflineConsumer();
        var identity = legacy ? "offline" : consumer.FullyQualifiedNamespace;
        const string stamp = "2025-01-02T03:04:05.1234000+05:30";
        var initial = JsonConvert.SerializeObject(new[]
        {
            new
            {
                @namespace = identity, eventHub = "Hub", consumerGroup = "group",
                leases = new Dictionary<string, object>
                {
                    ["0"] = new { PartitionId = "0", Offset = "5", SequenceNumber = 0, Epoch = 7, Extra = new { Stamp = stamp } },
                    ["1"] = new { PartitionId = "1", Offset = "88", Extra = new { Stamp = stamp } }
                }
            }
        });
        File.WriteAllText(file.Path, initial);
        var confirmations = 0;
        Task<LegacyCheckpointChoice> Confirm(string name)
        {
            Assert.Equal("offline", name);
            confirmations++;
            return Task.FromResult(LegacyCheckpointChoice.UseLegacy);
        }
        Task<int> Read(Func<EventData, Task> process) =>
            DesktopEventHubReader.ReadAsync(consumer, "0", 1, process, TestContext.Current.CancellationToken, Confirm);

        await Assert.ThrowsAsync<OperationCanceledException>(() => Read(_ => throw new OperationCanceledException()));
        Assert.Equal(initial, File.ReadAllText(file.Path));
        Assert.Equal(EventPosition.FromOffset("5", false), consumer.Start);
        Assert.Equal(1, await Read(_ => Task.CompletedTask));
        Assert.Equal(EventPosition.FromOffset("5", false), consumer.Start);
        var saved = Assert.Single(JsonConvert.DeserializeObject<List<EventProcessorCheckpointInfo>>(
            File.ReadAllText(file.Path), new JsonSerializerSettings { DateParseHandling = DateParseHandling.None }));
        Assert.Equal(identity, saved.Namespace);
        Assert.Equal("Hub", saved.EventHub);
        Assert.Equal("10", saved.Leases["0"].Offset);
        Assert.Equal(1, saved.Leases["0"].SequenceNumber);
        Assert.Equal(7, saved.Leases["0"].Epoch);
        Assert.Equal("88", saved.Leases["1"].Offset);
        Assert.All(saved.Leases.Values, lease => Assert.Equal(stamp, (string)lease.AdditionalProperties["Extra"]["Stamp"]));
        await Assert.ThrowsAsync<OperationCanceledException>(() => Read(_ => throw new OperationCanceledException()));
        Assert.Equal(EventPosition.FromOffset("10", false), consumer.Start);
        Assert.Equal(legacy ? 3 : 0, confirmations);
    }

    [Theory]
    [InlineData(LegacyCheckpointChoice.UseLegacy, false)]
    [InlineData(LegacyCheckpointChoice.UseExactHost, false)]
    [InlineData(LegacyCheckpointChoice.Cancel, false)]
    [InlineData(LegacyCheckpointChoice.UseLegacy, true)]
    [InlineData(LegacyCheckpointChoice.UseExactHost, true)]
    public async Task PilotNewerLegacyChoiceUsesSameIdentityAndRejectsStaleAdvance(LegacyCheckpointChoice choice, bool externalChange)
    {
        using var file = new IsolatedCheckpoints();
        await using var consumer = new OfflineConsumer();
        var host = consumer.FullyQualifiedNamespace;
        void External(long sequence) => File.WriteAllText(file.Path, JsonConvert.SerializeObject(new[]
        {
            new { @namespace = host, eventHub = "hub", consumerGroup = "group",
                leases = new Dictionary<string, object> { ["0"] = new { PartitionId = "0", Offset = "5", SequenceNumber = sequence } } },
            new { @namespace = "offline", eventHub = "hub", consumerGroup = "group",
                leases = new Dictionary<string, object> { ["0"] = new { PartitionId = "0", Offset = "6", SequenceNumber = 0L } } }
        }));
        External(-1);
        var initial = File.ReadAllBytes(file.Path);
        var observed = false;
        var prompted = false;
        byte[] external = null;
        var read = DesktopEventHubReader.ReadAsync(consumer, "0", 1, _ =>
        {
            observed = true;
            if (externalChange)
            {
                External(2);
                external = File.ReadAllBytes(file.Path);
                // A refresh by another reader must not legitimize this Advance.
                EventProcessorCheckpointHelper.ReadCheckpoints();
            }
            return Task.CompletedTask;
        }, TestContext.Current.CancellationToken, _ => { prompted = true; return Task.FromResult(choice); });

        if (choice == LegacyCheckpointChoice.Cancel)
        {
            await Assert.ThrowsAsync<CheckpointConfirmationException>(() => read);
            Assert.False(observed);
            Assert.Equal(initial, File.ReadAllBytes(file.Path));
        }
        else
        {
            if (externalChange)
            {
                await Assert.ThrowsAnyAsync<IOException>(() => read);
                Assert.Equal(external, File.ReadAllBytes(file.Path));
            }
            else
            {
                Assert.Equal(1, await read);
                Assert.Equal(choice == LegacyCheckpointChoice.UseLegacy ? "5" : "10",
                    EventProcessorCheckpointHelper.GetLease(host, "hub", "group", "0").Offset);
                Assert.Equal(choice == LegacyCheckpointChoice.UseLegacy ? "10" : "6",
                    EventProcessorCheckpointHelper.GetLease("offline", "hub", "group", "0").Offset);
            }
            Assert.True(observed);
            Assert.Equal(EventPosition.FromOffset(choice == LegacyCheckpointChoice.UseLegacy ? "6" : "5", false), consumer.Start);
        }
        Assert.True(prompted);
    }

    private sealed class IsolatedCheckpoints : IDisposable
    {
        private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory();
        private readonly Dictionary<FieldInfo, object> original = new();
        private readonly Dictionary<string, EventProcessorCheckpointInfo> map;
        private readonly Dictionary<string, EventProcessorCheckpointInfo> entries;
        public string Path => System.IO.Path.Combine(directory.FullName, "test.json");

        internal IsolatedCheckpoints()
        {
            FieldInfo Field(string name) => typeof(EventProcessorCheckpointHelper).GetField(name, BindingFlags.Static | BindingFlags.NonPublic);
            map = (Dictionary<string, EventProcessorCheckpointInfo>)Field("mapDictionary").GetValue(null);
            entries = new(map);
            map.Clear();
            foreach (var name in new[] { "filePath", "itemList", "canWriteCheckpoints", "pendingSanitizedWrite", "lastReadHash", "lastReadLeases", "lastReadGroups", "pendingReaderChecks" })
            {
                var field = Field(name);
                original.Add(field, field.GetValue(null));
                field.SetValue(null, name == "filePath" ? Path : null);
            }
        }

        public void Dispose()
        {
            foreach (var pair in original) pair.Key.SetValue(null, pair.Value);
            map.Clear();
            foreach (var pair in entries) map.Add(pair.Key, pair.Value);
            directory.Delete(true);
        }
    }

    private sealed class OfflineConsumer : EventHubConsumerClient
    {
        internal EventPosition Start;
        internal Exception ReadFailure { get; init; }
        public OfflineConsumer() : base("group",
            "Endpoint=sb://offline.servicebus.windows.net/;SharedAccessKeyName=fixture;SharedAccessKey=fixture", "hub") { }

        public override async IAsyncEnumerable<PartitionEvent> ReadEventsFromPartitionAsync(string partitionId,
            EventPosition startingPosition, ReadEventOptions readOptions, [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            Start = startingPosition;
            await Task.Yield();
            if (ReadFailure != null) throw ReadFailure;
            cancellationToken.ThrowIfCancellationRequested();
            yield return new PartitionEvent(EventHubsModelFactory.PartitionContext(partitionId, default),
                EventHubsModelFactory.EventData(new BinaryData("sample"), sequenceNumber: 1, offsetString: "10"));
        }
    }

    [Fact]
    public void SnapshotCreatesReplacesAndRejectsStaleWritesWithoutTemporaryFiles()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "leases.json");
            byte[] first = { 1 }, second = { 2 };
            var hash = EventProcessorCheckpointHelper.SaveSnapshot(path, first, null);
            Assert.Equal(hash, EventProcessorCheckpointHelper.SaveSnapshot(path, first, hash));
            EventProcessorCheckpointHelper.SaveSnapshot(path, second, hash);
            Assert.Throws<IOException>(() => EventProcessorCheckpointHelper.SaveSnapshot(path, first, hash));
            Assert.Equal(second, File.ReadAllBytes(path));
            Assert.Single(directory.GetFiles());
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void AnotherWriterHoldingTheFileLockPreventsReplacement()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "leases.json");
            byte[] first = { 1 }, second = { 2 };
            var hash = EventProcessorCheckpointHelper.SaveSnapshot(path, first, null);
            using (new FileStream(path + ".lock", FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose))
            {
                Assert.Throws<IOException>(() => EventProcessorCheckpointHelper.SaveSnapshot(path, second, hash));
                Assert.Equal(first, File.ReadAllBytes(path));
            }
            EventProcessorCheckpointHelper.SaveSnapshot(path, second, hash);
            Assert.Equal(second, File.ReadAllBytes(path));
            Assert.Single(directory.GetFiles());
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void PositionUpdateCannotMoveLeaseMetadataToAnotherPartition()
    {
        var lease = new PartitionCheckpoint
        {
            PartitionId = "0", Owner = "fixture", Token = "synthetic", Epoch = 7, Offset = "100", SequenceNumber = 1
        };
        var before = JsonConvert.SerializeObject(lease);
        Assert.Throws<InvalidOperationException>(() => lease.WithPosition("1", "200", 2));
        Assert.Equal(before, JsonConvert.SerializeObject(lease));

        var next = lease.WithPosition("0", "200", 2);
        Assert.Equal(("0", "fixture", "synthetic", 7L), (next.PartitionId, next.Owner, next.Token, next.Epoch));
        Assert.Equal(("200", 2L), (next.Offset, next.SequenceNumber));
        Assert.Equal(before, JsonConvert.SerializeObject(lease));
    }

    [Fact]
    public void MovingCheckpointPreservesIndependentNestedExtensionData()
    {
        const string saved = """{"Offset":"100","Metadata":{"Tags":["keep",null]},"Extra":42}""";
        var lease = JsonConvert.DeserializeObject<PartitionCheckpoint>(saved);
        var next = lease.WithPosition("1", "200", 2);
        var reopened = JsonConvert.DeserializeObject<PartitionCheckpoint>(JsonConvert.SerializeObject(next));
        Assert.Equal("1", reopened.PartitionId);
        Assert.Null(lease.PartitionId);
        Assert.Equal("keep", (string)reopened.AdditionalProperties["Metadata"]["Tags"][0]);
        Assert.Equal(Newtonsoft.Json.Linq.JTokenType.Null, reopened.AdditionalProperties["Metadata"]["Tags"][1].Type);
        Assert.Equal(42, (int)reopened.AdditionalProperties["Extra"]);

        next.AdditionalProperties["Metadata"]["Tags"][0] = "changed";
        next.AdditionalProperties.Remove("Extra");
        Assert.Equal("keep", (string)lease.AdditionalProperties["Metadata"]["Tags"][0]);
        Assert.Equal(42, (int)lease.AdditionalProperties["Extra"]);
        Assert.Null(new PartitionCheckpoint().WithPosition("1", "200", 2).AdditionalProperties);
    }

    [Fact]
    public void ReopensFrameworkOffsetExclusivelyAndPreservesLeaseMetadata()
    {
        const string saved = "{\"Offset\":\"100\",\"PartitionId\":\"1\",\"Epoch\":3,\"Metadata\":\"keep\"}";
        var lease = JsonConvert.DeserializeObject<PartitionCheckpoint>(saved);
        Assert.Equal(EventPosition.FromOffset("100", false), EventHubCheckpointIdentity.ResumeAfter(lease));
        var next = lease.WithPosition("1", "200", 2);
        Assert.Equal("100", lease.Offset);
        var reopened = JsonConvert.DeserializeObject<PartitionCheckpoint>(JsonConvert.SerializeObject(next));
        Assert.Equal("200", reopened.Offset);
        Assert.Equal(2, reopened.SequenceNumber);
        Assert.Equal(EventPosition.FromOffset("200", false), EventHubCheckpointIdentity.ResumeAfter(reopened));
        Assert.Equal("keep", (string)reopened.AdditionalProperties["Metadata"]);
        Assert.Equal(3, reopened.Epoch);
        Assert.Equal("1", reopened.PartitionId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("-1")]
    public void UninitializedPartitionStartsAtEarliest(string offset)
    {
        Assert.Equal(EventPosition.Earliest, EventHubCheckpointIdentity.ResumeAfter(new PartitionCheckpoint { Offset = offset }));
    }
}
