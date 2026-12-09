using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FindSubtitles
{
    class LanguagesWindow : Form
    {
        const int Edge = 14;
        const int Wide = 340;
        const int ButtonWide = 120;
        const int ChoiceWide = 190;
        const string ReportPage = "https://github.com/xhevops/find-subtitles/issues/new";
        const int Inside = 12;
        const string Divider = "";

        readonly LanguageList list = new LanguageList();
        readonly TextBox search = new TextBox();
        readonly TextBox other = new TextBox();
        readonly TextBox userName = new TextBox();
        readonly TextBox password = new TextBox { UseSystemPasswordChar = true };
        readonly Button saveAccount = new Button { Text = Texts.SaveAccount };
        readonly Button forget = new Button { Text = Texts.ForgetAccount };
        readonly Label accountState = new Label();
        readonly Label intro = new Label();
        readonly Label updateState = new Label();
        readonly Timer ageTimer = new Timer { Interval = 5000 };
        readonly Button checkUpdates = new Button { Text = Texts.CheckUpdates };
        readonly LanguageChoice programLanguage = new LanguageChoice();
        string checkResult = "";
        DateTime checkedAt;
        readonly HashSet<string> ticked = new HashSet<string>();
        readonly List<string> shown = new List<string>();

        bool isFilling;

        public LanguagesWindow()
        {
            Text = Texts.SettingsTitle;
            Font = new Font("Segoe UI", 9);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(Edge);

            var languages = Section(Texts.SectionLanguages, LanguagesColumn());
            var about = Section(Texts.SectionAbout, AboutColumn());
            about.Margin = new Padding(0, Inside, 0, 0);
            var right = Column();
            right.Margin = new Padding(Inside, 0, 0, 0);
            right.Controls.AddRange(new Control[] { Section(Texts.AccountHeading, AccountColumn()), about });

            var sections = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            sections.AutoSize = true;
            sections.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            sections.Location = new Point(Edge, Edge);
            sections.Controls.AddRange(new Control[] { languages, right });
            Controls.Add(sections);
            Load += (sender, e) => list.Height += Math.Max(0, right.Height - languages.Height);

            ActiveControl = search;
            AcceptButton = saveAccount;
            KeyPreview = true;
            KeyDown += (sender, e) => { if (e.KeyCode == Keys.Escape) Close(); };
            FormClosing += (sender, e) => SaveOther();
            Shown += (sender, e) => LookForUpdate();
            ageTimer.Tick += (sender, e) => ShowAge();
            FormClosed += (sender, e) => ageTimer.Dispose();
            Mirror.Apply(this);
        }

        Control LanguagesColumn()
        {
            var selected = Settings.ReadLanguages();
            foreach (var code in selected.Where(Languages.IsKnown)) ticked.Add(code);

            Flow(intro, selected.Count == 0 ? Texts.NoneTicked : Texts.Intro);
            search.Size = new Size(Wide, 24);
            search.Margin = new Padding(0, 0, 0, 8);
            search.TextChanged += (sender, e) => FillList();

            list.Size = new Size(Wide, 232);
            list.IntegralHeight = false;
            list.Margin = new Padding(0, 0, 0, 10);
            list.CheckOnClick = true;
            list.ItemCheck += (sender, e) => LanguageTicked(e);
            FillList();

            other.Size = new Size(Wide, 24);
            other.Margin = new Padding(0, 0, 0, 8);
            other.Text = SavedExtras();
            other.Leave += (sender, e) => SaveOther();

            var column = Column();
            column.Controls.AddRange(new Control[] { intro, Line(Texts.FindLanguage, 2), search, list });
            column.Controls.AddRange(new Control[] { Line(Texts.OtherCodes, 2), other, Note(Texts.SavedAtOnce, 0) });
            return column;
        }

        Control AccountColumn()
        {
            saveAccount.SetBounds(0, 0, ButtonWidth(saveAccount), 28);
            saveAccount.Click += (sender, e) => SaveAccount();
            forget.SetBounds(Wide - ButtonWidth(forget), 0, ButtonWidth(forget), 28);
            forget.Click += (sender, e) => Forget();
            var buttons = new Panel { Size = new Size(Wide, 28), Margin = new Padding(0, 0, 0, 6) };
            buttons.Controls.AddRange(new Control[] { saveAccount, forget });

            userName.Size = new Size(Wide, 24);
            userName.Margin = new Padding(0, 0, 0, 8);
            userName.TextChanged += (sender, e) => ShowSaveButton();
            password.Size = new Size(Wide, 24);
            password.Margin = new Padding(0, 0, 0, 10);
            password.TextChanged += (sender, e) => ShowSaveButton();
            Flow(accountState, "");

            var column = Column();
            column.Controls.AddRange(new Control[] { Line(Texts.Limits, 12), Line(Texts.UserName, 2), userName });
            column.Controls.AddRange(new Control[] { Line(Texts.Password, 2), password, buttons, accountState });
            column.Controls.Add(Note(Texts.NotePassword, 0));

            Account.Load();
            ShowAccount();
            return column;
        }

        Control AboutColumn()
        {
            var credit = new LinkLabel { Text = Texts.Credit, AutoSize = true, Margin = new Padding(0, 10, 0, 0) };
            credit.LinkClicked += (sender, e) => Process.Start(OpenSubtitles.Site);

            var report = new LinkLabel { Text = Texts.ReportLink, AutoSize = true, Margin = new Padding(0, 6, 0, 0) };
            report.LinkClicked += (sender, e) => Process.Start(ReportPage);

            PlaceRight(checkUpdates);
            checkUpdates.Click += (sender, e) => CheckUpdates();
            var version = Heading(string.Format(Texts.VersionNow, new Version(Application.ProductVersion).ToString(3)));
            version.Location = new Point(0, 5);
            var updates = new Panel { Size = new Size(Wide, 26), Margin = new Padding(0, 0, 0, 6) };
            updates.Controls.AddRange(new Control[] { version, checkUpdates });
            Flow(updateState, "");
            updateState.Visible = false;

            var languageLabel = Line(Texts.ProgramLanguage, 0);
            languageLabel.Location = new Point(0, 5);
            var language = new Panel { Size = new Size(Wide, 26), Margin = new Padding(0, 4, 0, 12) };
            language.Controls.AddRange(new Control[] { languageLabel, ProgramLanguageChoice() });

            var column = Column();
            column.Controls.AddRange(new Control[] { updates, updateState, language, Note(Texts.NoteSent, 2) });
            column.Controls.AddRange(new Control[] { Note(Texts.NoteVideo, 0), credit, report });
            return column;
        }

        GroupBox Section(string title, Control content)
        {
            var box = new GroupBox { Text = title, Margin = new Padding(0) };
            box.Font = new Font(Font, FontStyle.Bold);
            content.Font = Font;
            content.Location = new Point(Inside, 28);
            content.SizeChanged += (sender, e) => Fit(box, content);
            box.Controls.Add(content);
            Fit(box, content);
            return box;
        }

        static void Fit(Control box, Control content)
        {
            box.Size = new Size(content.Right + Inside, content.Bottom + Inside);
        }

        Control ProgramLanguageChoice()
        {
            programLanguage.Size = new Size(ChoiceWide - 2, 26);
            programLanguage.Location = new Point(Wide - ChoiceWide, 0);
            programLanguage.SelectedIndexChanged += (sender, e) => ChangeProgramLanguage();
            return programLanguage;
        }

        int ButtonWidth(Button button)
        {
            return Math.Max(ButtonWide, TextRenderer.MeasureText(button.Text, Font).Width + 20);
        }

        void PlaceRight(Button button)
        {
            var wide = TextRenderer.MeasureText(button.Text, Font).Width + 28;
            button.SetBounds(Wide - wide, 0, wide, 26);
        }

        static FlowLayoutPanel Column()
        {
            var column = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false };
            column.AutoSize = true;
            column.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            column.MinimumSize = new Size(Wide, 0);
            return column;
        }

        static Label Line(string text, int below)
        {
            var label = new Label();
            Flow(label, text);
            label.Margin = new Padding(0, 0, 0, below);
            return label;
        }

        Label Heading(string text)
        {
            var label = Line(text, 4);
            label.Font = new Font(Font, FontStyle.Bold);
            return label;
        }

        static Label Note(string text, int below)
        {
            var label = Line(text, below);
            label.Font = new Font("Segoe UI", 8.25f);
            label.ForeColor = Color.FromArgb(96, 96, 96);
            return label;
        }

        static void Flow(Label label, string text)
        {
            label.Text = text;
            label.AutoSize = true;
            label.MaximumSize = new Size(Wide, 0);
            label.Margin = new Padding(0, 0, 0, 8);
        }

        void FillList()
        {
            var wanted = search.Text.Trim();
            var matches = Languages.Known.Where(language => Matches(language, wanted)).Select(language => language.Key);
            isFilling = true;
            shown.Clear();
            shown.AddRange(matches.OrderBy(code => ticked.Contains(code) ? 0 : 1));
            var tickedCount = shown.Count(ticked.Contains);
            var isMixed = tickedCount > 0 && tickedCount < shown.Count;
            if (isMixed) shown.Insert(tickedCount, Divider);
            list.DividerIndex = isMixed ? tickedCount : -1;
            list.Items.Clear();
            foreach (var code in shown)
            {
                var name = code == Divider ? "" : Languages.NameOf(code) + "  (" + code + ")";
                list.Items.Add(name, ticked.Contains(code));
            }
            isFilling = false;
        }

        static bool Matches(KeyValuePair<string, string> language, string wanted)
        {
            var candidates = new[] { language.Value, Languages.NameOf(language.Key), language.Key };
            return candidates.Any(text => text.IndexOf(wanted, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        void LanguageTicked(ItemCheckEventArgs e)
        {
            if (isFilling) return;
            if (shown[e.Index] == Divider)
            {
                e.NewValue = e.CurrentValue;
                return;
            }
            if (e.NewValue == CheckState.Checked) ticked.Add(shown[e.Index]);
            else ticked.Remove(shown[e.Index]);
            SaveLanguages();
        }

        void SaveOther()
        {
            if (other.Text == SavedExtras()) return;
            var invalid = Languages.Split(other.Text).Where(code => !Languages.IsValid(code)).ToList();
            if (invalid.Count > 0)
            {
                other.Text = SavedExtras();
                Warn(string.Format(Texts.NotACode, string.Join(", ", invalid)));
                return;
            }
            SaveLanguages();
        }

        void SaveLanguages()
        {
            var known = Languages.Known.Select(language => language.Key).Where(ticked.Contains);
            var codes = known.Concat(ValidExtras()).Distinct().ToList();
            intro.Text = codes.Count == 0 ? Texts.NoneTicked : Texts.Intro;
            Settings.WriteLanguages(codes);
            ExplorerMenu.Register(Application.ExecutablePath);
        }

        List<string> ValidExtras()
        {
            return Languages.Split(other.Text).Where(Languages.IsValid).ToList();
        }

        static string SavedExtras()
        {
            return string.Join(", ", Settings.ReadLanguages().Where(code => !Languages.IsKnown(code)));
        }

        void SaveAccount()
        {
            var name = userName.Text.Trim();
            if (name == "" || password.Text == "")
            {
                Warn(Texts.EnterAccount);
                return;
            }

            Cursor = Cursors.WaitCursor;
            var problem = OpenSubtitles.CheckAccount(name, password.Text);
            Cursor = Cursors.Default;
            if (problem != null)
            {
                Warn(problem);
                return;
            }
            Account.Save(name, password.Text);
            OpenSubtitles.RememberPass();
            ShowAccount();
        }

        void ShowSaveButton()
        {
            var name = userName.Text.Trim();
            var isFilled = name != "" && password.Text != "";
            var isSaved = name == Account.UserName && password.Text == Account.Password;
            saveAccount.Visible = isFilled && !isSaved;
        }

        void LookForUpdate()
        {
            var window = TaskScheduler.FromCurrentSynchronizationContext();
            if (!Installer.IsInstalledCopy()) return;
            string problem = null;
            Task.Run(() => Updater.CheckNow(out problem)).ContinueWith(check => ShowQuietly(check, problem), window);
        }

        void ShowQuietly(Task<Release> check, string problem)
        {
            if (IsDisposed || check.IsFaulted || problem != null) return;
            if (check.Result == null) ShowChecked(Texts.UpToDate);
            else ShowChecked(string.Format(Texts.UpdateAvailable, check.Result.Version));
            ShowOffer(check.Result, false);
        }

        void CheckUpdates()
        {
            string problem;
            ageTimer.Stop();
            updateState.Text = Texts.Checking;
            updateState.Visible = true;
            checkUpdates.Enabled = false;
            Cursor = Cursors.WaitCursor;
            Refresh();
            var found = Updater.CheckNow(out problem);
            Cursor = Cursors.Default;
            checkUpdates.Enabled = true;
            checkUpdates.Focus();

            if (problem != null) updateState.Text = string.Format(Texts.CheckFailed, problem);
            else if (found == null) ShowChecked(Texts.UpToDate);
            else ShowChecked(string.Format(Texts.UpdateAvailable, found.Version));
            if (found == null) return;
            if (Installer.IsInstalledCopy()) ShowOffer(found, true);
            else ShowChecked(checkResult + " " + Texts.NotInstalledCopy);
        }

        void ShowChecked(string result)
        {
            checkResult = result;
            checkedAt = DateTime.Now;
            updateState.Visible = true;
            ShowAge();
            ageTimer.Start();
        }

        void ShowAge()
        {
            var text = checkResult + " " + Age((int)(DateTime.Now - checkedAt).TotalMinutes);
            if (updateState.Text != text) updateState.Text = text;
        }

        static string Age(int minutes)
        {
            if (minutes < 1) return Texts.CheckedNow;
            if (minutes < 60) return Count(minutes, Texts.CheckedMinute, Texts.CheckedMinutes);
            if (minutes < 60 * 24) return Count(minutes / 60, Texts.CheckedHour, Texts.CheckedHours);
            return Count(minutes / (60 * 24), Texts.CheckedDay, Texts.CheckedDays);
        }

        static string Count(int number, string one, string many)
        {
            return number == 1 ? one : string.Format(many, number);
        }

        void ShowOffer(Release release, bool evenIfSkipped)
        {
            var note = UpdateDialog.Offer(this, release, evenIfSkipped);
            if (note == null) return;
            checkResult = note;
            ShowAge();
        }

        void ChangeProgramLanguage()
        {
            AppLanguage.Save(programLanguage.Code);
            SaveOther();
            Process.Start(Application.ExecutablePath, "register").WaitForExit();
            Process.Start(Application.ExecutablePath, "languages");
            Close();
        }

        void Forget()
        {
            Account.Delete();
            ShowAccount();
        }

        void ShowAccount()
        {
            userName.Text = Account.UserName;
            password.Text = Account.Password;
            forget.Visible = Account.Exists;
            ShowSaveButton();
            accountState.Text = Account.Exists ? string.Format(Texts.AccountSaved, Account.UserName) : Texts.NoAccount;
        }

        void Warn(string message)
        {
            Box.Show(message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
