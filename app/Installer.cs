using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace FindSubtitles
{
    static class Installer
    {
        const string Title = "Find Subtitles";
        const string Publisher = "xhevops";
        const string Home = "https://github.com/xhevops/find-subtitles";
        const string UninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\FindSubtitles";

        static readonly string LocalAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        static readonly string Folder = Path.Combine(LocalAppData, "Programs", "FindSubtitles");
        static readonly string InstalledExe = Path.Combine(Folder, "FindSubtitles.exe");
        static readonly string AppData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        static readonly string SettingsFolder = Path.Combine(AppData, "FindSubtitles");

        public static bool IsInstalledCopy()
        {
            return string.Equals(Application.ExecutablePath, InstalledExe, StringComparison.OrdinalIgnoreCase);
        }

        public static int Offer()
        {
            var shown = AppLanguage.Current();
            using (var dialog = new LanguageDialog())
            {
                if (dialog.ShowDialog() != DialogResult.OK) return 0;
                AppLanguage.Save(dialog.Code);
            }
            if (AppLanguage.Current() == shown) return Ask();
            Process.Start(Application.ExecutablePath, "ask");
            return 0;
        }

        public static int Ask()
        {
            return Confirms(Texts.InstallQuestion) ? Install(false) : 0;
        }

        public static int Install(bool quiet)
        {
            try
            {
                Directory.CreateDirectory(Folder);
                if (!IsInstalledCopy()) File.Copy(Application.ExecutablePath, InstalledExe, true);
                File.WriteAllText(Path.Combine(Folder, "LICENSE.txt"), LicenceText());
            }
            catch (IOException)
            {
                return Fail(Texts.CloseWindows, quiet);
            }
            ExplorerMenu.Register(InstalledExe);
            WriteUninstallEntry();
            StartMenu.Add(InstalledExe);

            var done = Texts.Installed;
            if (!quiet) Box.Show(done, Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return 0;
        }

        public static int Uninstall(bool quiet)
        {
            var keepData = true;
            if (!quiet)
            {
                if (!Confirms(Texts.RemoveQuestion)) return 0;
                keepData = Confirms(Texts.KeepDataQuestion);
            }

            ExplorerMenu.Unregister();
            StartMenu.Remove();
            Registry.CurrentUser.DeleteSubKeyTree(UninstallKey, false);
            if (!keepData) DeleteData();

            var remove = new ProcessStartInfo("cmd.exe");
            remove.Arguments = "/c ping -n 3 127.0.0.1 >nul & rmdir /s /q \"" + Folder + "\"";
            remove.UseShellExecute = false;
            remove.CreateNoWindow = true;
            Process.Start(remove);
            return 0;
        }

        static bool Confirms(string question)
        {
            var answer = Box.Show(question, Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            return answer == DialogResult.Yes;
        }

        static void DeleteData()
        {
            if (Directory.Exists(SettingsFolder)) Directory.Delete(SettingsFolder, true);
            Account.Delete();
        }

        static void WriteUninstallEntry()
        {
            using (var key = Registry.CurrentUser.CreateSubKey(UninstallKey))
            {
                var kilobytes = (int)(new FileInfo(InstalledExe).Length / 1024) + 1;
                key.SetValue("DisplayName", Title);
                key.SetValue("DisplayVersion", Application.ProductVersion);
                key.SetValue("Publisher", Publisher);
                key.SetValue("URLInfoAbout", Home);
                key.SetValue("DisplayIcon", InstalledExe);
                key.SetValue("InstallLocation", Folder);
                key.SetValue("UninstallString", "\"" + InstalledExe + "\" uninstall");
                key.SetValue("QuietUninstallString", "\"" + InstalledExe + "\" uninstall --quiet");
                key.SetValue("NoModify", 1, RegistryValueKind.DWord);
                key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                key.SetValue("EstimatedSize", kilobytes, RegistryValueKind.DWord);
            }
        }

        static string LicenceText()
        {
            var assembly = typeof(Installer).Assembly;
            using (var reader = new StreamReader(assembly.GetManifestResourceStream("FindSubtitles.LICENSE")))
            {
                return reader.ReadToEnd();
            }
        }

        static int Fail(string message, bool quiet)
        {
            if (!quiet) Box.Show(message, Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
}
