using System.Collections.Generic;

namespace FindSubtitles
{
    static class Czech
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Titulky";
            Texts.MenuAll = "Všechny";
            Texts.MenuSettings = "Nastavení";
            Texts.MenuUpdate = "Aktualizovat Find Subtitles";

            Texts.FindTitle = "Hledat titulky";
            Texts.Close = "Zavřít";
            Texts.Done = "Hotovo.";
            Texts.Searching = "Hledání, může to trvat minutu...";
            Texts.RowWaiting = "čeká";
            Texts.RowSearching = "hledá se...";
            Texts.RowAlreadyHere = "už existuje";
            Texts.RowNotACode = "není kód jazyka";
            Texts.RowFailed = "selhalo";
            Texts.RowDownloaded = "staženo";
            Texts.RowNotFound = "nenalezeno";
            Texts.RowNoKey = "tato verze nemá klíč OpenSubtitles";
            Texts.RowNoConnection = "žádné spojení s OpenSubtitles.com";
            Texts.RowAnswered = "OpenSubtitles.com odpověděl {0}";
            Texts.RowLimit = "denní limit OpenSubtitles.com byl dosažen";

            Texts.AccountRefused = "OpenSubtitles.com váš účet nepřijal. Můžete ho zkontrolovat v Nastavení.";
            Texts.NewOnesAt = " Nové od {0}.";
            Texts.AccountUsedUp = "Váš účet OpenSubtitles.com už dnes nemá žádná stažení.";
            Texts.AccountLeftOne = "Zbývající dnešní stažení s vaším účtem OpenSubtitles.com: 1.";
            Texts.AccountLeftMany = "Zbývající dnešní stažení s vaším účtem OpenSubtitles.com: {0}.";
            Texts.AddressLeftOne = "Zbývající dnešní stažení bez účtu OpenSubtitles.com: 1.";
            Texts.AddressLeftMany = "Zbývající dnešní stažení bez účtu OpenSubtitles.com: {0}.";
            Texts.AddressUsedUp = "Bez účtu povoluje OpenSubtitles.com 5 stažení denně na jednu internetovou adresu.";
            Texts.AddAccount = "Pro 20 denně přidejte v Nastavení svůj bezplatný účet OpenSubtitles.com.";

            Texts.UpdateAvailable = "Je k dispozici verze {0} programu Find Subtitles.";
            Texts.Updated = "Find Subtitles byl aktualizován na verzi {0}.";
            Texts.UpdateButton = "Aktualizovat";
            Texts.NotNow = "Teď ne";
            Texts.SkipVersion = "Přeskočit tuto verzi";
            Texts.UpdateHint = "Aktualizace se nainstaluje, když toto okno zavřete.";
            Texts.UpdateOnClose = "Verze {0} se nainstaluje, když toto okno zavřete.";
            Texts.UpdateFailed = "Aktualizace se nezdařila: {0}";
            Texts.UpdateDamaged = "stažený soubor není ten zveřejněný";

            Texts.CheckUpdates = "Vyhledat aktualizace";
            Texts.Checking = "Kontrola...";
            Texts.UpToDate = "Máte nejnovější verzi.";
            Texts.CheckedNow = "Zkontrolováno právě teď.";
            Texts.CheckedMinute = "Zkontrolováno před 1 min.";
            Texts.CheckedMinutes = "Zkontrolováno před {0} min.";
            Texts.CheckedHour = "Zkontrolováno asi před 1 h.";
            Texts.CheckedHours = "Zkontrolováno asi před {0} h.";
            Texts.CheckedDay = "Zkontrolováno asi před 1 dnem.";
            Texts.CheckedDays = "Zkontrolováno asi před {0} dny.";
            Texts.CheckFailed = "Kontrola se nezdařila: {0}";
            Texts.NotInstalledCopy = "Tato kopie není nainstalovaná, takže se nemůže sama aktualizovat.";

            Texts.SettingsTitle = "Nastavení titulků";
            Texts.Intro = "Nabídka Titulky nabízí každý zaškrtnutý jazyk.";
            Texts.NoneTicked = "Není zaškrtnutý žádný jazyk. Nabídka Titulky nabízí jen Nastavení.";
            Texts.FindLanguage = "Najít jazyk:";
            Texts.OtherCodes = "Další kódy jazyků oddělené čárkami:";
            Texts.SavedAtOnce = "Změny jazyků se ukládají automaticky.";
            Texts.NotACode = "Není kód jazyka: {0}";
            Texts.SectionLanguages = "Jazyky titulků";
            Texts.SectionAbout = "O této aplikaci";
            Texts.ProgramLanguage = "Jazyk programu:";
            Texts.FollowWindows = "Stejný jako Windows";

            Texts.Limits = "Bez účtu povoluje OpenSubtitles.com 5 stažení denně na jednu internetovou adresu. S"
                + " bezplatným účtem 20, s účtem VIP 1000.";
            Texts.AccountHeading = "Účet OpenSubtitles.com (volitelný)";
            Texts.UserName = "Uživatelské jméno, ne e-mail:";
            Texts.Password = "Heslo:";
            Texts.SaveAccount = "Uložit účet";
            Texts.ForgetAccount = "Zapomenout účet";
            Texts.AccountSaved = "Účet {0} je uložen.";
            Texts.NoAccount = "Není uložen žádný účet.";
            Texts.EnterAccount = "Zadejte své uživatelské jméno a heslo k OpenSubtitles.com.";
            Texts.PairRefused = "OpenSubtitles.com toto uživatelské jméno a heslo odmítl.";
            Texts.EmailGiven = "OpenSubtitles.com zde chce uživatelské jméno, ne e-mailovou adresu.";
            Texts.NotReached = "OpenSubtitles.com se nepodařilo kontaktovat: {0}";
            Texts.NoKey = "Tato verze nemá klíč OpenSubtitles.";

            Texts.NotePassword = "Windows uchovává heslo ve Správci pověření.";
            Texts.NoteSent = "Hledání odesílá název souboru a krátký hash souboru.";
            Texts.NoteVideo = "Samotné video se nikdy neodesílá.";
            Texts.ReportLink = "Nahlásit problém nebo chybějící jazyk";

            Texts.InstallQuestion = "Nainstalovat Find Subtitles pro tohoto uživatele?\n\nPřidá k video souborům"
                + " nabídku Titulky.\n\n" + Texts.Credit + ".\nLicence MIT se uloží vedle programu.";
            Texts.Installed = "Nainstalováno.\n\nKlikněte pravým tlačítkem na video soubor, Zobrazit další"
                + " možnosti, Titulky.";
            Texts.CloseWindows = "Zavřete všechna okna Find Subtitles a zkuste to znovu.";
            Texts.RemoveQuestion = "Odebrat Find Subtitles tomuto uživateli?";
            Texts.KeepDataQuestion = "Ponechat jazyky titulků a uložený účet pro pozdější instalaci?\n\nAno je"
                + " ponechá.\nNe je smaže.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Angličtina";
            names["sq"] = "Albánština";
            names["it"] = "Italština";
            names["de"] = "Němčina";
            names["fr"] = "Francouzština";
            names["es"] = "Španělština";
            names["pt"] = "Portugalština";
            names["nl"] = "Nizozemština";
            names["el"] = "Řečtina";
            names["tr"] = "Turečtina";
            names["sr"] = "Srbština";
            names["hr"] = "Chorvatština";
            names["mk"] = "Makedonština";
            names["bg"] = "Bulharština";
            names["ro"] = "Rumunština";
            names["pl"] = "Polština";
            names["ru"] = "Ruština";
            names["uk"] = "Ukrajinština";
            names["cs"] = "Čeština";
            names["hu"] = "Maďarština";
            names["sv"] = "Švédština";
            names["no"] = "Norština";
            names["da"] = "Dánština";
            names["fi"] = "Finština";
            names["ar"] = "Arabština";
            names["zh"] = "Čínština";
            names["ja"] = "Japonština";
            names["ko"] = "Korejština";
            return names;
        }
    }
}
