using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Microsoft.Azure.NotificationHubs;
using ServiceBusExplorer.Controls;
using ServiceBusExplorer.Forms;
using ServiceBusExplorer.Helpers;
using Xunit;

namespace ServiceBusExplorer.Pilot.Tests;

public sealed partial class PilotQueueTests
{
    private const string RegistrationId = "aB123456789";
    private const string OriginalTemplate = "{\"order\":1}";
    private const string EditedTemplate = "{\"private\":2}";

    [Fact]
    public Task OpenEditSaveAndReopenRegistrationPreservesExistingFields() => OnDesktopThread(async () =>
    {
        var transport = new RegistrationTransport();
        using var http = new HttpClient(transport);
        var client = RegistrationClient(http);
        using var main = new MainForm("");
        await WithDialog<TextForm>(main, () => main.EditRegistrationAsync(client, RegistrationId, TestContext.Current.CancellationToken), dialog =>
        {
            Assert.Equal(OriginalTemplate, dialog.Content);
            var input = Find<TextBox>(dialog, "txtContent");
            var ok = Find<Button>(dialog, "btnOk");
            foreach (var invalid in new[] { "", "   ", "{invalid", "{'order':2}", "{\"order\":2,}", "/*comment*/{}", "{order:2}", "[NaN]" })
            {
                input.Text = invalid;
                ok.PerformClick();
                Assert.True(dialog.Visible);
                Assert.Equal(DialogResult.None, dialog.DialogResult);
                Assert.Equal(invalid, dialog.Content);
                var guidance = Find<Grouper>(dialog, "grouperCaption").GroupTitle;
                if (string.IsNullOrWhiteSpace(invalid))
                    Assert.Equal("Enter a JSON body template before saving.", guidance);
                else
                    Assert.StartsWith("Invalid JSON. Check line", guidance);
                Assert.Equal(new[] { "GET" }, transport.Requests);
            }
            input.Text = EditedTemplate;
            ok.PerformClick();
        });
        await WithDialog<TextForm>(main, () => main.EditRegistrationAsync(client, RegistrationId, TestContext.Current.CancellationToken), dialog =>
        {
            Assert.Equal(EditedTemplate, dialog.Content);
            dialog.DialogResult = DialogResult.Cancel;
        });
        Assert.Equal(new[] { "GET", "PUT", "GET" }, transport.Requests);
        XNamespace atom = "http://www.w3.org/2005/Atom";
        var stored = Assert.Single(transport.Entry.Element(atom + "content").Elements());
        var ns = stored.Name.Namespace;
        Assert.Equal(RegistrationId, (string)stored.Element(ns + "RegistrationId"));
        Assert.Equal("orders-template", (string)stored.Element(ns + "TemplateName"));
        Assert.Equal("synthetic-token", (string)stored.Element(ns + "FcmV1RegistrationId"));
        Assert.Equal("orders", (string)stored.Element(ns + "Tags"));
    });

    [Fact]
    public Task ChangedFcmV1TemplateRequiresAnObjectBeforeSending() => OnDesktopThread(async () =>
    {
        const string corrected = """{"items":[1,true,null,{"items":[]}]}""";
        var transport = new RegistrationTransport { ExpectedBody = corrected };
        using var http = new HttpClient(transport);
        using var main = new MainForm("");
        await WithDialog<TextForm>(main, () => main.EditRegistrationAsync(RegistrationClient(http), RegistrationId, TestContext.Current.CancellationToken), dialog =>
        {
            var input = Find<TextBox>(dialog, "txtContent");
            var ok = Find<Button>(dialog, "btnOk");
            foreach (var value in new[] { "null", "false", "42", "\"private\"", "[{}]" })
            {
                input.Text = value;
                ok.PerformClick();
                Assert.True(dialog.Visible);
                Assert.Equal(DialogResult.None, dialog.DialogResult);
                Assert.Equal(value, dialog.Content);
                Assert.Equal("Enter a JSON object for this registration template.", Find<Grouper>(dialog, "grouperCaption").GroupTitle);
                Assert.Equal(new[] { "GET" }, transport.Requests);
            }
            input.Text = corrected;
            ok.PerformClick();
        });
        Assert.Equal(new[] { "GET", "PUT" }, transport.Requests);
        Assert.Equal(1, transport.ValidatedWrites);
        Assert.Equal(corrected, transport.Field("BodyTemplate").Value);
    });

    [Fact]
    public Task UnchangedStoredScalarOpensAndClosesWithoutWriting() => OnDesktopThread(async () =>
    {
        var transport = new RegistrationTransport();
        transport.Field("BodyTemplate").ReplaceNodes(new XCData("42"));
        using var http = new HttpClient(transport);
        using var main = new MainForm("");
        await WithDialog<TextForm>(main, () => main.EditRegistrationAsync(RegistrationClient(http), RegistrationId, TestContext.Current.CancellationToken), dialog =>
        {
            Assert.Equal("42", dialog.Content);
            Find<Button>(dialog, "btnOk").PerformClick();
            Assert.Equal(DialogResult.OK, dialog.DialogResult);
        });
        Assert.Equal(new[] { "GET" }, transport.Requests);
        Assert.Empty(main.OwnedForms);
    });

    [Fact]
    public void JsonObjectRequirementIsScopedToSupportedRegistrationTypes()
    {
        const string channel = "https://example.test/channel";
        Assert.True(RegistrationTemplateEditor.RequiresJsonObject(new FcmV1TemplateRegistrationDescription("token", OriginalTemplate)));
        Assert.True(RegistrationTemplateEditor.RequiresJsonObject(new AppleTemplateRegistrationDescription(new string('a', 64), OriginalTemplate)));
        Assert.True(RegistrationTemplateEditor.RequiresJsonObject(new AdmTemplateRegistrationDescription("token", OriginalTemplate)));
        Assert.True(RegistrationTemplateEditor.RequiresJsonObject(new WindowsTemplateRegistrationDescription(channel, OriginalTemplate)));
        Assert.True(RegistrationTemplateEditor.RequiresJsonObject(new MpnsTemplateRegistrationDescription(channel, OriginalTemplate)));
        Assert.False(RegistrationTemplateEditor.RequiresJsonObject(new FcmTemplateRegistrationDescription("token", OriginalTemplate)));
        Assert.False(RegistrationTemplateEditor.RequiresJsonObject(new BaiduTemplateRegistrationDescription("user", "channel", OriginalTemplate)));
    }

    [Theory]
    [InlineData(HttpStatusCode.PreconditionFailed, "The registration version changed.")]
    [InlineData(HttpStatusCode.Conflict, "HTTP 409. Registration updates may be rate limited. Wait before reopening.")]
    [InlineData(HttpStatusCode.TooManyRequests, "The service is throttling updates. Wait before reopening.")]
    [InlineData(HttpStatusCode.ServiceUnavailable, "The registration update could not be confirmed.")]
    public Task FailedRegistrationUpdateKeepsAnEditableDraftWithoutRetry(HttpStatusCode result, string reason) => OnDesktopThread(async () =>
    {
        var transport = new RegistrationTransport(result);
        using var http = new HttpClient(transport);
        var client = RegistrationClient(http);
        using var main = new MainForm("");
        main.Show();
        await WithDialog<TextForm>(main, () => main.EditRegistrationAsync(client, RegistrationId, TestContext.Current.CancellationToken), dialog =>
        {
            Find<TextBox>(dialog, "txtContent").Text = EditedTemplate;
            Find<Button>(dialog, "btnOk").PerformClick();
        });

        Assert.Equal(new[] { "GET", "PUT" }, transport.Requests);
        Assert.Equal(1, transport.ValidatedWrites);
        Assert.Equal(OriginalTemplate, transport.Field("BodyTemplate").Value);
        var logs = Find<ListBox>(main, "lstLog").Items.Cast<string>().ToArray();
        Assert.Equal(reason + " Your draft is open. Reopen the registration and compare your edits before saving.", logs.Last());
        Assert.DoesNotContain(logs, message => message.Contains("private") || message.Contains("synthetic-token"));
        var draft = Assert.IsType<TextForm>(Assert.Single(main.OwnedForms));
        Assert.True(draft.Visible);
        Assert.False(draft.Modal);
        Assert.False(Find<Button>(draft, "btnOk").Visible);
        Assert.Equal("Draft kept in memory only. Copy your edits before closing.", Find<Grouper>(draft, "grouperCaption").GroupTitle);
        var text = Find<TextBox>(draft, "txtContent");
        Assert.False(text.ReadOnly);
        Assert.Equal(EditedTemplate, text.Text);
        text.AppendText(" ");
        Assert.Equal(EditedTemplate + " ", draft.Content);

        // Only an explicit reopen fetches the current version. The draft remains available.
        transport.Field("BodyTemplate").ReplaceNodes(new XCData("{\"order\":3}"));
        await WithDialog<TextForm>(main, () => main.EditRegistrationAsync(client, RegistrationId, TestContext.Current.CancellationToken), dialog =>
        {
            Assert.Equal("{\"order\":3}", dialog.Content);
            Assert.Equal(EditedTemplate + " ", draft.Content);
            dialog.DialogResult = DialogResult.Cancel;
        });
        Assert.True(draft.Visible);
        Find<Button>(draft, "btnCancel").PerformClick();
        Assert.Equal(new[] { "GET", "PUT", "GET" }, transport.Requests);
        await CloseAsync(main);
    });

    [Fact]
    public Task RecoveredRegistrationDraftSurvivesAConnectionSwitchAndStillProtectsExit() => OnDesktopThread(async () =>
    {
        var transport = new RegistrationTransport(HttpStatusCode.PreconditionFailed);
        using var http = new HttpClient(transport);
        using var main = new MainForm("");
        main.Show();
        var previous = new Broker();
        var replacement = new Broker("replacement.servicebus.windows.net");
        await ConnectAsync(main, previous);
        await WithDialog<TextForm>(main, () => main.EditRegistrationAsync(RegistrationClient(http), RegistrationId, TestContext.Current.CancellationToken), dialog =>
        {
            Find<TextBox>(dialog, "txtContent").Text = EditedTemplate;
            Find<Button>(dialog, "btnOk").PerformClick();
        });

        var draft = Assert.IsType<TextForm>(Assert.Single(main.OwnedForms));
        Assert.Equal(EditedTemplate, draft.Content);
        Find<TextBox>(draft, "txtContent").AppendText(" ");
        var log = Find<ListBox>(main, "lstLog").Items.Cast<string>();
        using (var other = new TextForm("Other editor", "content"))
        {
            other.Show(main);
            await ConnectAsync(main, replacement);
            Assert.False(previous.Disposed);
            Assert.Equal("Close the open message or listener windows before switching connections.", log.Last());
            other.Close();
        }

        await ConnectAsync(main, replacement);
        Assert.True(previous.Disposed);
        Assert.False(replacement.Disposed);
        Assert.Equal(replacement.FullyQualifiedNamespace, Find<TreeView>(main, "serviceBusTreeView").Nodes[0].Text);
        Assert.Same(draft, Assert.Single(main.OwnedForms));
        main.Close();
        Assert.True(main.Visible);
        Assert.StartsWith("A registration draft is open.", log.Last());
        Assert.True(draft.Visible);
        Assert.Equal(EditedTemplate + " ", draft.Content);
        Assert.Equal(new[] { "GET", "PUT" }, transport.Requests);
        draft.Close();
        await CloseAsync(main);
        Assert.True(replacement.Disposed);
    });

    [Theory]
    [InlineData("cancel")]
    [InlineData("timeout")]
    [InlineData("network")]
    public Task InterruptedRegistrationUpdateKeepsExactDraftAndDoesNotResend(string failure) => OnDesktopThread(async () =>
    {
        using var operation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        bool canceled = false;
        var transport = new RegistrationTransport
        {
            BeforeResponse = (method, token) =>
            {
                if (method != HttpMethod.Put) return;
                if (failure == "network") throw new HttpRequestException("private network error");
                if (failure == "timeout") throw new TaskCanceledException("private timeout");
                operation.Cancel();
                canceled = token.IsCancellationRequested;
                token.ThrowIfCancellationRequested();
            }
        };
        using var http = new HttpClient(transport);
        using var main = new MainForm("");
        main.Show();
        await WithDialog<TextForm>(main, () => main.EditRegistrationAsync(RegistrationClient(http), RegistrationId, operation.Token), dialog =>
        {
            Find<TextBox>(dialog, "txtContent").Text = EditedTemplate;
            Find<Button>(dialog, "btnOk").PerformClick();
        });
        Assert.Equal(failure == "cancel", canceled);
        Assert.Equal(new[] { "GET", "PUT" }, transport.Requests);
        Assert.Equal(1, transport.ValidatedWrites);
        var draft = Assert.IsType<TextForm>(Assert.Single(main.OwnedForms));
        Assert.Equal(EditedTemplate, draft.Content);
        Assert.False(Find<TextBox>(draft, "txtContent").ReadOnly);
        var logs = Find<ListBox>(main, "lstLog").Items.Cast<string>().ToArray();
        Assert.StartsWith("The registration update could not be confirmed.", logs.Last());
        Assert.DoesNotContain(logs, message => message.Contains("private"));
        draft.Close();
        await CloseAsync(main);
    });

    [Fact]
    public Task CancelWhileEditingKeepsTheDraftAndReportsNoSend() => OnDesktopThread(async () =>
    {
        using var operation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var transport = new RegistrationTransport();
        using var http = new HttpClient(transport);
        using var main = new MainForm("");
        main.Show();
        await WithDialog<TextForm>(main, () => main.EditRegistrationAsync(RegistrationClient(http), RegistrationId, operation.Token), dialog =>
        {
            Find<TextBox>(dialog, "txtContent").Text = EditedTemplate;
            operation.Cancel();
            Find<Button>(dialog, "btnOk").PerformClick();
        });
        Assert.Equal(new[] { "GET" }, transport.Requests);
        var log = Find<ListBox>(main, "lstLog").Items.Cast<string>().Last();
        Assert.StartsWith("The update was canceled before sending.", log);
        Assert.DoesNotContain("private", log);
        var draft = Assert.IsType<TextForm>(Assert.Single(main.OwnedForms));
        Assert.Equal(EditedTemplate, draft.Content);
        Assert.False(Find<TextBox>(draft, "txtContent").ReadOnly);
        draft.Close();
        await CloseAsync(main);
    });

    [Theory]
    [InlineData(HttpStatusCode.PreconditionFailed, false, false)]
    [InlineData(HttpStatusCode.Conflict, false, false)]
    [InlineData(HttpStatusCode.ServiceUnavailable, false, false)]
    [InlineData(HttpStatusCode.OK, true, false)]
    [InlineData(HttpStatusCode.OK, false, false)]
    [InlineData(HttpStatusCode.OK, false, true)]
    public Task NormalCloseResumesOnlyAfterAConfirmedRegistrationUpdate(HttpStatusCode status, bool cancel, bool hasDraft) => OnDesktopThread(async () =>
    {
        var sending = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var transport = new RegistrationTransport(status)
        {
            BeforeResponse = (method, _) => { if (method == HttpMethod.Put) sending.TrySetResult(); },
            WaitForUpdateResponse = release.Task
        };
        using var http = new HttpClient(transport);
        using var main = new MainForm("");
        main.Show();
        var log = Find<ListBox>(main, "lstLog").Items;
        var closed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        string logAtClose = null;
        int? ownedFormsAtClose = null;
        main.FormClosing += (_, args) =>
        {
            if (args.Cancel) return;
            logAtClose = log.Cast<string>().LastOrDefault();
            ownedFormsAtClose = main.OwnedForms.Length;
        };
        main.FormClosed += (_, _) => closed.TrySetResult();
        using var operation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var edit = WithDialog<TextForm>(main, () => main.EditRegistrationAsync(RegistrationClient(http), RegistrationId, operation.Token), dialog =>
        {
            Assert.Contains("unsaved edits are lost on exit", Find<Grouper>(dialog, "grouperCaption").GroupTitle);
            Find<TextBox>(dialog, "txtContent").Text = EditedTemplate;
            Find<Button>(dialog, "btnOk").PerformClick();
        });
        try
        {
            await sending.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
            if (hasDraft) TextForm.ShowRegistrationDraft(main, "other", OriginalTemplate);
            main.Close();
            Assert.True(main.Visible);
            Assert.Equal(hasDraft, main.Enabled);
            if (!hasDraft) Assert.StartsWith("Closing after the registration update succeeds.", log.Cast<string>().Last());
            if (cancel) operation.Cancel();
        }
        finally { release.TrySetResult(); }
        await edit;
        Assert.Equal(new[] { "GET", "PUT" }, transport.Requests);
        if (!hasDraft && !cancel && status == HttpStatusCode.OK)
        {
            await closed.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
            Assert.False(main.Visible);
            Assert.Equal("Updated registration " + RegistrationId + ".", logAtClose);
            Assert.Equal(0, ownedFormsAtClose);
            return;
        }

        Assert.True(main.Enabled);
        Assert.False(closed.Task.IsCompleted);
        const string closeCanceled = "Close canceled because the registration update was not confirmed.";
        if (hasDraft)
            Assert.DoesNotContain(closeCanceled, log.Cast<string>());
        else
            Assert.Contains(closeCanceled, log.Cast<string>());
        var draft = Assert.IsType<TextForm>(Assert.Single(main.OwnedForms));
        var expected = hasDraft ? OriginalTemplate : EditedTemplate;
        Assert.Equal(expected, draft.Content);
        Find<TextBox>(draft, "txtContent").AppendText(" ");
        main.Close();
        Assert.True(main.Visible);
        Assert.True(draft.Visible);
        Assert.Equal(expected + " ", draft.Content);
        Assert.StartsWith("A registration draft is open.", log.Cast<string>().Last());
        Find<Button>(draft, "btnCancel").PerformClick();
        Assert.DoesNotContain(log.Cast<string>(), message => message.Contains("private"));
        await CloseAsync(main);
    });

    [Fact]
    public Task RegistrationFetchHonorsAnIndependentOperationToken() => OnDesktopThread(async () =>
    {
        using var operation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var transport = new RegistrationTransport
        {
            BeforeResponse = (_, token) =>
            {
                operation.Cancel();
                token.ThrowIfCancellationRequested();
            }
        };
        using var http = new HttpClient(transport);
        using var main = new MainForm("");
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            main.EditRegistrationAsync(RegistrationClient(http), RegistrationId, operation.Token));
        Assert.Equal(new[] { "GET" }, transport.Requests);
        Assert.Empty(main.OwnedForms);
    });

    [Theory]
    [InlineData(true, "The returned registration ID does not match. Reopen with the exact ID, including capitalization.")]
    [InlineData(false, "This registration has no existing JSON body template to edit.")]
    public Task RegistrationRequiresExactIdentityAndAnExistingBody(bool differentCase, string guidance) => OnDesktopThread(async () =>
    {
        var transport = new RegistrationTransport();
        if (differentCase)
            transport.Field("RegistrationId").Value = RegistrationId.ToLowerInvariant();
        else
        {
            var body = transport.Field("BodyTemplate");
            body.RemoveNodes();
            body.SetAttributeValue(RegistrationTransport.Nil, "true");
        }
        using var http = new HttpClient(transport);
        using var main = new MainForm("");
        await main.EditRegistrationAsync(RegistrationClient(http), RegistrationId, TestContext.Current.CancellationToken);
        Assert.Equal(guidance, Find<ListBox>(main, "lstLog").Items.Cast<string>().Last());
        Assert.Empty(main.OwnedForms);
        Assert.Equal(new[] { "GET" }, transport.Requests);
    });

    [Theory]
    [InlineData("{\"private\": }", true)]
    [InlineData("{\"private\": }", false)]
    [InlineData("<not-xml", true)]
    [InlineData("<not-xml", false)]
    public Task MalformedStoredJsonCanBeCorrectedOrCanceledWithoutAnInvalidPut(string broken, bool correct) => OnDesktopThread(async () =>
    {
        var transport = new RegistrationTransport();
        transport.Field("BodyTemplate").ReplaceNodes(new XCData(broken));
        using var http = new HttpClient(transport);
        using var main = new MainForm("");
        await WithDialog<TextForm>(main, () => main.EditRegistrationAsync(RegistrationClient(http), RegistrationId, TestContext.Current.CancellationToken), dialog =>
        {
            Assert.Equal(broken, dialog.Content);
            var input = Find<TextBox>(dialog, "txtContent");
            var ok = Find<Button>(dialog, "btnOk");
            foreach (var invalid in new[] { broken, "{bad" })
            {
                input.Text = invalid;
                ok.PerformClick();
                Assert.True(dialog.Visible);
                Assert.Equal(DialogResult.None, dialog.DialogResult);
                Assert.StartsWith("Invalid JSON.", Find<Grouper>(dialog, "grouperCaption").GroupTitle);
                Assert.Equal(new[] { "GET" }, transport.Requests);
            }
            if (correct)
            {
                input.Text = EditedTemplate;
                ok.PerformClick();
            }
            else dialog.DialogResult = DialogResult.Cancel;
        });
        Assert.Equal(correct ? 1 : 0, transport.ValidatedWrites);
        Assert.Equal(correct ? EditedTemplate : broken, transport.Field("BodyTemplate").Value);
        Assert.DoesNotContain(Find<ListBox>(main, "lstLog").Items.Cast<string>(), line => line.Contains("private"));
    });

    [Fact]
    public Task RegistrationMenuRejectsXmlWithoutWriting() => OnDesktopThread(async () =>
    {
        var transport = new RegistrationTransport();
        transport.Field("BodyTemplate").ReplaceNodes(new XCData("  <private />"));
        using var main = new MainForm("", () => new HttpClient(transport));
        main.Show();
        var file = (ToolStripMenuItem)Assert.Single(main.Controls.OfType<MenuStrip>()).Items["fileToolStripMenuItem"];
        var command = file.DropDownItems.Cast<ToolStripItem>().Single(item => item.Text == "Edit Notification Hub registration template");
        await WithDialog<ParameterForm>(main, async () =>
        {
            command.PerformClick();
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(5));
            while (!command.Enabled) await Task.Delay(10, timeout.Token);
        }, prompt =>
        {
            var field = Find<TextBox>(prompt, "txtNotification Hubs connection string");
            Assert.True(field.UseSystemPasswordChar);
            field.Text = RegistrationConnection();
            Find<TextBox>(prompt, "txtHub name").Text = "test-hub";
            Find<TextBox>(prompt, "txtRegistration ID").Text = RegistrationId;
            Find<Button>(prompt, "btnOk").PerformClick();
        });
        Assert.Equal(new[] { "GET" }, transport.Requests);
        Assert.Empty(main.OwnedForms);
        var log = Find<ListBox>(main, "lstLog").Items.Cast<string>().ToArray();
        Assert.Equal("This registration has no existing JSON body template to edit.", log.Last());
        Assert.DoesNotContain(log, message => message.Contains("private") || message.Contains("SharedAccessKey"));
        await CloseAsync(main);
    });

    [Fact]
    public void RegistrationTemplateEditsRoundTripBodyAndAllowClearingTheName()
    {
        var template = new FcmV1TemplateRegistrationDescription("synthetic-token", OriginalTemplate) { TemplateName = "original" };
        Assert.Equal(OriginalTemplate, RegistrationTemplateEditor.ReadBody(template));
        Assert.True(RegistrationTemplateEditor.UpdateProperty(template, "BodyTemplate", EditedTemplate));
        Assert.Equal(EditedTemplate, template.BodyTemplate.Value);
        Assert.Equal("original", template.TemplateName);

        foreach (var name in new[] { "renamed", "", null })
        {
            Assert.True(RegistrationTemplateEditor.UpdateProperty(template, "TemplateName", name));
            Assert.Equal(name, template.TemplateName);
            Assert.Equal(EditedTemplate, RegistrationTemplateEditor.ReadBody(template));
        }
        Assert.Equal("synthetic-token", template.FcmV1RegistrationId);
    }

    [Fact]
    public void RegistrationTemplateEditsRejectIncompatibleValuesAndUnrelatedFields()
    {
        var template = new FcmV1TemplateRegistrationDescription("synthetic-token", OriginalTemplate)
        {
            RegistrationId = RegistrationId, TemplateName = "original"
        };
        Assert.False(RegistrationTemplateEditor.UpdateProperty(template, "BodyTemplate", null));
        Assert.False(RegistrationTemplateEditor.UpdateProperty(template, "BodyTemplate", 42));
        Assert.False(RegistrationTemplateEditor.UpdateProperty(template, "TemplateName", 42));
        Assert.False(RegistrationTemplateEditor.UpdateProperty(template, "RegistrationId", "changed"));
        Assert.Equal(RegistrationId, template.RegistrationId);
        Assert.Equal(OriginalTemplate, template.BodyTemplate.Value);
        Assert.Equal("original", template.TemplateName);

        var plain = new FcmV1RegistrationDescription("synthetic-token");
        Assert.Null(RegistrationTemplateEditor.ReadBody(plain));
        Assert.False(RegistrationTemplateEditor.UpdateProperty(plain, "BodyTemplate", EditedTemplate));
        Assert.False(RegistrationTemplateEditor.UpdateProperty(plain, "TemplateName", "new name"));
    }

    [Fact]
    public async Task SubsequentSaveUsesTheReopenedAtomVersion()
    {
        var transport = new RegistrationTransport();
        using var http = new HttpClient(transport);
        INotificationHubClient client = RegistrationClient(http);
        var first = await client.GetRegistrationAsync<RegistrationDescription>(RegistrationId, TestContext.Current.CancellationToken);
        Assert.Equal("1", first.ETag);
        Assert.True(RegistrationTemplateEditor.UpdateProperty(first, "BodyTemplate", EditedTemplate));
        var updated = await client.UpdateRegistrationAsync(first, TestContext.Current.CancellationToken);
        Assert.Equal("2", updated.ETag);
        XNamespace atom = "http://www.w3.org/2005/Atom";
        Assert.Equal(atom + "entry", transport.Entry.Name);
        var content = Assert.Single(transport.Entry.Elements(atom + "content"));
        Assert.Equal("application/xml", (string)content.Attribute("type"));
        var record = Assert.Single(content.Elements());
        Assert.Equal("2", (string)record.Element(record.Name.Namespace + "ETag"));
        var reopened = await client.GetRegistrationAsync<RegistrationDescription>(RegistrationId, TestContext.Current.CancellationToken);
        Assert.Equal("2", reopened.ETag);
        Assert.Equal(EditedTemplate, RegistrationTemplateEditor.ReadBody(reopened));
        transport.ExpectedBody = OriginalTemplate;
        Assert.True(RegistrationTemplateEditor.UpdateProperty(reopened, "BodyTemplate", OriginalTemplate));
        var second = await client.UpdateRegistrationAsync(reopened, TestContext.Current.CancellationToken);
        Assert.Equal("3", second.ETag);
        Assert.Equal(new[] { "GET", "PUT", "GET", "PUT" }, transport.Requests);
        Assert.Equal(2, transport.ValidatedWrites);
    }

    private static NotificationHubClient RegistrationClient(HttpClient http) =>
        RegistrationTemplateEditor.CreateClient(RegistrationConnection(), "test-hub", http);

    private static string RegistrationConnection()
    {
        var testKey = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        return $"Endpoint=sb://offline.invalid/;SharedAccessKeyName=offline;SharedAccessKey={testKey}";
    }

    private sealed class RegistrationTransport(HttpStatusCode update = HttpStatusCode.OK) : HttpMessageHandler
    {
        internal static readonly XName Nil = XName.Get("nil", "http://www.w3.org/2001/XMLSchema-instance");
        internal readonly List<string> Requests = new();
        internal int ValidatedWrites;
        internal Task WaitForUpdateResponse = Task.CompletedTask;
        internal string ExpectedBody = EditedTemplate;
        private int version = 1;
        private string Version => version.ToString(System.Globalization.CultureInfo.InvariantCulture);
        private string QuotedVersion => "\"" + Version + "\"";
        internal Action<HttpMethod, CancellationToken> BeforeResponse;
        internal XElement Entry = CreateEntry();
        internal XElement Field(string name) => Entry.Descendants().Single(node => node.Name.LocalName == name);

        private static XElement CreateEntry()
        {
            var record = new FcmV1TemplateRegistrationDescription("synthetic-token", OriginalTemplate, new[] { "orders" })
            {
                RegistrationId = PilotQueueTests.RegistrationId, TemplateName = "orders-template"
            };
            XNamespace atom = "http://www.w3.org/2005/Atom";
            var stored = XElement.Parse(record.Serialize());
            stored.AddFirst(new XElement(stored.Name.Namespace + "ETag", "1"));
            return new XElement(atom + "entry", new XElement(atom + "content", new XAttribute("type", "application/xml"), stored));
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request.Method.Method);
            Assert.Equal("/test-hub/registrations/" + RegistrationId, request.RequestUri.AbsolutePath);
            if (request.Method == HttpMethod.Put)
            {
                Assert.Equal(QuotedVersion, Assert.Single(request.Headers.GetValues("If-Match")));
                var sent = XElement.Parse(await request.Content.ReadAsStringAsync(cancellationToken));
                // SDK 4.2.0 targets the ID in the URI and clears it on the serialized clone.
                var id = sent.Descendants().Single(node => node.Name.LocalName == "RegistrationId");
                Assert.Equal("true", (string)id.Attribute(Nil));
                Assert.Empty(id.Value);
                Assert.Equal(ExpectedBody, sent.Descendants().Single(node => node.Name.LocalName == "BodyTemplate").Value);
                ValidatedWrites++;
                BeforeResponse?.Invoke(request.Method, cancellationToken);
                await WaitForUpdateResponse.WaitAsync(cancellationToken);
                if (update != HttpStatusCode.OK)
                    return new HttpResponseMessage(update)
                    {
                        RequestMessage = request, ReasonPhrase = "private reason",
                        Content = new StringContent("<Error><Detail>private response</Detail></Error>")
                    };
                // SDK 4.2.0 sends an Atom entry with the original ETag. Change only
                // the service copy after validating the unmodified request.
                Entry = new XElement(sent);
                version++;
                Field("ETag").Value = Version;
                Field("RegistrationId").RemoveAttributes();
                Field("RegistrationId").Value = RegistrationId;
            }
            else BeforeResponse?.Invoke(request.Method, cancellationToken);
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                RequestMessage = request,
                Content = new StringContent(Entry.ToString(SaveOptions.DisableFormatting), Encoding.UTF8, "application/atom+xml")
            };
            response.Headers.TryAddWithoutValidation("ETag", QuotedVersion);
            return response;
        }
    }

    private static async Task WithDialog<T>(MainForm main, Func<Task> start, Action<T> interact) where T : Form
    {
        using var timer = new System.Windows.Forms.Timer { Interval = 20 };
        bool opened = false;
        Exception error = null;
        timer.Tick += (_, _) =>
        {
            var dialogs = main.OwnedForms.Where(form => form.Modal && form.Visible).ToArray();
            if (dialogs.Length == 0) return;
            timer.Stop();
            try
            {
                Assert.False(opened, "An unexpected second dialog opened.");
                opened = true;
                interact(Assert.IsType<T>(Assert.Single(dialogs)));
                timer.Start();
            }
            catch (Exception ex)
            {
                error = ex;
                foreach (var dialog in dialogs) dialog.DialogResult = DialogResult.Cancel;
            }
        };
        timer.Start();
        await start();
        if (error != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error).Throw();
        Assert.True(opened, "The production dialog did not open.");
    }
}
