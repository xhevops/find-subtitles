using System.Collections.Generic;

namespace FindSubtitles
{
    static class Italian
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Sottotitoli";
            Texts.MenuAll = "Tutti";
            Texts.MenuSettings = "Impostazioni";
            Texts.MenuUpdate = "Aggiorna Find Subtitles";

            Texts.FindTitle = "Cerca sottotitoli";
            Texts.Close = "Chiudi";
            Texts.Done = "Fatto.";
            Texts.Searching = "Ricerca in corso, può richiedere un minuto...";
            Texts.RowWaiting = "in attesa";
            Texts.RowSearching = "ricerca...";
            Texts.RowAlreadyHere = "già presente";
            Texts.RowNotACode = "non è un codice lingua";
            Texts.RowFailed = "non riuscito";
            Texts.RowDownloaded = "scaricato";
            Texts.RowNotFound = "non trovato";
            Texts.RowNoKey = "questa versione non ha una chiave OpenSubtitles";
            Texts.RowNoConnection = "nessuna connessione a OpenSubtitles.com";
            Texts.RowAnswered = "OpenSubtitles.com ha risposto {0}";
            Texts.RowLimit = "limite giornaliero di OpenSubtitles.com raggiunto";

            Texts.AccountRefused = "OpenSubtitles.com non ha accettato il suo account. Può controllarlo nelle"
                + " Impostazioni.";
            Texts.NewOnesAt = " Nuovi dalle {0}.";
            Texts.AccountUsedUp = "Il suo account OpenSubtitles.com non ha più download per oggi.";
            Texts.AccountLeftOne = "OpenSubtitles.com consente oggi ancora 1 download con il suo account.";
            Texts.AccountLeftMany = "OpenSubtitles.com consente oggi ancora {0} download con il suo account.";
            Texts.AddressLeftOne = "OpenSubtitles.com consente oggi ancora 1 download senza account.";
            Texts.AddressLeftMany = "OpenSubtitles.com consente oggi ancora {0} download senza account.";
            Texts.AddressUsedUp = "Senza account, OpenSubtitles.com consente 5 download al giorno per indirizzo"
                + " internet.";
            Texts.AddAccount = "Per 20 al giorno, aggiunga il suo account gratuito OpenSubtitles.com nelle"
                + " Impostazioni.";

            Texts.UpdateAvailable = "È disponibile la versione {0} di Find Subtitles.";
            Texts.Updated = "Find Subtitles è aggiornato alla versione {0}.";
            Texts.UpdateButton = "Aggiorna";
            Texts.NotNow = "Non ora";
            Texts.SkipVersion = "Salta questa versione";
            Texts.UpdateHint = "L'aggiornamento viene installato alla chiusura di questa finestra.";
            Texts.UpdateOnClose = "La versione {0} verrà installata alla chiusura di questa finestra.";
            Texts.UpdateFailed = "L'aggiornamento non è riuscito: {0}";
            Texts.UpdateDamaged = "il file scaricato non è quello pubblicato";

            Texts.CheckUpdates = "Cerca aggiornamenti";
            Texts.Checking = "Controllo in corso...";
            Texts.UpToDate = "Ha la versione più recente.";
            Texts.CheckedNow = "Controllato proprio ora.";
            Texts.CheckedMinute = "Controllato 1 minuto fa.";
            Texts.CheckedMinutes = "Controllato {0} minuti fa.";
            Texts.CheckedHour = "Controllato circa 1 ora fa.";
            Texts.CheckedHours = "Controllato circa {0} ore fa.";
            Texts.CheckedDay = "Controllato circa 1 giorno fa.";
            Texts.CheckedDays = "Controllato circa {0} giorni fa.";
            Texts.CheckFailed = "Il controllo non è riuscito: {0}";
            Texts.NotInstalledCopy = "Questa copia non è installata e non può aggiornarsi da sola.";

            Texts.SettingsTitle = "Impostazioni dei sottotitoli";
            Texts.Intro = "Il menu Sottotitoli offre ogni lingua selezionata.";
            Texts.NoneTicked = "Nessuna lingua selezionata. Il menu Sottotitoli offre solo le Impostazioni.";
            Texts.FindLanguage = "Cerca una lingua:";
            Texts.OtherCodes = "Altri codici lingua, separati da virgole:";
            Texts.SavedAtOnce = "Le modifiche alle lingue vengono salvate automaticamente.";
            Texts.NotACode = "Non è un codice lingua: {0}";
            Texts.SectionLanguages = "Lingue dei sottotitoli";
            Texts.SectionAbout = "Informazioni sull'app";
            Texts.ProgramLanguage = "Lingua del programma:";
            Texts.FollowWindows = "Come Windows";

            Texts.Limits = "Senza account, OpenSubtitles.com consente 5 download al giorno per indirizzo"
                + " internet. Con un account gratuito 20, con un account VIP 1000.";
            Texts.AccountHeading = "Account OpenSubtitles.com (facoltativo)";
            Texts.UserName = "Nome utente, non l'e-mail:";
            Texts.Password = "Password:";
            Texts.SaveAccount = "Salva account";
            Texts.ForgetAccount = "Dimentica account";
            Texts.AccountSaved = "L'account {0} è salvato.";
            Texts.NoAccount = "Nessun account salvato.";
            Texts.EnterAccount = "Inserisca nome utente e password di OpenSubtitles.com.";
            Texts.PairRefused = "OpenSubtitles.com ha rifiutato nome utente e password.";
            Texts.EmailGiven = "OpenSubtitles.com vuole qui il nome utente, non l'indirizzo e-mail.";
            Texts.NotReached = "Impossibile raggiungere OpenSubtitles.com: {0}";
            Texts.NoKey = "Questa versione non ha una chiave OpenSubtitles.";

            Texts.NotePassword = "Windows conserva la password in Gestione credenziali.";
            Texts.NoteSent = "Una ricerca invia il nome del file e un breve hash del file.";
            Texts.NoteVideo = "Il video stesso non viene mai inviato.";
            Texts.ReportLink = "Segnala un problema o una lingua mancante";

            Texts.InstallQuestion = "Installare Find Subtitles per questo utente?\n\nAggiunge un menu Sottotitoli"
                + " ai file video.\n\n" + Texts.Credit + ".\nLa licenza MIT viene salvata accanto al programma.";
            Texts.Installed = "Installato.\n\nClic destro su un file video, Mostra altre opzioni, Sottotitoli.";
            Texts.CloseWindows = "Chiuda tutte le finestre di Find Subtitles e riprovi.";
            Texts.RemoveQuestion = "Rimuovere Find Subtitles per questo utente?";
            Texts.KeepDataQuestion = "Conservare le lingue dei sottotitoli e l'account salvato per una futura"
                + " installazione?\n\nSì li conserva.\nNo li elimina.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Inglese";
            names["sq"] = "Albanese";
            names["it"] = "Italiano";
            names["de"] = "Tedesco";
            names["fr"] = "Francese";
            names["es"] = "Spagnolo";
            names["pt"] = "Portoghese";
            names["nl"] = "Olandese";
            names["el"] = "Greco";
            names["tr"] = "Turco";
            names["sr"] = "Serbo";
            names["hr"] = "Croato";
            names["mk"] = "Macedone";
            names["bg"] = "Bulgaro";
            names["ro"] = "Rumeno";
            names["pl"] = "Polacco";
            names["ru"] = "Russo";
            names["uk"] = "Ucraino";
            names["cs"] = "Ceco";
            names["hu"] = "Ungherese";
            names["sv"] = "Svedese";
            names["no"] = "Norvegese";
            names["da"] = "Danese";
            names["fi"] = "Finlandese";
            names["ar"] = "Arabo";
            names["zh"] = "Cinese";
            names["ja"] = "Giapponese";
            names["ko"] = "Coreano";
            return names;
        }
    }
}
