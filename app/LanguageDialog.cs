using System.Drawing;
using System.Windows.Forms;

namespace FindSubtitles
{
    class LanguageDialog : Form
    {
        const int Edge = 16;
        const int Wide = 260;

        readonly LanguageChoice choice = new LanguageChoice();

        public LanguageDialog()
        {
            Text = "Find Subtitles";
            Font = new Font("Segoe UI", 9);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(Edge);

            var label = new Label { Text = Texts.ProgramLanguage, AutoSize = true, Margin = new Padding(0, 0, 0, 4) };
            choice.Size = new Size(Wide, 26);
            choice.Margin = new Padding(0, 0, 0, 14);
            var ok = new Button { Text = "OK", DialogResult = DialogResult.OK };
            ok.SetBounds(Wide - 96, 0, 96, 28);
            var buttons = new Panel { Size = new Size(Wide, 28), Margin = new Padding(0) };
            buttons.Controls.Add(ok);

            var stack = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false };
            stack.AutoSize = true;
            stack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            stack.Location = new Point(Edge, Edge);
            stack.Controls.AddRange(new Control[] { label, choice, buttons });
            Controls.Add(stack);

            AcceptButton = ok;
            ActiveControl = choice;
            Mirror.Apply(this);
        }

        public string Code
        {
            get { return choice.Code; }
        }
    }
}
