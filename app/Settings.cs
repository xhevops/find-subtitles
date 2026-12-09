using System;
using System.Collections.Generic;
using System.IO;

namespace FindSubtitles
{
    static class Settings
    {
        static readonly string AppData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        static readonly string Folder = Path.Combine(AppData, "FindSubtitles");
        static readonly string LanguagesFile = Path.Combine(Folder, "languages.txt");

        public static List<string> ReadLanguages()
        {
            if (!File.Exists(LanguagesFile)) return new List<string> { "en" };
            return Languages.Split(File.ReadAllText(LanguagesFile));
        }

        public static void WriteLanguages(IEnumerable<string> codes)
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(LanguagesFile, string.Join(",", codes));
        }
    }
}
