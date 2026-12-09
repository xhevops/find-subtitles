using System.Collections.Generic;

namespace FindSubtitles
{
    static class Swedish
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Undertexter";
            Texts.MenuAll = "Alla";
            Texts.MenuSettings = "Inställningar";
            Texts.MenuUpdate = "Uppdatera Find Subtitles";

            Texts.FindTitle = "Sök undertexter";
            Texts.Close = "Stäng";
            Texts.Done = "Klart.";
            Texts.Searching = "Söker, det kan ta en minut...";
            Texts.RowWaiting = "väntar";
            Texts.RowSearching = "söker...";
            Texts.RowAlreadyHere = "finns redan";
            Texts.RowNotACode = "inte en språkkod";
            Texts.RowFailed = "misslyckades";
            Texts.RowDownloaded = "hämtad";
            Texts.RowNotFound = "hittades inte";
            Texts.RowNoKey = "den här versionen har ingen OpenSubtitles-nyckel";
            Texts.RowNoConnection = "ingen anslutning till OpenSubtitles.com";
            Texts.RowAnswered = "OpenSubtitles.com svarade {0}";
            Texts.RowLimit = "dagsgränsen hos OpenSubtitles.com är nådd";

            Texts.AccountRefused = "OpenSubtitles.com godkände inte ditt konto. Du kan kontrollera det i"
                + " Inställningar.";
            Texts.NewOnesAt = " Nya från {0}.";
            Texts.AccountUsedUp = "Ditt OpenSubtitles.com-konto har inga hämtningar kvar i dag.";
            Texts.AccountLeftOne = "OpenSubtitles.com tillåter 1 hämtning till i dag med ditt konto.";
            Texts.AccountLeftMany = "OpenSubtitles.com tillåter {0} hämtningar till i dag med ditt konto.";
            Texts.AddressLeftOne = "OpenSubtitles.com tillåter 1 hämtning till i dag utan konto.";
            Texts.AddressLeftMany = "OpenSubtitles.com tillåter {0} hämtningar till i dag utan konto.";
            Texts.AddressUsedUp = "Utan konto tillåter OpenSubtitles.com 5 hämtningar per dag och internetadress.";
            Texts.AddAccount = "För 20 per dag lägger du till ditt kostnadsfria OpenSubtitles.com-konto i"
                + " Inställningar.";

            Texts.UpdateAvailable = "Version {0} av Find Subtitles är tillgänglig.";
            Texts.Updated = "Find Subtitles har uppdaterats till version {0}.";
            Texts.UpdateButton = "Uppdatera";
            Texts.NotNow = "Inte nu";
            Texts.SkipVersion = "Hoppa över den här versionen";
            Texts.UpdateHint = "Uppdateringen installeras när du stänger det här fönstret.";
            Texts.UpdateOnClose = "Version {0} installeras när du stänger det här fönstret.";
            Texts.UpdateFailed = "Uppdateringen fungerade inte: {0}";
            Texts.UpdateDamaged = "den hämtade filen är inte den publicerade";

            Texts.CheckUpdates = "Sök efter uppdateringar";
            Texts.Checking = "Kontrollerar...";
            Texts.UpToDate = "Du har den senaste versionen.";
            Texts.CheckedNow = "Kontrollerad alldeles nyss.";
            Texts.CheckedMinute = "Kontrollerad för 1 minut sedan.";
            Texts.CheckedMinutes = "Kontrollerad för {0} minuter sedan.";
            Texts.CheckedHour = "Kontrollerad för ungefär 1 timme sedan.";
            Texts.CheckedHours = "Kontrollerad för ungefär {0} timmar sedan.";
            Texts.CheckedDay = "Kontrollerad för ungefär 1 dag sedan.";
            Texts.CheckedDays = "Kontrollerad för ungefär {0} dagar sedan.";
            Texts.CheckFailed = "Kontrollen fungerade inte: {0}";
            Texts.NotInstalledCopy = "Den här kopian är inte installerad och kan därför inte uppdatera sig själv.";

            Texts.SettingsTitle = "Undertextinställningar";
            Texts.Intro = "Menyn Undertexter erbjuder varje markerat språk.";
            Texts.NoneTicked = "Inget språk är markerat. Menyn Undertexter erbjuder bara Inställningar.";
            Texts.FindLanguage = "Sök ett språk:";
            Texts.OtherCodes = "Andra språkkoder, avgränsade med kommatecken:";
            Texts.SavedAtOnce = "Språkändringar sparas automatiskt.";
            Texts.NotACode = "Inte en språkkod: {0}";
            Texts.SectionLanguages = "Undertextspråk";
            Texts.SectionAbout = "Om den här appen";
            Texts.ProgramLanguage = "Programspråk:";
            Texts.FollowWindows = "Samma som Windows";

            Texts.Limits = "Utan konto tillåter OpenSubtitles.com 5 hämtningar per dag och internetadress. Med"
                + " ett kostnadsfritt konto 20, med ett VIP-konto 1000.";
            Texts.AccountHeading = "OpenSubtitles.com-konto (valfritt)";
            Texts.UserName = "Användarnamn, inte e-postadressen:";
            Texts.Password = "Lösenord:";
            Texts.SaveAccount = "Spara konto";
            Texts.ForgetAccount = "Glöm konto";
            Texts.AccountSaved = "Kontot {0} är sparat.";
            Texts.NoAccount = "Inget konto sparat.";
            Texts.EnterAccount = "Ange ditt användarnamn och lösenord för OpenSubtitles.com.";
            Texts.PairRefused = "OpenSubtitles.com avvisade användarnamnet och lösenordet.";
            Texts.EmailGiven = "OpenSubtitles.com vill ha ditt användarnamn här, inte din e-postadress.";
            Texts.NotReached = "Det gick inte att nå OpenSubtitles.com: {0}";
            Texts.NoKey = "Den här versionen har ingen OpenSubtitles-nyckel.";

            Texts.NotePassword = "Windows förvarar lösenordet i Autentiseringshanteraren.";
            Texts.NoteSent = "En sökning skickar filnamnet och en kort hash av filen.";
            Texts.NoteVideo = "Själva videon skickas aldrig.";
            Texts.ReportLink = "Rapportera ett problem eller ett språk som saknas";

            Texts.InstallQuestion = "Installera Find Subtitles för den här användaren?\n\nDet lägger till menyn"
                + " Undertexter för videofiler.\n\n" + Texts.Credit + ".\nMIT-licensen sparas bredvid programmet.";
            Texts.Installed = "Installerat.\n\nHögerklicka på en videofil, Visa fler alternativ, Undertexter.";
            Texts.CloseWindows = "Stäng alla fönster i Find Subtitles och försök igen.";
            Texts.RemoveQuestion = "Ta bort Find Subtitles för den här användaren?";
            Texts.KeepDataQuestion = "Behålla dina undertextspråk och ditt sparade konto för en senare"
                + " installation?\n\nJa behåller dem.\nNej tar bort dem.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Engelska";
            names["sq"] = "Albanska";
            names["it"] = "Italienska";
            names["de"] = "Tyska";
            names["fr"] = "Franska";
            names["es"] = "Spanska";
            names["pt"] = "Portugisiska";
            names["nl"] = "Nederländska";
            names["el"] = "Grekiska";
            names["tr"] = "Turkiska";
            names["sr"] = "Serbiska";
            names["hr"] = "Kroatiska";
            names["mk"] = "Makedonska";
            names["bg"] = "Bulgariska";
            names["ro"] = "Rumänska";
            names["pl"] = "Polska";
            names["ru"] = "Ryska";
            names["uk"] = "Ukrainska";
            names["cs"] = "Tjeckiska";
            names["hu"] = "Ungerska";
            names["sv"] = "Svenska";
            names["no"] = "Norska";
            names["da"] = "Danska";
            names["fi"] = "Finska";
            names["ar"] = "Arabiska";
            names["zh"] = "Kinesiska";
            names["ja"] = "Japanska";
            names["ko"] = "Koreanska";
            return names;
        }
    }
}
