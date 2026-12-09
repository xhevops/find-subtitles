using System.Collections.Generic;

namespace FindSubtitles
{
    static class German
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Untertitel";
            Texts.MenuAll = "Alle";
            Texts.MenuSettings = "Einstellungen";
            Texts.MenuUpdate = "Find Subtitles aktualisieren";

            Texts.FindTitle = "Untertitel suchen";
            Texts.Close = "Schließen";
            Texts.Done = "Fertig.";
            Texts.Searching = "Suche läuft, das kann eine Minute dauern...";
            Texts.RowWaiting = "wartet";
            Texts.RowSearching = "sucht...";
            Texts.RowAlreadyHere = "schon vorhanden";
            Texts.RowNotACode = "kein Sprachcode";
            Texts.RowFailed = "fehlgeschlagen";
            Texts.RowDownloaded = "heruntergeladen";
            Texts.RowNotFound = "nicht gefunden";
            Texts.RowNoKey = "diese Version hat keinen OpenSubtitles-Schlüssel";
            Texts.RowNoConnection = "keine Verbindung zu OpenSubtitles.com";
            Texts.RowAnswered = "OpenSubtitles.com antwortete {0}";
            Texts.RowLimit = "Tageslimit von OpenSubtitles.com erreicht";

            Texts.AccountRefused = "OpenSubtitles.com hat Ihr Konto nicht angenommen."
                + " Sie können es in den Einstellungen prüfen.";
            Texts.NewOnesAt = " Neue ab {0} Uhr.";
            Texts.AccountUsedUp = "Ihr OpenSubtitles.com-Konto hat heute keine Downloads mehr.";
            Texts.AccountLeftOne = "OpenSubtitles.com erlaubt heute noch 1 Download mit Ihrem Konto.";
            Texts.AccountLeftMany = "OpenSubtitles.com erlaubt heute noch {0} Downloads mit Ihrem Konto.";
            Texts.AddressLeftOne = "OpenSubtitles.com erlaubt heute noch 1 Download ohne Konto.";
            Texts.AddressLeftMany = "OpenSubtitles.com erlaubt heute noch {0} Downloads ohne Konto.";
            Texts.AddressUsedUp = "Ohne Konto erlaubt OpenSubtitles.com 5 Downloads pro Tag und Internetadresse.";
            Texts.AddAccount = "Für 20 pro Tag tragen Sie Ihr kostenloses OpenSubtitles.com-Konto"
                + " in den Einstellungen ein.";

            Texts.UpdateAvailable = "Version {0} von Find Subtitles ist verfügbar.";
            Texts.Updated = "Find Subtitles ist auf Version {0} aktualisiert.";
            Texts.UpdateButton = "Aktualisieren";
            Texts.NotNow = "Nicht jetzt";
            Texts.SkipVersion = "Diese Version überspringen";
            Texts.UpdateHint = "Die Aktualisierung wird installiert, wenn Sie dieses Fenster schließen.";
            Texts.UpdateOnClose = "Version {0} wird installiert, wenn Sie dieses Fenster schließen.";
            Texts.UpdateFailed = "Die Aktualisierung hat nicht geklappt: {0}";
            Texts.UpdateDamaged = "die heruntergeladene Datei ist nicht die veröffentlichte";

            Texts.CheckUpdates = "Nach Updates suchen";
            Texts.Checking = "Prüfung läuft...";
            Texts.UpToDate = "Sie haben die neueste Version.";
            Texts.CheckedNow = "Gerade eben geprüft.";
            Texts.CheckedMinute = "Vor 1 Minute geprüft.";
            Texts.CheckedMinutes = "Vor {0} Minuten geprüft.";
            Texts.CheckedHour = "Vor etwa 1 Stunde geprüft.";
            Texts.CheckedHours = "Vor etwa {0} Stunden geprüft.";
            Texts.CheckedDay = "Vor etwa 1 Tag geprüft.";
            Texts.CheckedDays = "Vor etwa {0} Tagen geprüft.";
            Texts.CheckFailed = "Die Prüfung hat nicht geklappt: {0}";
            Texts.NotInstalledCopy = "Diese Kopie ist nicht installiert und kann sich nicht selbst aktualisieren.";

            Texts.SettingsTitle = "Untertitel-Einstellungen";
            Texts.Intro = "Das Menü Untertitel bietet jede angekreuzte Sprache an.";
            Texts.NoneTicked = "Keine Sprache angekreuzt. Das Menü Untertitel bietet nur die Einstellungen an.";
            Texts.FindLanguage = "Sprache suchen:";
            Texts.OtherCodes = "Weitere Sprachcodes, durch Kommas getrennt:";
            Texts.SavedAtOnce = "Änderungen an den Sprachen werden automatisch gespeichert.";
            Texts.NotACode = "Kein Sprachcode: {0}";
            Texts.SectionLanguages = "Untertitelsprachen";
            Texts.SectionAbout = "Über diese App";
            Texts.ProgramLanguage = "Programmsprache:";
            Texts.FollowWindows = "Wie Windows";

            Texts.Limits = "Ohne Konto erlaubt OpenSubtitles.com 5 Downloads pro Tag und Internetadresse."
                + " Mit kostenlosem Konto 20, mit VIP-Konto 1000.";
            Texts.AccountHeading = "OpenSubtitles.com-Konto (optional)";
            Texts.UserName = "Benutzername, nicht die E-Mail-Adresse:";
            Texts.Password = "Passwort:";
            Texts.SaveAccount = "Konto speichern";
            Texts.ForgetAccount = "Konto vergessen";
            Texts.AccountSaved = "Das Konto {0} ist gespeichert.";
            Texts.NoAccount = "Kein Konto gespeichert.";
            Texts.EnterAccount = "Geben Sie Benutzername und Passwort von OpenSubtitles.com ein.";
            Texts.PairRefused = "OpenSubtitles.com hat Benutzername und Passwort abgelehnt.";
            Texts.EmailGiven = "OpenSubtitles.com erwartet hier den Benutzernamen, nicht die E-Mail-Adresse.";
            Texts.NotReached = "OpenSubtitles.com war nicht erreichbar: {0}";
            Texts.NoKey = "Diese Version hat keinen OpenSubtitles-Schlüssel.";

            Texts.NotePassword = "Windows bewahrt das Passwort in der Anmeldeinformationsverwaltung auf.";
            Texts.NoteSent = "Eine Suche sendet den Dateinamen und einen kurzen Datei-Hash.";
            Texts.NoteVideo = "Das Video selbst wird nie gesendet.";
            Texts.ReportLink = "Problem oder fehlende Sprache melden";

            Texts.InstallQuestion = "Find Subtitles für diesen Benutzer installieren?\n\n"
                + "Es fügt Videodateien ein Menü Untertitel hinzu.\n\n"
                + Texts.Credit + ".\nDie MIT-Lizenz wird neben dem Programm gespeichert.";
            Texts.Installed = "Installiert.\n\nRechtsklick auf eine Videodatei, Weitere Optionen anzeigen, Untertitel.";
            Texts.CloseWindows = "Schließen Sie alle Fenster von Find Subtitles und versuchen Sie es erneut.";
            Texts.RemoveQuestion = "Find Subtitles für diesen Benutzer entfernen?";
            Texts.KeepDataQuestion = "Ihre Untertitelsprachen und Ihr gespeichertes Konto"
                + " für eine spätere Installation behalten?\n\nJa behält sie.\nNein löscht sie.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Englisch";
            names["sq"] = "Albanisch";
            names["it"] = "Italienisch";
            names["de"] = "Deutsch";
            names["fr"] = "Französisch";
            names["es"] = "Spanisch";
            names["pt"] = "Portugiesisch";
            names["nl"] = "Niederländisch";
            names["el"] = "Griechisch";
            names["tr"] = "Türkisch";
            names["sr"] = "Serbisch";
            names["hr"] = "Kroatisch";
            names["mk"] = "Mazedonisch";
            names["bg"] = "Bulgarisch";
            names["ro"] = "Rumänisch";
            names["pl"] = "Polnisch";
            names["ru"] = "Russisch";
            names["uk"] = "Ukrainisch";
            names["cs"] = "Tschechisch";
            names["hu"] = "Ungarisch";
            names["sv"] = "Schwedisch";
            names["no"] = "Norwegisch";
            names["da"] = "Dänisch";
            names["fi"] = "Finnisch";
            names["ar"] = "Arabisch";
            names["zh"] = "Chinesisch";
            names["ja"] = "Japanisch";
            names["ko"] = "Koreanisch";
            return names;
        }
    }
}
