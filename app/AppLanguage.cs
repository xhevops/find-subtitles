using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace FindSubtitles
{
    static class AppLanguage
    {
        public const string FollowWindows = "";

        static readonly string[] RightToLeftCodes = { "ar", "fa", "ur" };

        static readonly KeyValuePair<string, string>[] Listed =
        {
            new KeyValuePair<string, string>("en", "English"),
            new KeyValuePair<string, string>("ar", "العربية"),
            new KeyValuePair<string, string>("fa", "فارسی"),
            new KeyValuePair<string, string>("ur", "اردو"),
            new KeyValuePair<string, string>("sq", "Shqip"),
            new KeyValuePair<string, string>("bn", "বাংলা"),
            new KeyValuePair<string, string>("bs", "Bosanski"),
            new KeyValuePair<string, string>("bg", "Български"),
            new KeyValuePair<string, string>("ca", "Català"),
            new KeyValuePair<string, string>("zh", "简体中文"),
            new KeyValuePair<string, string>("hr", "Hrvatski"),
            new KeyValuePair<string, string>("cs", "Čeština"),
            new KeyValuePair<string, string>("da", "Dansk"),
            new KeyValuePair<string, string>("nl", "Nederlands"),
            new KeyValuePair<string, string>("et", "Eesti"),
            new KeyValuePair<string, string>("fi", "Suomi"),
            new KeyValuePair<string, string>("fr", "Français"),
            new KeyValuePair<string, string>("de", "Deutsch"),
            new KeyValuePair<string, string>("el", "Ελληνικά"),
            new KeyValuePair<string, string>("hi", "हिन्दी"),
            new KeyValuePair<string, string>("hu", "Magyar"),
            new KeyValuePair<string, string>("is", "Íslenska"),
            new KeyValuePair<string, string>("id", "Bahasa Indonesia"),
            new KeyValuePair<string, string>("it", "Italiano"),
            new KeyValuePair<string, string>("ja", "日本語"),
            new KeyValuePair<string, string>("lv", "Latviešu"),
            new KeyValuePair<string, string>("lt", "Lietuvių"),
            new KeyValuePair<string, string>("mk", "Македонски"),
            new KeyValuePair<string, string>("no", "Norsk"),
            new KeyValuePair<string, string>("pl", "Polski"),
            new KeyValuePair<string, string>("pt", "Português"),
            new KeyValuePair<string, string>("ro", "Română"),
            new KeyValuePair<string, string>("ru", "Русский"),
            new KeyValuePair<string, string>("sr", "Srpski"),
            new KeyValuePair<string, string>("sk", "Slovenčina"),
            new KeyValuePair<string, string>("sl", "Slovenščina"),
            new KeyValuePair<string, string>("es", "Español"),
            new KeyValuePair<string, string>("sv", "Svenska"),
            new KeyValuePair<string, string>("tr", "Türkçe"),
            new KeyValuePair<string, string>("uk", "Українська"),
        };

        public static readonly KeyValuePair<string, string>[] Choices = Sorted();

        static readonly Dictionary<string, Action> Appliers = new Dictionary<string, Action>
        {
            { "sq", Albanian.Apply },
            { "ar", Arabic.Apply },
            { "fa", Persian.Apply },
            { "ur", Urdu.Apply },
            { "bn", Bengali.Apply },
            { "bs", Bosnian.Apply },
            { "bg", Bulgarian.Apply },
            { "ca", Catalan.Apply },
            { "zh", Chinese.Apply },
            { "hr", Croatian.Apply },
            { "cs", Czech.Apply },
            { "da", Danish.Apply },
            { "nl", Dutch.Apply },
            { "et", Estonian.Apply },
            { "fi", Finnish.Apply },
            { "fr", French.Apply },
            { "de", German.Apply },
            { "el", Greek.Apply },
            { "hi", Hindi.Apply },
            { "hu", Hungarian.Apply },
            { "is", Icelandic.Apply },
            { "id", Indonesian.Apply },
            { "it", Italian.Apply },
            { "ja", Japanese.Apply },
            { "lv", Latvian.Apply },
            { "lt", Lithuanian.Apply },
            { "mk", Macedonian.Apply },
            { "no", Norwegian.Apply },
            { "pl", Polish.Apply },
            { "pt", Portuguese.Apply },
            { "ro", Romanian.Apply },
            { "ru", Russian.Apply },
            { "sr", Serbian.Apply },
            { "sk", Slovak.Apply },
            { "sl", Slovenian.Apply },
            { "es", Spanish.Apply },
            { "sv", Swedish.Apply },
            { "tr", Turkish.Apply },
            { "uk", Ukrainian.Apply },
        };

        static readonly string AppData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        static readonly string Folder = Path.Combine(AppData, "FindSubtitles");
        static readonly string ChoiceFile = Path.Combine(Folder, "program-language.txt");

        public static string Saved()
        {
            return File.Exists(ChoiceFile) ? File.ReadAllText(ChoiceFile).Trim() : FollowWindows;
        }

        public static void Save(string code)
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(ChoiceFile, code);
        }

        public static void Apply()
        {
            Action apply;
            if (Appliers.TryGetValue(Current(), out apply)) apply();
        }

        public static string Current()
        {
            return Resolve(Saved());
        }

        public static string Resolve(string code)
        {
            if (code == FollowWindows) code = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            if (code == "nb" || code == "nn") code = "no";
            return Choices.Any(choice => choice.Key == code) ? code : "en";
        }

        public static bool IsRightToLeft()
        {
            return RightToLeftCodes.Contains(Current());
        }

        static KeyValuePair<string, string>[] Sorted()
        {
            return Listed.OrderBy(choice => choice.Value, StringComparer.InvariantCultureIgnoreCase).ToArray();
        }
    }
}
