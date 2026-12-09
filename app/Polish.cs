using System.Collections.Generic;

namespace FindSubtitles
{
    static class Polish
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Napisy";
            Texts.MenuAll = "Wszystkie";
            Texts.MenuSettings = "Ustawienia";
            Texts.MenuUpdate = "Zaktualizuj Find Subtitles";

            Texts.FindTitle = "Szukaj napisów";
            Texts.Close = "Zamknij";
            Texts.Done = "Gotowe.";
            Texts.Searching = "Trwa wyszukiwanie, może to potrwać minutę...";
            Texts.RowWaiting = "oczekuje";
            Texts.RowSearching = "szukanie...";
            Texts.RowAlreadyHere = "już jest";
            Texts.RowNotACode = "to nie jest kod języka";
            Texts.RowFailed = "niepowodzenie";
            Texts.RowDownloaded = "pobrano";
            Texts.RowNotFound = "nie znaleziono";
            Texts.RowNoKey = "ta wersja nie ma klucza OpenSubtitles";
            Texts.RowNoConnection = "brak połączenia z OpenSubtitles.com";
            Texts.RowAnswered = "OpenSubtitles.com odpowiedział {0}";
            Texts.RowLimit = "osiągnięto dzienny limit OpenSubtitles.com";

            Texts.AccountRefused = "OpenSubtitles.com nie przyjął Twojego konta. Możesz je sprawdzić w Ustawieniach.";
            Texts.NewOnesAt = " Nowe od {0}.";
            Texts.AccountUsedUp = "Twoje konto OpenSubtitles.com nie ma już dziś pobrań.";
            Texts.AccountLeftOne = "Pozostałe dziś pobrania na Twoim koncie OpenSubtitles.com: 1.";
            Texts.AccountLeftMany = "Pozostałe dziś pobrania na Twoim koncie OpenSubtitles.com: {0}.";
            Texts.AddressLeftOne = "Pozostałe dziś pobrania bez konta OpenSubtitles.com: 1.";
            Texts.AddressLeftMany = "Pozostałe dziś pobrania bez konta OpenSubtitles.com: {0}.";
            Texts.AddressUsedUp = "Bez konta OpenSubtitles.com pozwala na 5 pobrań dziennie na adres internetowy.";
            Texts.AddAccount = "Aby mieć 20 dziennie, dodaj swoje darmowe konto OpenSubtitles.com w Ustawieniach.";

            Texts.UpdateAvailable = "Dostępna jest wersja {0} programu Find Subtitles.";
            Texts.Updated = "Find Subtitles zaktualizowano do wersji {0}.";
            Texts.UpdateButton = "Aktualizuj";
            Texts.NotNow = "Nie teraz";
            Texts.SkipVersion = "Pomiń tę wersję";
            Texts.UpdateHint = "Aktualizacja zainstaluje się po zamknięciu tego okna.";
            Texts.UpdateOnClose = "Wersja {0} zostanie zainstalowana po zamknięciu tego okna.";
            Texts.UpdateFailed = "Aktualizacja się nie powiodła: {0}";
            Texts.UpdateDamaged = "pobrany plik nie jest plikiem opublikowanym";

            Texts.CheckUpdates = "Sprawdź aktualizacje";
            Texts.Checking = "Sprawdzanie...";
            Texts.UpToDate = "Masz najnowszą wersję.";
            Texts.CheckedNow = "Sprawdzono przed chwilą.";
            Texts.CheckedMinute = "Sprawdzono 1 min temu.";
            Texts.CheckedMinutes = "Sprawdzono {0} min temu.";
            Texts.CheckedHour = "Sprawdzono około 1 godz. temu.";
            Texts.CheckedHours = "Sprawdzono około {0} godz. temu.";
            Texts.CheckedDay = "Sprawdzono około 1 dzień temu.";
            Texts.CheckedDays = "Sprawdzono około {0} dni temu.";
            Texts.CheckFailed = "Sprawdzanie się nie powiodło: {0}";
            Texts.NotInstalledCopy = "Ta kopia nie jest zainstalowana i nie może się sama zaktualizować.";

            Texts.SettingsTitle = "Ustawienia napisów";
            Texts.Intro = "Menu Napisy oferuje każdy zaznaczony język.";
            Texts.NoneTicked = "Nie zaznaczono żadnego języka. Menu Napisy oferuje tylko Ustawienia.";
            Texts.FindLanguage = "Znajdź język:";
            Texts.OtherCodes = "Inne kody języków, oddzielone przecinkami:";
            Texts.SavedAtOnce = "Zmiany języków są zapisywane automatycznie.";
            Texts.NotACode = "To nie jest kod języka: {0}";
            Texts.SectionLanguages = "Języki napisów";
            Texts.SectionAbout = "O tej aplikacji";
            Texts.ProgramLanguage = "Język programu:";
            Texts.FollowWindows = "Taki jak w Windows";

            Texts.Limits = "Bez konta OpenSubtitles.com pozwala na 5 pobrań dziennie na adres internetowy. Z"
                + " darmowym kontem 20, z kontem VIP 1000.";
            Texts.AccountHeading = "Konto OpenSubtitles.com (opcjonalne)";
            Texts.UserName = "Nazwa użytkownika, nie e-mail:";
            Texts.Password = "Hasło:";
            Texts.SaveAccount = "Zapisz konto";
            Texts.ForgetAccount = "Zapomnij konto";
            Texts.AccountSaved = "Konto {0} jest zapisane.";
            Texts.NoAccount = "Nie zapisano konta.";
            Texts.EnterAccount = "Wpisz nazwę użytkownika i hasło do OpenSubtitles.com.";
            Texts.PairRefused = "OpenSubtitles.com odrzucił tę nazwę użytkownika i hasło.";
            Texts.EmailGiven = "OpenSubtitles.com oczekuje tu nazwy użytkownika, a nie adresu e-mail.";
            Texts.NotReached = "Nie udało się połączyć z OpenSubtitles.com: {0}";
            Texts.NoKey = "Ta wersja nie ma klucza OpenSubtitles.";

            Texts.NotePassword = "Windows przechowuje hasło w Menedżerze poświadczeń.";
            Texts.NoteSent = "Wyszukiwanie wysyła nazwę pliku i krótki skrót pliku.";
            Texts.NoteVideo = "Sam film nigdy nie jest wysyłany.";
            Texts.ReportLink = "Zgłoś problem lub brakujący język";

            Texts.InstallQuestion = "Zainstalować Find Subtitles dla tego użytkownika?\n\nDodaje menu Napisy do"
                + " plików wideo.\n\n" + Texts.Credit + ".\nLicencja MIT jest zapisywana obok programu.";
            Texts.Installed = "Zainstalowano.\n\nKliknij plik wideo prawym przyciskiem, Pokaż więcej opcji, Napisy.";
            Texts.CloseWindows = "Zamknij wszystkie okna Find Subtitles i spróbuj ponownie.";
            Texts.RemoveQuestion = "Usunąć Find Subtitles dla tego użytkownika?";
            Texts.KeepDataQuestion = "Zachować języki napisów i zapisane konto na potrzeby późniejszej"
                + " instalacji?\n\nTak je zachowuje.\nNie je usuwa.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Angielski";
            names["sq"] = "Albański";
            names["it"] = "Włoski";
            names["de"] = "Niemiecki";
            names["fr"] = "Francuski";
            names["es"] = "Hiszpański";
            names["pt"] = "Portugalski";
            names["nl"] = "Niderlandzki";
            names["el"] = "Grecki";
            names["tr"] = "Turecki";
            names["sr"] = "Serbski";
            names["hr"] = "Chorwacki";
            names["mk"] = "Macedoński";
            names["bg"] = "Bułgarski";
            names["ro"] = "Rumuński";
            names["pl"] = "Polski";
            names["ru"] = "Rosyjski";
            names["uk"] = "Ukraiński";
            names["cs"] = "Czeski";
            names["hu"] = "Węgierski";
            names["sv"] = "Szwedzki";
            names["no"] = "Norweski";
            names["da"] = "Duński";
            names["fi"] = "Fiński";
            names["ar"] = "Arabski";
            names["zh"] = "Chiński";
            names["ja"] = "Japoński";
            names["ko"] = "Koreański";
            return names;
        }
    }
}
