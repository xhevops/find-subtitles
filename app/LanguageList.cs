using System.Drawing;
using System.Windows.Forms;

namespace FindSubtitles
{
    class LanguageList : CheckedListBox
    {
        public int DividerIndex = -1;

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index != DividerIndex)
            {
                base.OnDrawItem(e);
                return;
            }
            var middle = e.Bounds.Top + e.Bounds.Height / 2;
            using (var back = new SolidBrush(BackColor))
            {
                e.Graphics.FillRectangle(back, e.Bounds);
            }
            e.Graphics.DrawLine(SystemPens.ControlDark, e.Bounds.Left + 4, middle, e.Bounds.Right - 4, middle);
        }
    }
}
