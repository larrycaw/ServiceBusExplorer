using System;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using ServiceBusExplorer.Utilities.Helpers;

namespace ServiceBusExplorer.Helpers
{
    internal static class MessageExportDialog
    {
        internal static void Save(Control owner, SaveFileDialog dialog, DesktopMessage[] messages,
            Func<bool, (string Path, bool Overwrite, bool BodyOnly)> chooseFile,
            WriteToLogDelegate log, Func<bool> stillCurrent)
        {
            try
            {
                var batch = messages.Length > 1;
                var file = chooseFile == null ? Choose(owner, dialog, batch) : chooseFile(batch);
                if (string.IsNullOrWhiteSpace(file.Path) || owner.IsDisposed || !owner.Visible) return;
                if (!stillCurrent())
                {
                    log("Cannot save because the selection changed. Select the messages again.");
                    return;
                }

                PilotMessageExport.Write(file.Path, messages, file.Overwrite, file.BodyOnly);
            }
            catch (NotSupportedException ex)
            {
                log($"Cannot save messages. {ex.Message}");
            }
            catch (ArgumentException)
            {
                log("Cannot save messages. Choose a valid file name matching the selected file type.");
            }
            catch (Exception)
            {
                log("Cannot save messages. Check the destination and write permissions, then try again.");
            }
        }

        private static (string Path, bool Overwrite, bool BodyOnly) Choose(Control owner, SaveFileDialog dialog, bool batch)
        {
            dialog.Reset();
            dialog.Title = batch ? "Save selected messages" : "Save message";
            dialog.RestoreDirectory = true;
            dialog.Filter = "JSON template (*.json)|*.json" + (batch ? "" : "|Binary file (body only) (*.bin)|*.bin");
            dialog.FileName = "BrokeredMessage_" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
            // Confirm the final path, including the extension selected by the user.
            dialog.AddExtension = false;
            dialog.OverwritePrompt = false;
            if (dialog.ShowDialog(owner) != DialogResult.OK) return default;

            var bodyOnly = !batch && dialog.FilterIndex == 2;
            var path = dialog.FileName;
            if (!Path.HasExtension(path)) path += bodyOnly ? ".bin" : ".json";
            var overwrite = File.Exists(path);
            if (overwrite && MessageBox.Show(owner, $"Replace the existing file?\n{path}", dialog.Title,
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return default;

            return (path, overwrite, bodyOnly);
        }
    }
}
