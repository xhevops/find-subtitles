using System.Windows.Forms;

namespace FindSubtitles
{
    static class Box
    {
        public static DialogResult Show(string text, string title, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            var mirrored = MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign;
            var options = AppLanguage.IsRightToLeft() ? mirrored : 0;
            return MessageBox.Show(text, title, buttons, icon, MessageBoxDefaultButton.Button1, options);
        }
    }
}
