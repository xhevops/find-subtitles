using System.Windows.Forms;

namespace FindSubtitles
{
    static class Mirror
    {
        public static void Apply(Form form)
        {
            if (!AppLanguage.IsRightToLeft()) return;
            form.RightToLeft = RightToLeft.Yes;
            form.RightToLeftLayout = true;
            form.Load += (sender, e) => Flip(form);
        }

        static void Flip(Control parent)
        {
            var isPlacedByHand = parent is Panel && !(parent is FlowLayoutPanel);
            foreach (Control child in parent.Controls)
            {
                if (isPlacedByHand) MoveAcross(parent, child);
                Flip(child);
            }
        }

        static void MoveAcross(Control parent, Control child)
        {
            child.Left = parent.Width - child.Right;
            child.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }
    }
}
