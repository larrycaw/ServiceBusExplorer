using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Azure.Core.Amqp;
using Azure.Messaging.ServiceBus;
using ServiceBusExplorer.Helpers;
using ServiceBusExplorer.Utilities.Helpers;
using Xunit;

namespace ServiceBusExplorer.Pilot.Tests;

public sealed class MessageExportTests : IDisposable
{
    private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory();
    private string JsonFile => Path.Combine(directory.FullName, "messages.json");
    private string BinaryFile => Path.Combine(directory.FullName, "message.bin");
    public void Dispose() => directory.Delete(recursive: true);

    [Fact]
    public void FrameworkTemplateReadsOriginalBytesHeadersAndTypedPropertiesWithoutMutatingDelivery()
    {
        var bytes = Encoding.UTF8.GetBytes("\uFEFF { \"key\": 1, \"key\": \"🏔\" }\r\n");
        var properties = new Dictionary<string, object>
        {
            ["text"] = "2025-01-01T00:00:00Z", ["count"] = 17, ["large"] = 9007199254740993L,
            ["flag"] = true, ["interval"] = TimeSpan.FromTicks(1234567), ["id"] = Guid.NewGuid()
        };
        var received = ServiceBusModelFactory.ServiceBusReceivedMessage(body: new BinaryData(bytes),
            messageId: "original", subject: "label", contentType: "application/json", correlationId: "correlation",
            sessionId: "session", partitionKey: "session", to: "target", replyTo: "source", replyToSessionId: "reply",
            sequenceNumber: 42, timeToLive: TimeSpan.FromSeconds(90), properties: properties);
        var message = new DesktopMessage(received);

        PilotMessageExport.Write(JsonFile, [message], overwrite: false);

        var template = JsonSerializerHelper.Deserialize<BrokeredMessageTemplate>(File.ReadAllText(JsonFile));
        using var body = template.Message.ToMemoryStream(Encoding.UTF8);
        Assert.Equal(bytes, body.ToArray());
        Assert.Equal("original", template.MessageId);
        Assert.Equal("label", template.Label);
        Assert.Equal("application/json", template.ContentType);
        Assert.Equal("correlation", template.CorrelationId);
        Assert.Equal("session", template.SessionId);
        Assert.Equal("session", template.PartitionKey);
        Assert.Equal("target", template.To);
        Assert.Equal("source", template.ReplyTo);
        Assert.Equal("reply", template.ReplyToSessionId);
        Assert.Equal("90", template.TimeToLive);
        var restored = template.Properties.ToDictionary(p => p.Key, p => ConversionHelper.MapStringTypeToCLRType(p.Type, p.Value));
        Assert.Equal(properties, restored);
        Assert.Equal("original", message.MessageId);
        Assert.Equal(TimeSpan.FromSeconds(90), message.TimeToLive);
        Assert.Equal(properties, message.Properties);
        Assert.Equal(bytes, message.ToServiceBusMessage().Body.ToArray());
        Assert.Equal(bytes, received.Body.ToArray());
    }

    [Fact]
    public void FrameworkTemplatePreservesReceivedPropertiesStrippedFromTheSendCopy()
    {
        var properties = new Dictionary<string, object>
        {
            ["Diagnostic-Id"] = "trace-id", ["DeadLetterReason"] = "reason",
            ["DeadLetterErrorDescription"] = "description", ["count"] = 42
        };
        var received = ServiceBusModelFactory.ServiceBusReceivedMessage(body: BinaryData.FromString("text"), properties: properties);
        var message = new DesktopMessage(received);

        PilotMessageExport.Write(JsonFile, [message], overwrite: false);

        var template = JsonSerializerHelper.Deserialize<BrokeredMessageTemplate>(File.ReadAllText(JsonFile));
        var restored = template.Properties.ToDictionary(p => p.Key, p => ConversionHelper.MapStringTypeToCLRType(p.Type, p.Value));
        Assert.Equal(properties, restored);
        Assert.Equal(properties, received.ApplicationProperties.ToDictionary());
        Assert.Equal(new KeyValuePair<string, object>("count", 42), Assert.Single(message.Properties));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ExportsOnlyTheDeliveryAnnotationPresentOnTheReceivedMessage(bool sequenceOnly)
    {
        var raw = new AmqpAnnotatedMessage(AmqpMessageBody.FromData([new byte[] { 65 }]));
        if (sequenceOnly) raw.MessageAnnotations["x-opt-sequence-number"] = 0L;
        else raw.MessageAnnotations["x-opt-enqueued-time"] = DateTime.UnixEpoch;
        var received = ServiceBusReceivedMessage.FromAmqpMessage(raw, new BinaryData(Guid.Empty.ToByteArray()));

        PilotMessageExport.Write(JsonFile, [new DesktopMessage(received)], overwrite: false);

        using var json = System.Text.Json.JsonDocument.Parse(File.ReadAllBytes(JsonFile));
        Assert.Equal(sequenceOnly, json.RootElement.TryGetProperty("sequenceNumber", out var sequence));
        Assert.Equal(!sequenceOnly, json.RootElement.TryGetProperty("enqueuedTimeUtc", out var time));
        if (sequenceOnly) Assert.Equal(0L, sequence.GetInt64());
        else Assert.Equal(DateTime.UnixEpoch, time.GetDateTime());
    }

    [Fact]
    public void BatchPreservesEmptyWhitespaceAndAMultibyteCharacterSplitAcrossDataSections()
    {
        var bytes = Encoding.UTF8.GetBytes("é");
        var body = AmqpMessageBody.FromData([bytes.AsMemory(0, 1), bytes.AsMemory(1)]);
        var split = Structured(body);
        var raw = split.ToServiceBusMessage().GetRawAmqpMessage();
        var sections = Enum.GetValues<AmqpMessageSection>();
        var original = sections.Where(raw.HasSection).ToArray();
        PilotMessageExport.Write(JsonFile, [Text(""), Text(" \r\n"), split], overwrite: false);

        Assert.Equal(original, sections.Where(raw.HasSection));
        var json = File.ReadAllText(JsonFile);
        Assert.StartsWith("[", json); // Framework selects batch import by the very first character.
        var templates = JsonSerializerHelper.Deserialize<List<BrokeredMessageTemplate>>(json);
        Assert.Equal(new[] { "", " \r\n", "é" }, templates.Select(t => t.Message));
    }

    [Fact]
    public void BinaryDataRequiresExplicitSingleBodyOnlyExport()
    {
        byte[] bytes = [0xff, 0xfe, 0x00, 0x80];
        var message = new DesktopMessage(new ServiceBusMessage(bytes));
        Assert.Throws<NotSupportedException>(() => PilotMessageExport.Write(JsonFile, [message], false));
        Assert.Throws<NotSupportedException>(() => PilotMessageExport.Write(BinaryFile, [message, message], false, bodyOnly: true));
        Assert.Empty(directory.GetFiles());
        PilotMessageExport.Write(BinaryFile, [message], false, bodyOnly: true);
        Assert.Equal(bytes, File.ReadAllBytes(BinaryFile));
    }

    [Fact]
    public void FailedBatchAndUnconfirmedReplacementLeaveOriginalAndNoPartialFiles()
    {
        File.WriteAllText(JsonFile, "previous");
        var valid = Text("replacement");
        Assert.ThrowsAny<IOException>(() => PilotMessageExport.Write(JsonFile, [valid], overwrite: false));
        var unsupported = Text("bad property");
        unsupported.Properties["uri"] = new Uri("https://example.invalid/");
        var value = AmqpMessageBody.FromValue("value");
        var sequence = AmqpMessageBody.FromSequence([new object[] { 1, 2 }]);
        foreach (var invalid in new[] { unsupported, Structured(value), Structured(sequence) })
        {
            Assert.Throws<NotSupportedException>(() => PilotMessageExport.Write(JsonFile, [valid, invalid], overwrite: true));
            Assert.Equal("previous", File.ReadAllText(JsonFile));
            Assert.Single(directory.GetFiles());
        }

        PilotMessageExport.Write(JsonFile, [valid], overwrite: true);
        Assert.Equal("replacement", JsonSerializerHelper.Deserialize<BrokeredMessageTemplate>(File.ReadAllText(JsonFile)).Message);
        Assert.Single(directory.GetFiles());
    }

    [Fact]
    public void PublicationFailureLeavesTheDestinationDirectoryAndNoTemporaryFile()
    {
        // A valid file name with an occupied destination lets serialization finish but prevents the move.
        Directory.CreateDirectory(JsonFile);
        var error = Record.Exception(() => PilotMessageExport.Write(JsonFile, [Text("ready")], overwrite: true));
        Assert.True(error is IOException or UnauthorizedAccessException);
        Assert.True(Directory.Exists(JsonFile));
        Assert.Empty(directory.GetFiles());
    }

    [Theory]
    [InlineData("CON.json")]
    [InlineData("aUx.json")]
    [InlineData("NUL  .part.json")]
    [InlineData("PrN.json")]
    [InlineData("cOnIn$.json")]
    [InlineData("CONOUT$.log.json")]
    [InlineData("COM1.json")]
    [InlineData("lPt9.json")]
    [InlineData("CoM².part.json")]
    [InlineData("LPT³  .json")]
    [InlineData("message:stream.json")]
    [InlineData("message.exe")]
    public void UnsafeFileNamesAreRejectedBeforeWriting(string name)
    {
        var path = Path.Combine(directory.FullName, name);
        Assert.ThrowsAny<ArgumentException>(() => PilotMessageExport.Write(path, [Text("message")], false));
        Assert.Empty(directory.GetFiles());
    }

    [Theory]
    [InlineData("context.json")]
    [InlineData("COM10.json")]
    [InlineData("LPT1x.part.json")]
    public void DeviceNamePrefixesAreAllowedOnOrdinaryFiles(string name)
    {
        var path = Path.Combine(directory.FullName, Path.GetFileName(name));
        PilotMessageExport.Write(path, [Text("ok")], overwrite: false);
        var file = Assert.Single(directory.GetFiles());
        Assert.Equal(name, file.Name);
        using var stream = file.OpenRead();
        Assert.Equal("ok", JsonSerializerHelper.Deserialize<BrokeredMessageTemplate>(stream).Message);
    }

    private static DesktopMessage Text(string text) => new(new ServiceBusMessage(text));
    private static DesktopMessage Structured(AmqpMessageBody body) => new(new ServiceBusMessage(new AmqpAnnotatedMessage(body)));
}
