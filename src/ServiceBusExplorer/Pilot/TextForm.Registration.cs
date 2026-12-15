using System.Windows.Forms;
using ServiceBusExplorer.Helpers;

namespace ServiceBusExplorer.Forms
{
    public partial class TextForm
    {
        internal bool IsRegistrationDraft { get; private set; }

        internal void ValidateJsonTemplateOnSave(string original, bool requireObject)
        {
            var storedError = RegistrationTemplateEditor.JsonError(original);
            if (storedError != null) grouperCaption.GroupTitle = storedError;
            FormClosing += (_, e) =>
            {
                if (DialogResult != DialogResult.OK) return;
                var guidance = RegistrationTemplateEditor.JsonError(Content, requireObject && Content != original);
                if (guidance == null) return;
                e.Cancel = true;
                DialogResult = DialogResult.None;
                grouperCaption.GroupTitle = guidance;
                txtContent.Focus();
            };
        }

        internal static void ShowRegistrationDraft(Form owner, string registrationId, string content)
        {
            // Keep the draft available while the user reopens the current registration.
            // This window owns no client or version and cannot submit another write.
            var draft = new TextForm($"Unsaved registration draft — {registrationId}",
                "Draft kept in memory only. Copy your edits before closing.", content, hideOpen: true)
            {
                IsRegistrationDraft = true
            };
            draft.btnClear.Visible = false;
            draft.btnOk.Visible = false;
            draft.btnCancel.Text = "Close";
            draft.Show(owner);
        }
    }
}
