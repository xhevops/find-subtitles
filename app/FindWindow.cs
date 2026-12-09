using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FindSubtitles
{
    class LanguageRow
    {
        public string Movie;
        public string Code;
        public string State;
        public Label Label;
        public Task<Outcome> Task;
    }

    class FindWindow : Form
    {
        const int MaxSearchesAtOnce = 3;
        const int Edge = 12;
        const int Wide = 496;
        const string Waiting = "waiting";
        const string Searching = "searching";
        const string Finished = "finished";

        static readonly Color Green = Color.FromArgb(0, 128, 0);
        static readonly Color Red = Color.FromArgb(192, 0, 0);

        readonly List<LanguageRow> rows = new List<LanguageRow>();
        readonly FlowLayoutPanel sections = new FlowLayoutPanel();
        readonly Label status = new Label();
        readonly ProgressBar progress = new ProgressBar();
        readonly Timer timer = new Timer();
        readonly Label updateText = new Label();

        Task<Release> updateCheck;
        bool isUpdateHandled;
        string quota = "";
        int left = int.MaxValue;

        public FindWindow()
        {
            Text = Texts.FindTitle;
            Font = new Font("Segoe UI", 9);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(Edge);

            sections.FlowDirection = FlowDirection.TopDown;
            sections.WrapContents = false;
            sections.AutoScroll = true;
            sections.BackColor = Color.White;
            sections.BorderStyle = BorderStyle.FixedSingle;
            sections.Size = new Size(Wide, 300);
            sections.Margin = new Padding(0, 0, 0, 8);

            status.AutoSize = true;
            status.MaximumSize = new Size(Wide, 0);
            status.Margin = new Padding(0, 0, 0, 8);

            progress.Size = new Size(Wide, 12);
            progress.Margin = new Padding(0, 0, 0, 8);
            progress.MarqueeAnimationSpeed = 30;

            var credit = new LinkLabel { Text = Texts.Credit, AutoSize = true, Location = new Point(0, 6) };
            credit.LinkClicked += (sender, e) => Process.Start(OpenSubtitles.Site);
            var close = new Button { Text = Texts.Close, Size = new Size(80, 28), Location = new Point(Wide - 80, 0) };
            close.Click += (sender, e) => Close();
            AcceptButton = close;
            CancelButton = close;
            var footer = new Panel { Size = new Size(Wide, 28), Margin = new Padding(0) };
            footer.Controls.AddRange(new Control[] { credit, close });

            updateText.AutoSize = true;
            updateText.MaximumSize = new Size(Wide, 0);
            updateText.Margin = new Padding(0, 0, 0, 8);
            updateText.Visible = false;

            var stack = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false };
            stack.AutoSize = true;
            stack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            stack.Location = new Point(Edge, Edge);
            stack.Controls.AddRange(new Control[] { sections, status, progress, updateText, footer });
            Controls.Add(stack);

            Account.Load();
            timer.Interval = 500;
            timer.Tick += (sender, e) => Advance();
            updateCheck = Task.Run(() => Updater.Find());
            Shown += (sender, e) => { Advance(); timer.Start(); };
            FormClosing += (sender, e) => timer.Stop();
            Mirror.Apply(this);
        }

        void Advance()
        {
            foreach (var request in RequestQueue.Take()) AddRequest(request);
            foreach (var row in rows.Where(row => row.State == Searching).ToList()) FinishIfDone(row);

            var searching = rows.Count(row => row.State == Searching);
            var free = MaxSearchesAtOnce - searching;
            foreach (var row in rows.Where(row => row.State == Waiting).Take(free).ToList()) StartSearch(row);

            OfferUpdate();
            var open = rows.Count(row => row.State == Waiting || row.State == Searching);
            var lines = new List<string> { open == 0 ? Texts.Done : Texts.Searching };
            if (OpenSubtitles.SignInRefused) lines.Add(Texts.AccountRefused);
            if (quota != "") lines.Add(quota);
            var text = string.Join("\n", lines);
            if (status.Text != text) status.Text = text;
            progress.Style = open == 0 ? ProgressBarStyle.Blocks : ProgressBarStyle.Marquee;
            progress.Value = open == 0 ? 100 : 0;
        }

        void OfferUpdate()
        {
            if (isUpdateHandled || !updateCheck.IsCompleted) return;
            isUpdateHandled = true;
            if (updateCheck.IsFaulted) return;

            var note = UpdateDialog.Offer(this, updateCheck.Result, false);
            if (note == null) return;
            updateText.Text = note;
            updateText.Visible = true;
        }

        void AddRequest(SearchRequest request)
        {
            var codes = Languages.Split(request.Languages);
            if (codes.Count == 0) codes = Settings.ReadLanguages();

            var isNewMovie = !rows.Any(row => SameMovie(row.Movie, request.Movie));
            if (isNewMovie) AddMovieTitle(request.Movie);

            foreach (var code in codes)
            {
                var row = rows.FirstOrDefault(other => SameMovie(other.Movie, request.Movie) && other.Code == code);
                if (row == null) AddRow(request.Movie, code);
                else if (CanRetry(row)) SetState(row, Waiting, Texts.RowWaiting, Color.Gray);
            }
        }

        static bool CanRetry(LanguageRow row)
        {
            return row.State == Finished && Languages.IsValid(row.Code) && !File.Exists(SubtitlePath(row));
        }

        void AddMovieTitle(string movie)
        {
            var title = new Label { Text = Path.GetFileName(movie), AutoSize = true };
            title.Font = new Font(Font, FontStyle.Bold);
            title.MaximumSize = new Size(460, 0);
            title.Margin = new Padding(6, 8, 6, 2);
            sections.Controls.Add(title);
            sections.ScrollControlIntoView(title);
        }

        void AddRow(string movie, string code)
        {
            var label = new Label { AutoSize = true, Margin = new Padding(6, 1, 6, 1) };
            var row = new LanguageRow { Movie = movie, Code = code, Label = label };
            var last = rows.FindLastIndex(other => SameMovie(other.Movie, movie));
            sections.Controls.Add(label);
            var after = last >= 0 ? sections.Controls.GetChildIndex(rows[last].Label) + 1 : -1;
            if (last >= 0) sections.Controls.SetChildIndex(label, after);
            rows.Add(row);

            if (File.Exists(SubtitlePath(row))) SetState(row, Finished, Texts.RowAlreadyHere, Green);
            else if (!Languages.IsValid(code)) SetState(row, Finished, Texts.RowNotACode, Red);
            else SetState(row, Waiting, Texts.RowWaiting, Color.Gray);
        }

        void StartSearch(LanguageRow row)
        {
            var target = SubtitlePath(row);
            row.Task = Task.Run(() => OpenSubtitles.Fetch(row.Movie, row.Code, target));
            SetState(row, Searching, Texts.RowSearching, Color.Black);
        }

        void FinishIfDone(LanguageRow row)
        {
            if (!row.Task.IsCompleted) return;
            if (row.Task.IsFaulted)
            {
                SetState(row, Finished, Texts.RowFailed, Red);
                return;
            }
            var outcome = row.Task.Result;
            var color = outcome.Succeeded ? Green : outcome.NotFound ? Color.Gray : Red;
            SetState(row, Finished, outcome.State, color);
            var isLower = outcome.Remaining >= 0 && outcome.Remaining < left;
            if (!outcome.LimitReached && !isLower) return;
            left = outcome.LimitReached ? 0 : outcome.Remaining;
            quota = QuotaText(outcome);
        }

        static string QuotaText(Outcome outcome)
        {
            DateTime reset;
            var hasReset = DateTime.TryParse(outcome.ResetsAt, out reset);
            var again = hasReset ? string.Format(Texts.NewOnesAt, reset.ToLocalTime().ToString("HH:mm")) : "";
            var isUsedUp = outcome.LimitReached || outcome.Remaining == 0;
            var isOne = outcome.Remaining == 1;

            if (outcome.SignedIn && isUsedUp) return Texts.AccountUsedUp + again;
            if (outcome.SignedIn && isOne) return Texts.AccountLeftOne + again;
            if (outcome.SignedIn) return string.Format(Texts.AccountLeftMany, outcome.Remaining) + again;
            if (isOne) return Texts.AddressLeftOne + again;
            if (!isUsedUp) return string.Format(Texts.AddressLeftMany, outcome.Remaining) + again;
            if (OpenSubtitles.SignInRefused) return Texts.AddressUsedUp + again;
            return Texts.AddressUsedUp + again + "\n" + Texts.AddAccount;
        }

        static void SetState(LanguageRow row, string state, string text, Color color)
        {
            row.State = state;
            row.Label.Text = "      " + Languages.NameOf(row.Code) + ":  " + text;
            row.Label.ForeColor = color;
        }

        static string SubtitlePath(LanguageRow row)
        {
            return Path.ChangeExtension(row.Movie, null) + "." + row.Code + ".srt";
        }

        static bool SameMovie(string first, string second)
        {
            return string.Equals(first, second, StringComparison.OrdinalIgnoreCase);
        }
    }
}
