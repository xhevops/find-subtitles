using System.Collections.Generic;

namespace FindSubtitles
{
    static class Serbian
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Titlovi";
            Texts.MenuAll = "Svi";
            Texts.MenuSettings = "Podešavanja";
            Texts.MenuUpdate = "Ažuriraj Find Subtitles";

            Texts.FindTitle = "Pronađi titlove";
            Texts.Close = "Zatvori";
            Texts.Done = "Gotovo.";
            Texts.Searching = "Pretraga je u toku, može potrajati minut...";
            Texts.RowWaiting = "čeka";
            Texts.RowSearching = "traži se...";
            Texts.RowAlreadyHere = "već postoji";
            Texts.RowNotACode = "nije kôd jezika";
            Texts.RowFailed = "nije uspelo";
            Texts.RowDownloaded = "preuzeto";
            Texts.RowNotFound = "nije pronađeno";
            Texts.RowNoKey = "ova verzija nema OpenSubtitles ključ";
            Texts.RowNoConnection = "nema veze sa OpenSubtitles.com";
            Texts.RowAnswered = "OpenSubtitles.com je odgovorio {0}";
            Texts.RowLimit = "dostignut je dnevni limit OpenSubtitles.com";

            Texts.AccountRefused = "OpenSubtitles.com nije prihvatio vaš nalog. Možete ga proveriti u Podešavanjima.";
            Texts.NewOnesAt = " Nova od {0}.";
            Texts.AccountUsedUp = "Vaš OpenSubtitles.com nalog danas nema više preuzimanja.";
            Texts.AccountLeftOne = "Preostala preuzimanja danas sa vašim OpenSubtitles.com nalogom: 1.";
            Texts.AccountLeftMany = "Preostala preuzimanja danas sa vašim OpenSubtitles.com nalogom: {0}.";
            Texts.AddressLeftOne = "Preostala preuzimanja danas bez OpenSubtitles.com naloga: 1.";
            Texts.AddressLeftMany = "Preostala preuzimanja danas bez OpenSubtitles.com naloga: {0}.";
            Texts.AddressUsedUp = "Bez naloga OpenSubtitles.com dozvoljava 5 preuzimanja dnevno po internet adresi.";
            Texts.AddAccount = "Za 20 dnevno dodajte svoj besplatni OpenSubtitles.com nalog u Podešavanjima.";

            Texts.UpdateAvailable = "Dostupna je verzija {0} programa Find Subtitles.";
            Texts.Updated = "Find Subtitles je ažuriran na verziju {0}.";
            Texts.UpdateButton = "Ažuriraj";
            Texts.NotNow = "Ne sada";
            Texts.SkipVersion = "Preskoči ovu verziju";
            Texts.UpdateHint = "Ažuriranje se instalira kada zatvorite ovaj prozor.";
            Texts.UpdateOnClose = "Verzija {0} biće instalirana kada zatvorite ovaj prozor.";
            Texts.UpdateFailed = "Ažuriranje nije uspelo: {0}";
            Texts.UpdateDamaged = "preuzeta datoteka nije ona objavljena";

            Texts.CheckUpdates = "Proveri ažuriranja";
            Texts.Checking = "Proverava se...";
            Texts.UpToDate = "Imate najnoviju verziju.";
            Texts.CheckedNow = "Provereno upravo sada.";
            Texts.CheckedMinute = "Provereno pre 1 min.";
            Texts.CheckedMinutes = "Provereno pre {0} min.";
            Texts.CheckedHour = "Provereno pre oko 1 h.";
            Texts.CheckedHours = "Provereno pre oko {0} h.";
            Texts.CheckedDay = "Provereno pre oko 1 dan.";
            Texts.CheckedDays = "Provereno pre oko {0} dana.";
            Texts.CheckFailed = "Provera nije uspela: {0}";
            Texts.NotInstalledCopy = "Ova kopija nije instalirana, pa ne može sama da se ažurira.";

            Texts.SettingsTitle = "Podešavanja titlova";
            Texts.Intro = "Meni Titlovi nudi svaki označeni jezik.";
            Texts.NoneTicked = "Nijedan jezik nije označen. Meni Titlovi nudi samo Podešavanja.";
            Texts.FindLanguage = "Pronađi jezik:";
            Texts.OtherCodes = "Drugi kodovi jezika, odvojeni zarezima:";
            Texts.SavedAtOnce = "Izmene jezika se čuvaju automatski.";
            Texts.NotACode = "Nije kôd jezika: {0}";
            Texts.SectionLanguages = "Jezici titlova";
            Texts.SectionAbout = "O ovoj aplikaciji";
            Texts.ProgramLanguage = "Jezik programa:";
            Texts.FollowWindows = "Isto kao Windows";

            Texts.Limits = "Bez naloga OpenSubtitles.com dozvoljava 5 preuzimanja dnevno po internet adresi. Sa"
                + " besplatnim nalogom 20, sa VIP nalogom 1000.";
            Texts.AccountHeading = "OpenSubtitles.com nalog (opciono)";
            Texts.UserName = "Korisničko ime, ne e-pošta:";
            Texts.Password = "Lozinka:";
            Texts.SaveAccount = "Sačuvaj nalog";
            Texts.ForgetAccount = "Zaboravi nalog";
            Texts.AccountSaved = "Nalog {0} je sačuvan.";
            Texts.NoAccount = "Nijedan nalog nije sačuvan.";
            Texts.EnterAccount = "Unesite korisničko ime i lozinku za OpenSubtitles.com.";
            Texts.PairRefused = "OpenSubtitles.com je odbio ovo korisničko ime i lozinku.";
            Texts.EmailGiven = "OpenSubtitles.com ovde traži korisničko ime, a ne adresu e-pošte.";
            Texts.NotReached = "Nije moguće povezati se sa OpenSubtitles.com: {0}";
            Texts.NoKey = "Ova verzija nema OpenSubtitles ključ.";

            Texts.NotePassword = "Windows čuva lozinku u Menadžeru akreditiva.";
            Texts.NoteSent = "Pretraga šalje ime datoteke i kratak heš datoteke.";
            Texts.NoteVideo = "Sam video se nikada ne šalje.";
            Texts.ReportLink = "Prijavite problem ili jezik koji nedostaje";

            Texts.InstallQuestion = "Instalirati Find Subtitles za ovog korisnika?\n\nDodaje meni Titlovi video"
                + " datotekama.\n\n" + Texts.Credit + ".\nMIT licenca se čuva pored programa.";
            Texts.Installed = "Instalirano.\n\nDesni klik na video datoteku, Prikaži još opcija, Titlovi.";
            Texts.CloseWindows = "Zatvorite sve prozore programa Find Subtitles i pokušajte ponovo.";
            Texts.RemoveQuestion = "Ukloniti Find Subtitles za ovog korisnika?";
            Texts.KeepDataQuestion = "Zadržati jezike titlova i sačuvani nalog za kasniju instalaciju?\n\nDa ih"
                + " zadržava.\nNe ih briše.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Engleski";
            names["sq"] = "Albanski";
            names["it"] = "Italijanski";
            names["de"] = "Nemački";
            names["fr"] = "Francuski";
            names["es"] = "Španski";
            names["pt"] = "Portugalski";
            names["nl"] = "Holandski";
            names["el"] = "Grčki";
            names["tr"] = "Turski";
            names["sr"] = "Srpski";
            names["hr"] = "Hrvatski";
            names["mk"] = "Makedonski";
            names["bg"] = "Bugarski";
            names["ro"] = "Rumunski";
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
