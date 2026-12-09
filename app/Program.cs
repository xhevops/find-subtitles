using System;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("Find Subtitles")]
[assembly: AssemblyProduct("Find Subtitles")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace FindSubtitles
{
    static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            var result = Run(args);
            Updater.InstallPending();
            return result;
        }

        static int Run(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            AppLanguage.Apply();
            Updater.CleanUp();
            var command = args.Length > 0 ? args[0] : "";
            var quiet = args.Contains("--quiet");

            if (command == "find") return FindCommand.Run(args);
            if (command == "ask") return Installer.Ask();
            if (command == "install") return Installer.Install(quiet);
            if (command == "uninstall") return Installer.Uninstall(quiet);
            if (command == "update") return Updater.UpdateFromMenu();
            if (command == "register") return ExplorerMenu.Register(Application.ExecutablePath);
            if (command == "unregister")
            {
                ExplorerMenu.Unregister();
                return 0;
            }
            if (command == "languages" || Installer.IsInstalledCopy())
            {
                Application.Run(new LanguagesWindow());
                return 0;
            }
            return Installer.Offer();
        }
    }
}
