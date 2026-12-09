using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace FindSubtitles
{
    static class Languages
    {
        static readonly Regex CodePattern = new Regex("^[A-Za-z]{2,3}(-[A-Za-z]{2,4})?$");

        public static readonly KeyValuePair<string, string>[] Known =
        {
            Pair("en", "English"), Pair("sq", "Albanian"), Pair("it", "Italian"), Pair("de", "German"),
            Pair("fr", "French"), Pair("es", "Spanish"), Pair("pt", "Portuguese"), Pair("nl", "Dutch"),
            Pair("el", "Greek"), Pair("tr", "Turkish"), Pair("sr", "Serbian"), Pair("hr", "Croatian"),
            Pair("mk", "Macedonian"), Pair("bg", "Bulgarian"), Pair("ro", "Romanian"), Pair("pl", "Polish"),
            Pair("ru", "Russian"), Pair("uk", "Ukrainian"), Pair("cs", "Czech"), Pair("hu", "Hungarian"),
            Pair("sv", "Swedish"), Pair("no", "Norwegian"), Pair("da", "Danish"), Pair("fi", "Finnish"),
            Pair("ar", "Arabic"), Pair("zh", "Chinese"), Pair("ja", "Japanese"), Pair("ko", "Korean"),
        };

        public static string NameOf(string code)
        {
            string translated;
            if (Texts.LanguageNames.TryGetValue(code, out translated)) return translated;
            var known = Known.FirstOrDefault(pair => pair.Key == code);
            return known.Value ?? code;
        }

        public static bool IsKnown(string code)
        {
            return Known.Any(pair => pair.Key == code);
        }

        public static bool IsValid(string code)
        {
            return CodePattern.IsMatch(code);
        }

        public static List<string> Split(string text)
        {
            var separators = new[] { ',', ' ', ';' };
            var codes = (text ?? "").Split(separators, System.StringSplitOptions.RemoveEmptyEntries);
            return codes.Select(code => code.Trim()).Distinct().ToList();
        }

        static KeyValuePair<string, string> Pair(string code, string name)
        {
            return new KeyValuePair<string, string>(code, name);
        }
    }
}
