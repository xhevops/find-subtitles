using System.Collections.Generic;

namespace FindSubtitles
{
    static class Romanian
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Subtitrări";
            Texts.MenuAll = "Toate";
            Texts.MenuSettings = "Setări";
            Texts.MenuUpdate = "Actualizează Find Subtitles";

            Texts.FindTitle = "Caută subtitrări";
            Texts.Close = "Închide";
            Texts.Done = "Gata.";
            Texts.Searching = "Se caută, poate dura un minut...";
            Texts.RowWaiting = "în așteptare";
            Texts.RowSearching = "se caută...";
            Texts.RowAlreadyHere = "există deja";
            Texts.RowNotACode = "nu este un cod de limbă";
            Texts.RowFailed = "eșuat";
            Texts.RowDownloaded = "descărcat";
            Texts.RowNotFound = "negăsit";
            Texts.RowNoKey = "această versiune nu are cheie OpenSubtitles";
            Texts.RowNoConnection = "fără conexiune la OpenSubtitles.com";
            Texts.RowAnswered = "OpenSubtitles.com a răspuns {0}";
            Texts.RowLimit = "limita zilnică OpenSubtitles.com a fost atinsă";

            Texts.AccountRefused = "OpenSubtitles.com nu a acceptat contul dvs. Îl puteți verifica în Setări.";
            Texts.NewOnesAt = " Altele noi de la {0}.";
            Texts.AccountUsedUp = "Contul dvs. OpenSubtitles.com nu mai are descărcări astăzi.";
            Texts.AccountLeftOne = "Descărcări rămase astăzi cu contul dvs. OpenSubtitles.com: 1.";
            Texts.AccountLeftMany = "Descărcări rămase astăzi cu contul dvs. OpenSubtitles.com: {0}.";
            Texts.AddressLeftOne = "Descărcări rămase astăzi fără cont OpenSubtitles.com: 1.";
            Texts.AddressLeftMany = "Descărcări rămase astăzi fără cont OpenSubtitles.com: {0}.";
            Texts.AddressUsedUp = "Fără cont, OpenSubtitles.com permite 5 descărcări pe zi pentru o adresă de"
                + " internet.";
            Texts.AddAccount = "Pentru 20 pe zi, adăugați contul dvs. gratuit OpenSubtitles.com în Setări.";

            Texts.UpdateAvailable = "Versiunea {0} a Find Subtitles este disponibilă.";
            Texts.Updated = "Find Subtitles a fost actualizat la versiunea {0}.";
            Texts.UpdateButton = "Actualizează";
            Texts.NotNow = "Nu acum";
            Texts.SkipVersion = "Omite această versiune";
            Texts.UpdateHint = "Actualizarea se instalează când închideți această fereastră.";
            Texts.UpdateOnClose = "Versiunea {0} va fi instalată când închideți această fereastră.";
            Texts.UpdateFailed = "Actualizarea nu a reușit: {0}";
            Texts.UpdateDamaged = "fișierul descărcat nu este cel publicat";

            Texts.CheckUpdates = "Caută actualizări";
            Texts.Checking = "Se verifică...";
            Texts.UpToDate = "Aveți cea mai recentă versiune.";
            Texts.CheckedNow = "Verificat chiar acum.";
            Texts.CheckedMinute = "Verificat acum 1 min.";
            Texts.CheckedMinutes = "Verificat acum {0} min.";
            Texts.CheckedHour = "Verificat acum aproximativ 1 oră.";
            Texts.CheckedHours = "Verificat acum aproximativ {0} ore.";
            Texts.CheckedDay = "Verificat acum aproximativ 1 zi.";
            Texts.CheckedDays = "Verificat acum aproximativ {0} zile.";
            Texts.CheckFailed = "Verificarea nu a reușit: {0}";
            Texts.NotInstalledCopy = "Această copie nu este instalată, deci nu se poate actualiza singură.";

            Texts.SettingsTitle = "Setări subtitrări";
            Texts.Intro = "Meniul Subtitrări oferă fiecare limbă bifată.";
            Texts.NoneTicked = "Nicio limbă bifată. Meniul Subtitrări oferă doar Setări.";
            Texts.FindLanguage = "Caută o limbă:";
            Texts.OtherCodes = "Alte coduri de limbă, separate prin virgule:";
            Texts.SavedAtOnce = "Modificările de limbă se salvează automat.";
            Texts.NotACode = "Nu este un cod de limbă: {0}";
            Texts.SectionLanguages = "Limbile subtitrărilor";
            Texts.SectionAbout = "Despre această aplicație";
            Texts.ProgramLanguage = "Limba programului:";
            Texts.FollowWindows = "La fel ca Windows";

            Texts.Limits = "Fără cont, OpenSubtitles.com permite 5 descărcări pe zi pentru o adresă de internet."
                + " Cu un cont gratuit 20, cu un cont VIP 1000.";
            Texts.AccountHeading = "Cont OpenSubtitles.com (opțional)";
            Texts.UserName = "Nume de utilizator, nu e-mailul:";
            Texts.Password = "Parolă:";
            Texts.SaveAccount = "Salvează contul";
            Texts.ForgetAccount = "Uită contul";
            Texts.AccountSaved = "Contul {0} este salvat.";
            Texts.NoAccount = "Niciun cont salvat.";
            Texts.EnterAccount = "Introduceți numele de utilizator și parola OpenSubtitles.com.";
            Texts.PairRefused = "OpenSubtitles.com a refuzat acest nume de utilizator și această parolă.";
            Texts.EmailGiven = "OpenSubtitles.com cere aici numele de utilizator, nu adresa de e-mail.";
            Texts.NotReached = "OpenSubtitles.com nu a putut fi contactat: {0}";
            Texts.NoKey = "Această versiune nu are cheie OpenSubtitles.";

            Texts.NotePassword = "Windows păstrează parola în Managerul de acreditări.";
            Texts.NoteSent = "O căutare trimite numele fișierului și un hash scurt al fișierului.";
            Texts.NoteVideo = "Videoclipul în sine nu este trimis niciodată.";
            Texts.ReportLink = "Raportați o problemă sau o limbă lipsă";

            Texts.InstallQuestion = "Instalați Find Subtitles pentru acest utilizator?\n\nAdaugă un meniu"
                + " Subtitrări la fișierele video.\n\n" + Texts.Credit + ".\nLicența MIT este salvată lângă program.";
            Texts.Installed = "Instalat.\n\nClic dreapta pe un fișier video, Afișați mai multe opțiuni, Subtitrări.";
            Texts.CloseWindows = "Închideți toate ferestrele Find Subtitles și încercați din nou.";
            Texts.RemoveQuestion = "Eliminați Find Subtitles pentru acest utilizator?";
            Texts.KeepDataQuestion = "Păstrați limbile subtitrărilor și contul salvat pentru o instalare"
                + " ulterioară?\n\nDa le păstrează.\nNu le șterge.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Engleză";
            names["sq"] = "Albaneză";
            names["it"] = "Italiană";
            names["de"] = "Germană";
            names["fr"] = "Franceză";
            names["es"] = "Spaniolă";
            names["pt"] = "Portugheză";
            names["nl"] = "Neerlandeză";
            names["el"] = "Greacă";
            names["tr"] = "Turcă";
            names["sr"] = "Sârbă";
            names["hr"] = "Croată";
            names["mk"] = "Macedoneană";
            names["bg"] = "Bulgară";
            names["ro"] = "Română";
            names["pl"] = "Poloneză";
            names["ru"] = "Rusă";
            names["uk"] = "Ucraineană";
            names["cs"] = "Cehă";
            names["hu"] = "Maghiară";
            names["sv"] = "Suedeză";
            names["no"] = "Norvegiană";
            names["da"] = "Daneză";
            names["fi"] = "Finlandeză";
            names["ar"] = "Arabă";
            names["zh"] = "Chineză";
            names["ja"] = "Japoneză";
            names["ko"] = "Coreeană";
            return names;
        }
    }
}
