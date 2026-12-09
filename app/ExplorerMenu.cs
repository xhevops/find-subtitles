using Microsoft.Win32;

namespace FindSubtitles
{
    static class ExplorerMenu
    {
        const string Classes = @"Software\Classes";
        const string MenuName = "FindSubtitles.Menu";
        const int SeparatorBefore = 0x20;

        static readonly string[] Extensions =
        {
            "mp4", "mkv", "avi", "mov", "wmv", "m4v", "webm", "mpg", "mpeg", "ts", "m2ts", "flv", "3gp", "ogv",
        };

        public static int Register(string exePath)
        {
            Unregister();
            var find = "\"" + exePath + "\" find \"%1\"";
            var codes = Settings.ReadLanguages();
            if (codes.Count > 0) AddItem("00-all", Texts.MenuAll, find, "Document", 0);

            var position = 10;
            foreach (var code in codes)
            {
                AddItem(position + "-" + code, Languages.NameOf(code), find + " --languages " + code, "Document", 0);
                position++;
            }
            var settings = "\"" + exePath + "\" languages";
            AddItem("99-configure", Texts.MenuSettings, settings, "Single", codes.Count > 0 ? SeparatorBefore : 0);
            var update = "\"" + exePath + "\" update";
            if (Updater.HasSkipped()) AddItem("995-update", Texts.MenuUpdate, update, "Single", 0);

            foreach (var extension in Extensions)
            {
                using (var key = Registry.CurrentUser.CreateSubKey(ShellKey(extension) + @"\Subtitles"))
                {
                    key.SetValue("MUIVerb", Texts.MenuTitle);
                    key.SetValue("ExtendedSubCommandsKey", MenuName);
                }
            }
            return 0;
        }

        public static void Unregister()
        {
            Registry.CurrentUser.DeleteSubKeyTree(Classes + @"\" + MenuName, false);
            foreach (var extension in Extensions)
            {
                foreach (var verb in new[] { "Subtitles", "FindSubtitles", "SubtitleLanguages" })
                {
                    Registry.CurrentUser.DeleteSubKeyTree(ShellKey(extension) + @"\" + verb, false);
                }
            }
        }

        static void AddItem(string name, string text, string command, string selection, int flags)
        {
            var path = Classes + @"\" + MenuName + @"\shell\" + name;
            using (var key = Registry.CurrentUser.CreateSubKey(path))
            {
                key.SetValue("MUIVerb", text);
                key.SetValue("MultiSelectModel", selection);
                if (flags != 0) key.SetValue("CommandFlags", flags, RegistryValueKind.DWord);
            }
            using (var key = Registry.CurrentUser.CreateSubKey(path + @"\command"))
            {
                key.SetValue("", command);
            }
        }

        static string ShellKey(string extension)
        {
            return Classes + @"\SystemFileAssociations\." + extension + @"\shell";
        }
    }
}
