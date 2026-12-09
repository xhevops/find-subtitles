using System.Collections.Generic;

namespace FindSubtitles
{
    static class Texts
    {
        public const string Credit = "Subtitles provided by OpenSubtitles.com";

        public static string MenuTitle = "Subtitles";
        public static string MenuAll = "All";
        public static string MenuSettings = "Settings";
        public static string MenuUpdate = "Update Find Subtitles";

        public static string FindTitle = "Find subtitles";
        public static string Close = "Close";
        public static string Done = "Done.";
        public static string Searching = "Searching, this can take a minute...";
        public static string RowWaiting = "waiting";
        public static string RowSearching = "searching...";
        public static string RowAlreadyHere = "already here";
        public static string RowNotACode = "not a language code";
        public static string RowFailed = "failed";
        public static string RowDownloaded = "downloaded";
        public static string RowNotFound = "not found";
        public static string RowNoKey = "this build has no OpenSubtitles key";
        public static string RowNoConnection = "no connection to OpenSubtitles.com";
        public static string RowAnswered = "OpenSubtitles.com answered {0}";
        public static string RowLimit = "OpenSubtitles.com daily limit reached";

        public static string AccountRefused = "OpenSubtitles.com did not accept your account."
            + " You can check it in Settings.";
        public static string NewOnesAt = " New ones at {0}.";
        public static string AccountUsedUp = "Your OpenSubtitles.com account has no downloads left today.";
        public static string AccountLeftOne = "OpenSubtitles.com allows 1 more download today on your account.";
        public static string AccountLeftMany = "OpenSubtitles.com allows {0} more downloads today on your account.";
        public static string AddressLeftOne = "OpenSubtitles.com allows 1 more download today without an account.";
        public static string AddressLeftMany = "OpenSubtitles.com allows {0} more downloads today without an account.";
        public static string AddressUsedUp = "Without an account, OpenSubtitles.com allows 5 downloads a day"
            + " per internet address.";
        public static string AddAccount = "For 20 a day, add your free OpenSubtitles.com account in Settings.";

        public static string UpdateAvailable = "Version {0} of Find Subtitles is available.";
        public static string Updated = "Find Subtitles is updated to version {0}.";
        public static string UpdateButton = "Update";
        public static string NotNow = "Not now";
        public static string SkipVersion = "Skip this version";
        public static string UpdateHint = "The update installs when you close this window.";
        public static string UpdateOnClose = "Version {0} will be installed when you close this window.";
        public static string UpdateFailed = "The update did not work: {0}";
        public static string UpdateDamaged = "the downloaded file is not the released one";

        public static string CheckUpdates = "Check for updates";
        public static string VersionNow = "Find Subtitles {0}";
        public static string Checking = "Checking...";
        public static string UpToDate = "You have the latest version.";
        public static string CheckedNow = "Checked just now.";
        public static string CheckedMinute = "Checked 1 minute ago.";
        public static string CheckedMinutes = "Checked {0} minutes ago.";
        public static string CheckedHour = "Checked about 1 hour ago.";
        public static string CheckedHours = "Checked about {0} hours ago.";
        public static string CheckedDay = "Checked about 1 day ago.";
        public static string CheckedDays = "Checked about {0} days ago.";
        public static string CheckFailed = "The check did not work: {0}";
        public static string NotInstalledCopy = "This copy is not installed, so it cannot update itself.";

        public static string SettingsTitle = "Subtitle settings";
        public static string Intro = "The Subtitles menu offers every ticked language.";
        public static string NoneTicked = "No language ticked. The Subtitles menu offers only Settings.";
        public static string FindLanguage = "Find a language:";
        public static string OtherCodes = "Other language codes, separated by commas:";
        public static string SavedAtOnce = "Language changes are saved automatically.";
        public static string NotACode = "Not a language code: {0}";

        public static string SectionLanguages = "Subtitle languages";
        public static string SectionAbout = "About this app";
        public static string ProgramLanguage = "Program language:";
        public static string FollowWindows = "Same as Windows";
        public static Dictionary<string, string> LanguageNames = new Dictionary<string, string>();


        public static string Limits = "Without an account OpenSubtitles.com allows 5 downloads a day"
            + " per internet address. With a free account 20, with a VIP account 1000.";
        public static string AccountHeading = "OpenSubtitles.com account (optional)";
        public static string UserName = "User name, not the email:";
        public static string Password = "Password:";
        public static string SaveAccount = "Save account";
        public static string ForgetAccount = "Forget account";
        public static string AccountSaved = "Account {0} is saved.";
        public static string NoAccount = "No account saved.";
        public static string EnterAccount = "Enter your OpenSubtitles.com user name and password.";
        public static string PairRefused = "OpenSubtitles.com refused this user name and password.";
        public static string EmailGiven = "OpenSubtitles.com wants your user name here, not your email address.";
        public static string NotReached = "OpenSubtitles.com could not be reached: {0}";
        public static string NoKey = "This build has no OpenSubtitles key.";

        public static string NotePassword = "Windows keeps the password in its Credential Manager.";
        public static string NoteSent = "A search sends the file name and a short file hash.";
        public static string NoteVideo = "The video itself is never sent.";
        public static string ReportLink = "Report a problem or a missing language";

        public static string InstallQuestion = "Install Find Subtitles for this user?\n\n"
            + "It adds a Subtitles menu to video files.\n\n"
            + Credit + ".\nThe MIT licence is saved beside the program.";
        public static string Installed = "Installed.\n\nRight-click a video file, Show more options, Subtitles.";
        public static string CloseWindows = "Close every Find Subtitles window and try again.";
        public static string RemoveQuestion = "Remove Find Subtitles from this user?";
        public static string KeepDataQuestion = "Keep your subtitle languages and your saved account"
            + " for a later install?\n\nYes keeps them.\nNo deletes them.";
    }
}
