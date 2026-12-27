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

    [Theory]
    [InlineData("CON.json")]
    [InlineData("message:stream.json")]
    [InlineData("message.exe")]
    public void UnsafeFileNamesAreRejectedBeforeWriting(string name)
    {
        var path = Path.Combine(directory.FullName, name);
        Assert.ThrowsAny<ArgumentException>(() => PilotMessageExport.Write(path, [Text("message")], false));
        Assert.Empty(directory.GetFiles());
    }

    private static DesktopMessage Text(string text) => new(new ServiceBusMessage(text));
    private static DesktopMessage Structured(AmqpMessageBody body) => new(new ServiceBusMessage(new AmqpAnnotatedMessage(body)));
}
