using System;
using System.Drawing;
using System.Windows.Forms;

namespace FindSubtitles
{
    class LanguageChoice : ComboBox
    {
        const int FlagWide = 22;

        public LanguageChoice()
        {
            DropDownStyle = ComboBoxStyle.DropDownList;
            DrawMode = DrawMode.OwnerDrawFixed;
            ItemHeight = 20;
            MaxDropDownItems = 16;
            Items.Add(Texts.FollowWindows);
            foreach (var choice in AppLanguage.Choices) Items.Add(choice.Value);
            var saved = AppLanguage.Saved();
            SelectedIndex = Array.FindIndex(AppLanguage.Choices, choice => choice.Key == saved) + 1;
        }

        public string Code
        {
            get { return CodeAt(SelectedIndex); }
        }

        static string CodeAt(int index)
        {
            return index <= 0 ? AppLanguage.FollowWindows : AppLanguage.Choices[index - 1].Key;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var isMirrored = RightToLeft == RightToLeft.Yes;
            var flagLeft = isMirrored ? e.Bounds.Right - 4 - FlagWide : e.Bounds.Left + 4;
            var wordsLeft = isMirrored ? e.Bounds.Left + 4 : flagLeft + FlagWide + 6;
            var flag = new Rectangle(flagLeft, e.Bounds.Top + 3, FlagWide, e.Bounds.Height - 6);
            var words = new Rectangle(wordsLeft, e.Bounds.Top, e.Bounds.Width - FlagWide - 14, e.Bounds.Height);
            var side = isMirrored ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : TextFormatFlags.Left;
            e.DrawBackground();
            Flags.Draw(e.Graphics, AppLanguage.Resolve(CodeAt(e.Index)), flag);
            var name = Items[e.Index].ToString();
            TextRenderer.DrawText(e.Graphics, name, e.Font, words, e.ForeColor, side | TextFormatFlags.VerticalCenter);
        }
    }
}
