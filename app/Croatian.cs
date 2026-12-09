using System.Collections.Generic;

namespace FindSubtitles
{
    static class Croatian
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Titlovi";
            Texts.MenuAll = "Svi";
            Texts.MenuSettings = "Postavke";
            Texts.MenuUpdate = "Ažuriraj Find Subtitles";

            Texts.FindTitle = "Pronađi titlove";
            Texts.Close = "Zatvori";
            Texts.Done = "Gotovo.";
            Texts.Searching = "Pretraživanje je u tijeku, može potrajati minutu...";
            Texts.RowWaiting = "čeka";
            Texts.RowSearching = "traži se...";
            Texts.RowAlreadyHere = "već postoji";
            Texts.RowNotACode = "nije kôd jezika";
            Texts.RowFailed = "nije uspjelo";
            Texts.RowDownloaded = "preuzeto";
            Texts.RowNotFound = "nije pronađeno";
            Texts.RowNoKey = "ova verzija nema OpenSubtitles ključ";
            Texts.RowNoConnection = "nema veze s OpenSubtitles.com";
            Texts.RowAnswered = "OpenSubtitles.com je odgovorio {0}";
            Texts.RowLimit = "dosegnuto je dnevno ograničenje OpenSubtitles.com";

            Texts.AccountRefused = "OpenSubtitles.com nije prihvatio vaš račun. Možete ga provjeriti u Postavkama.";
            Texts.NewOnesAt = " Nova od {0}.";
            Texts.AccountUsedUp = "Vaš OpenSubtitles.com račun danas nema više preuzimanja.";
            Texts.AccountLeftOne = "Preostala preuzimanja danas s vašim OpenSubtitles.com računom: 1.";
            Texts.AccountLeftMany = "Preostala preuzimanja danas s vašim OpenSubtitles.com računom: {0}.";
            Texts.AddressLeftOne = "Preostala preuzimanja danas bez OpenSubtitles.com računa: 1.";
            Texts.AddressLeftMany = "Preostala preuzimanja danas bez OpenSubtitles.com računa: {0}.";
            Texts.AddressUsedUp = "Bez računa OpenSubtitles.com dopušta 5 preuzimanja dnevno po internetskoj adresi.";
            Texts.AddAccount = "Za 20 dnevno dodajte svoj besplatni OpenSubtitles.com račun u Postavkama.";

            Texts.UpdateAvailable = "Dostupna je verzija {0} programa Find Subtitles.";
            Texts.Updated = "Find Subtitles je ažuriran na verziju {0}.";
            Texts.UpdateButton = "Ažuriraj";
            Texts.NotNow = "Ne sada";
            Texts.SkipVersion = "Preskoči ovu verziju";
            Texts.UpdateHint = "Ažuriranje se instalira kada zatvorite ovaj prozor.";
            Texts.UpdateOnClose = "Verzija {0} instalirat će se kada zatvorite ovaj prozor.";
            Texts.UpdateFailed = "Ažuriranje nije uspjelo: {0}";
            Texts.UpdateDamaged = "preuzeta datoteka nije ona objavljena";

            Texts.CheckUpdates = "Provjeri ažuriranja";
            Texts.Checking = "Provjerava se...";
            Texts.UpToDate = "Imate najnoviju verziju.";
            Texts.CheckedNow = "Provjereno upravo sada.";
            Texts.CheckedMinute = "Provjereno prije 1 min.";
            Texts.CheckedMinutes = "Provjereno prije {0} min.";
            Texts.CheckedHour = "Provjereno prije oko 1 h.";
            Texts.CheckedHours = "Provjereno prije oko {0} h.";
            Texts.CheckedDay = "Provjereno prije oko 1 dan.";
            Texts.CheckedDays = "Provjereno prije oko {0} dana.";
            Texts.CheckFailed = "Provjera nije uspjela: {0}";
            Texts.NotInstalledCopy = "Ova kopija nije instalirana pa se ne može sama ažurirati.";

            Texts.SettingsTitle = "Postavke titlova";
            Texts.Intro = "Izbornik Titlovi nudi svaki označeni jezik.";
            Texts.NoneTicked = "Nijedan jezik nije označen. Izbornik Titlovi nudi samo Postavke.";
            Texts.FindLanguage = "Pronađi jezik:";
            Texts.OtherCodes = "Drugi kodovi jezika, odvojeni zarezima:";
            Texts.SavedAtOnce = "Promjene jezika spremaju se automatski.";
            Texts.NotACode = "Nije kôd jezika: {0}";
            Texts.SectionLanguages = "Jezici titlova";
            Texts.SectionAbout = "O ovoj aplikaciji";
            Texts.ProgramLanguage = "Jezik programa:";
            Texts.FollowWindows = "Isto kao Windows";

            Texts.Limits = "Bez računa OpenSubtitles.com dopušta 5 preuzimanja dnevno po internetskoj adresi. S"
                + " besplatnim računom 20, s VIP računom 1000.";
            Texts.AccountHeading = "OpenSubtitles.com račun (neobavezno)";
            Texts.UserName = "Korisničko ime, ne e-pošta:";
            Texts.Password = "Lozinka:";
            Texts.SaveAccount = "Spremi račun";
            Texts.ForgetAccount = "Zaboravi račun";
            Texts.AccountSaved = "Račun {0} je spremljen.";
            Texts.NoAccount = "Nijedan račun nije spremljen.";
            Texts.EnterAccount = "Unesite korisničko ime i lozinku za OpenSubtitles.com.";
            Texts.PairRefused = "OpenSubtitles.com je odbio ovo korisničko ime i lozinku.";
            Texts.EmailGiven = "OpenSubtitles.com ovdje traži korisničko ime, a ne adresu e-pošte.";
            Texts.NotReached = "Nije moguće povezati se s OpenSubtitles.com: {0}";
            Texts.NoKey = "Ova verzija nema OpenSubtitles ključ.";

            Texts.NotePassword = "Windows čuva lozinku u Upravitelju vjerodajnica.";
            Texts.NoteSent = "Pretraživanje šalje naziv datoteke i kratak hash datoteke.";
            Texts.NoteVideo = "Sam videozapis nikada se ne šalje.";
            Texts.ReportLink = "Prijavite problem ili jezik koji nedostaje";

            Texts.InstallQuestion = "Instalirati Find Subtitles za ovog korisnika?\n\nDodaje izbornik Titlovi"
                + " videodatotekama.\n\n" + Texts.Credit + ".\nMIT licenca sprema se pokraj programa.";
            Texts.Installed = "Instalirano.\n\nDesni klik na videodatoteku, Prikaži više mogućnosti, Titlovi.";
            Texts.CloseWindows = "Zatvorite sve prozore programa Find Subtitles i pokušajte ponovno.";
            Texts.RemoveQuestion = "Ukloniti Find Subtitles za ovog korisnika?";
            Texts.KeepDataQuestion = "Zadržati jezike titlova i spremljeni račun za kasniju instalaciju?\n\nDa ih"
                + " zadržava.\nNe ih briše.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Engleski";
            names["sq"] = "Albanski";
            names["it"] = "Talijanski";
            names["de"] = "Njemački";
            names["fr"] = "Francuski";
            names["es"] = "Španjolski";
            names["pt"] = "Portugalski";
            names["nl"] = "Nizozemski";
            names["el"] = "Grčki";
            names["tr"] = "Turski";
            names["sr"] = "Srpski";
            names["hr"] = "Hrvatski";
            names["mk"] = "Makedonski";
            names["bg"] = "Bugarski";
            names["ro"] = "Rumunjski";
            names["pl"] = "Poljski";
            names["ru"] = "Ruski";
            names["uk"] = "Ukrajinski";
            names["cs"] = "Češki";
            names["hu"] = "Mađarski";
            names["sv"] = "Švedski";
            names["no"] = "Norveški";
            names["da"] = "Danski";
            names["fi"] = "Finski";
            names["ar"] = "Arapski";
            names["zh"] = "Kineski";
            names["ja"] = "Japanski";
            names["ko"] = "Korejski";
            return names;
        }
    }
}
