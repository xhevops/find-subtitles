using System;
using System.Drawing;
using System.Windows.Forms;

namespace FindSubtitles
{
    class UpdateDialog : Form
    {
        const int Edge = 16;
        const int Wide = 400;
        const int Between = 8;

        UpdateDialog(string version)
        {
            Text = Texts.FindTitle;
            Font = new Font("Segoe UI", 9);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(Edge);

            var update = Choice(Texts.UpdateButton, DialogResult.OK, Wide);
            var notNow = Choice(Texts.NotNow, DialogResult.Cancel, update.Left - Between);
            var skip = new LinkLabel { Text = Texts.SkipVersion, AutoSize = true, Location = new Point(0, 6) };
            skip.Font = new Font(Font.FontFamily, 8.25f);
            skip.LinkClicked += (sender, e) => { DialogResult = DialogResult.Ignore; };
            var buttons = new Panel { Size = new Size(Wide, 28), Margin = new Padding(0, 10, 0, 0) };
            buttons.Controls.AddRange(new Control[] { skip, notNow, update });

            var stack = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false };
            stack.AutoSize = true;
            stack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            stack.Location = new Point(Edge, Edge);
            stack.Controls.Add(Line(string.Format(Texts.UpdateAvailable, version), FontStyle.Bold));
            stack.Controls.Add(Line(Texts.UpdateHint, 0));
            stack.Controls.Add(buttons);
            Controls.Add(stack);

            AcceptButton = update;
            CancelButton = notNow;
            ActiveControl = update;
            Mirror.Apply(this);
        }

        public static string Offer(Form owner, Release release, bool evenIfSkipped)
        {
            if (release == null) return null;
            var isSilenced = Updater.IsSkipped(release.Version) || Updater.IsQuiet();
            if (!evenIfSkipped && isSilenced) return null;

            DialogResult answer;
            using (var dialog = new UpdateDialog(release.Version))
            {
                answer = dialog.ShowDialog(owner);
            }
            if (answer == DialogResult.OK)
            {
                Updater.Pending = release;
                return string.Format(Texts.UpdateOnClose, release.Version);
            }
            if (answer != DialogResult.Ignore)
            {
                Updater.AskLater();
                return null;
            }
            Updater.Skip(release.Version);
            ExplorerMenu.Register(Application.ExecutablePath);
            return null;
        }

        Button Choice(string text, DialogResult result, int right)
        {
            var wide = Math.Max(96, TextRenderer.MeasureText(text, Font).Width + 28);
            var button = new Button { Text = text, DialogResult = result };
            button.SetBounds(right - wide, 0, wide, 28);
            return button;
        }

        Label Line(string text, FontStyle style)
        {
            var label = new Label { Text = text, AutoSize = true };
            label.Font = new Font(Font, style);
            label.MaximumSize = new Size(Wide, 0);
            label.Margin = new Padding(0, 0, 0, 6);
            return label;
        }
    }
}
