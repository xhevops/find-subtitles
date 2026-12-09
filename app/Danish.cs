using System.Collections.Generic;

namespace FindSubtitles
{
    static class Danish
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Undertekster";
            Texts.MenuAll = "Alle";
            Texts.MenuSettings = "Indstillinger";
            Texts.MenuUpdate = "Opdater Find Subtitles";

            Texts.FindTitle = "Find undertekster";
            Texts.Close = "Luk";
            Texts.Done = "Færdig.";
            Texts.Searching = "Søger, det kan tage et minut...";
            Texts.RowWaiting = "venter";
            Texts.RowSearching = "søger...";
            Texts.RowAlreadyHere = "findes allerede";
            Texts.RowNotACode = "ikke en sprogkode";
            Texts.RowFailed = "mislykkedes";
            Texts.RowDownloaded = "hentet";
            Texts.RowNotFound = "ikke fundet";
            Texts.RowNoKey = "denne version har ingen OpenSubtitles-nøgle";
            Texts.RowNoConnection = "ingen forbindelse til OpenSubtitles.com";
            Texts.RowAnswered = "OpenSubtitles.com svarede {0}";
            Texts.RowLimit = "den daglige grænse hos OpenSubtitles.com er nået";

            Texts.AccountRefused = "OpenSubtitles.com godkendte ikke din konto. Du kan kontrollere den i"
                + " Indstillinger.";
            Texts.NewOnesAt = " Nye fra {0}.";
            Texts.AccountUsedUp = "Din OpenSubtitles.com-konto har ikke flere downloads i dag.";
            Texts.AccountLeftOne = "OpenSubtitles.com tillader 1 download mere i dag med din konto.";
            Texts.AccountLeftMany = "OpenSubtitles.com tillader {0} downloads mere i dag med din konto.";
            Texts.AddressLeftOne = "OpenSubtitles.com tillader 1 download mere i dag uden konto.";
            Texts.AddressLeftMany = "OpenSubtitles.com tillader {0} downloads mere i dag uden konto.";
            Texts.AddressUsedUp = "Uden konto tillader OpenSubtitles.com 5 downloads om dagen pr. internetadresse.";
            Texts.AddAccount = "For 20 om dagen skal du tilføje din gratis OpenSubtitles.com-konto i Indstillinger.";

            Texts.UpdateAvailable = "Version {0} af Find Subtitles er tilgængelig.";
            Texts.Updated = "Find Subtitles er opdateret til version {0}.";
            Texts.UpdateButton = "Opdater";
            Texts.NotNow = "Ikke nu";
            Texts.SkipVersion = "Spring denne version over";
            Texts.UpdateHint = "Opdateringen installeres, når du lukker dette vindue.";
            Texts.UpdateOnClose = "Version {0} installeres, når du lukker dette vindue.";
            Texts.UpdateFailed = "Opdateringen lykkedes ikke: {0}";
            Texts.UpdateDamaged = "den hentede fil er ikke den udgivne";

            Texts.CheckUpdates = "Søg efter opdateringer";
            Texts.Checking = "Kontrollerer...";
            Texts.UpToDate = "Du har den nyeste version.";
            Texts.CheckedNow = "Kontrolleret lige nu.";
            Texts.CheckedMinute = "Kontrolleret for 1 minut siden.";
            Texts.CheckedMinutes = "Kontrolleret for {0} minutter siden.";
            Texts.CheckedHour = "Kontrolleret for cirka 1 time siden.";
            Texts.CheckedHours = "Kontrolleret for cirka {0} timer siden.";
            Texts.CheckedDay = "Kontrolleret for cirka 1 dag siden.";
            Texts.CheckedDays = "Kontrolleret for cirka {0} dage siden.";
            Texts.CheckFailed = "Kontrollen lykkedes ikke: {0}";
            Texts.NotInstalledCopy = "Denne kopi er ikke installeret og kan derfor ikke opdatere sig selv.";

            Texts.SettingsTitle = "Indstillinger for undertekster";
            Texts.Intro = "Menuen Undertekster tilbyder hvert markeret sprog.";
            Texts.NoneTicked = "Intet sprog er markeret. Menuen Undertekster tilbyder kun Indstillinger.";
            Texts.FindLanguage = "Find et sprog:";
            Texts.OtherCodes = "Andre sprogkoder, adskilt af kommaer:";
            Texts.SavedAtOnce = "Sprogændringer gemmes automatisk.";
            Texts.NotACode = "Ikke en sprogkode: {0}";
            Texts.SectionLanguages = "Undertekstsprog";
            Texts.SectionAbout = "Om denne app";
            Texts.ProgramLanguage = "Programsprog:";
            Texts.FollowWindows = "Samme som Windows";

            Texts.Limits = "Uden konto tillader OpenSubtitles.com 5 downloads om dagen pr. internetadresse. Med"
                + " en gratis konto 20, med en VIP-konto 1000.";
            Texts.AccountHeading = "OpenSubtitles.com-konto (valgfri)";
            Texts.UserName = "Brugernavn, ikke e-mailadressen:";
            Texts.Password = "Adgangskode:";
            Texts.SaveAccount = "Gem konto";
            Texts.ForgetAccount = "Glem konto";
            Texts.AccountSaved = "Kontoen {0} er gemt.";
            Texts.NoAccount = "Ingen konto gemt.";
            Texts.EnterAccount = "Angiv dit brugernavn og din adgangskode til OpenSubtitles.com.";
            Texts.PairRefused = "OpenSubtitles.com afviste dette brugernavn og denne adgangskode.";
            Texts.EmailGiven = "OpenSubtitles.com vil have dit brugernavn her, ikke din e-mailadresse.";
            Texts.NotReached = "OpenSubtitles.com kunne ikke nås: {0}";
            Texts.NoKey = "Denne version har ingen OpenSubtitles-nøgle.";

            Texts.NotePassword = "Windows opbevarer adgangskoden i Legitimationsstyring.";
            Texts.NoteSent = "En søgning sender filnavnet og en kort hash af filen.";
            Texts.NoteVideo = "Selve videoen sendes aldrig.";
            Texts.ReportLink = "Rapportér et problem eller et manglende sprog";

            Texts.InstallQuestion = "Installer Find Subtitles for denne bruger?\n\nDet føjer menuen Undertekster"
                + " til videofiler.\n\n" + Texts.Credit + ".\nMIT-licensen gemmes ved siden af programmet.";
            Texts.Installed = "Installeret.\n\nHøjreklik på en videofil, Vis flere indstillinger, Undertekster.";
            Texts.CloseWindows = "Luk alle vinduer i Find Subtitles, og prøv igen.";
            Texts.RemoveQuestion = "Fjern Find Subtitles for denne bruger?";
            Texts.KeepDataQuestion = "Behold dine undertekstsprog og din gemte konto til en senere"
                + " installation?\n\nJa beholder dem.\nNej sletter dem.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Engelsk";
            names["sq"] = "Albansk";
            names["it"] = "Italiensk";
            names["de"] = "Tysk";
            names["fr"] = "Fransk";
            names["es"] = "Spansk";
            names["pt"] = "Portugisisk";
            names["nl"] = "Hollandsk";
            names["el"] = "Græsk";
            names["tr"] = "Tyrkisk";
            names["sr"] = "Serbisk";
            names["hr"] = "Kroatisk";
            names["mk"] = "Makedonsk";
            names["bg"] = "Bulgarsk";
            names["ro"] = "Rumænsk";
            names["pl"] = "Polsk";
            names["ru"] = "Russisk";
            names["uk"] = "Ukrainsk";
            names["cs"] = "Tjekkisk";
            names["hu"] = "Ungarsk";
            names["sv"] = "Svensk";
            names["no"] = "Norsk";
            names["da"] = "Dansk";
            names["fi"] = "Finsk";
            names["ar"] = "Arabisk";
            names["zh"] = "Kinesisk";
            names["ja"] = "Japansk";
            names["ko"] = "Koreansk";
            return names;
        }
    }
}
