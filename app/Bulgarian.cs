using System.Collections.Generic;

namespace FindSubtitles
{
    static class Bulgarian
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Субтитри";
            Texts.MenuAll = "Всички";
            Texts.MenuSettings = "Настройки";
            Texts.MenuUpdate = "Актуализиране на Find Subtitles";

            Texts.FindTitle = "Търсене на субтитри";
            Texts.Close = "Затвори";
            Texts.Done = "Готово.";
            Texts.Searching = "Търсене, може да отнеме минута...";
            Texts.RowWaiting = "изчаква";
            Texts.RowSearching = "търсене...";
            Texts.RowAlreadyHere = "вече е налице";
            Texts.RowNotACode = "не е езиков код";
            Texts.RowFailed = "неуспешно";
            Texts.RowDownloaded = "изтеглено";
            Texts.RowNotFound = "не е намерено";
            Texts.RowNoKey = "тази версия няма ключ за OpenSubtitles";
            Texts.RowNoConnection = "няма връзка с OpenSubtitles.com";
            Texts.RowAnswered = "OpenSubtitles.com отговори {0}";
            Texts.RowLimit = "достигнат е дневният лимит на OpenSubtitles.com";

            Texts.AccountRefused = "OpenSubtitles.com не прие вашия акаунт. Можете да го проверите в Настройки.";
            Texts.NewOnesAt = " Нови от {0}.";
            Texts.AccountUsedUp = "Вашият акаунт в OpenSubtitles.com няма повече изтегляния за днес.";
            Texts.AccountLeftOne = "Оставащи изтегляния за днес с вашия акаунт в OpenSubtitles.com: 1.";
            Texts.AccountLeftMany = "Оставащи изтегляния за днес с вашия акаунт в OpenSubtitles.com: {0}.";
            Texts.AddressLeftOne = "Оставащи изтегляния за днес без акаунт в OpenSubtitles.com: 1.";
            Texts.AddressLeftMany = "Оставащи изтегляния за днес без акаунт в OpenSubtitles.com: {0}.";
            Texts.AddressUsedUp = "Без акаунт OpenSubtitles.com разрешава 5 изтегляния на ден за един интернет"
                + " адрес.";
            Texts.AddAccount = "За 20 на ден добавете безплатния си акаунт в OpenSubtitles.com в Настройки.";

            Texts.UpdateAvailable = "Налична е версия {0} на Find Subtitles.";
            Texts.Updated = "Find Subtitles е актуализиран до версия {0}.";
            Texts.UpdateButton = "Актуализирай";
            Texts.NotNow = "Не сега";
            Texts.SkipVersion = "Пропусни тази версия";
            Texts.UpdateHint = "Актуализацията се инсталира, когато затворите този прозорец.";
            Texts.UpdateOnClose = "Версия {0} ще бъде инсталирана, когато затворите този прозорец.";
            Texts.UpdateFailed = "Актуализацията не успя: {0}";
            Texts.UpdateDamaged = "изтегленият файл не е публикуваният";

            Texts.CheckUpdates = "Провери за актуализации";
            Texts.Checking = "Проверка...";
            Texts.UpToDate = "Имате най-новата версия.";
            Texts.CheckedNow = "Проверено току-що.";
            Texts.CheckedMinute = "Проверено преди 1 мин.";
            Texts.CheckedMinutes = "Проверено преди {0} мин.";
            Texts.CheckedHour = "Проверено преди около 1 ч.";
            Texts.CheckedHours = "Проверено преди около {0} ч.";
            Texts.CheckedDay = "Проверено преди около 1 ден.";
            Texts.CheckedDays = "Проверено преди около {0} дни.";
            Texts.CheckFailed = "Проверката не успя: {0}";
            Texts.NotInstalledCopy = "Това копие не е инсталирано и не може да се актуализира само.";

            Texts.SettingsTitle = "Настройки на субтитрите";
            Texts.Intro = "Менюто Субтитри предлага всеки отметнат език.";
            Texts.NoneTicked = "Няма отметнат език. Менюто Субтитри предлага само Настройки.";
            Texts.FindLanguage = "Намери език:";
            Texts.OtherCodes = "Други езикови кодове, разделени със запетаи:";
            Texts.SavedAtOnce = "Промените в езиците се запазват автоматично.";
            Texts.NotACode = "Не е езиков код: {0}";
            Texts.SectionLanguages = "Езици на субтитрите";
            Texts.SectionAbout = "За това приложение";
            Texts.ProgramLanguage = "Език на програмата:";
            Texts.FollowWindows = "Като Windows";

            Texts.Limits = "Без акаунт OpenSubtitles.com разрешава 5 изтегляния на ден за един интернет адрес. С"
                + " безплатен акаунт 20, с VIP акаунт 1000.";
            Texts.AccountHeading = "Акаунт в OpenSubtitles.com (по избор)";
            Texts.UserName = "Потребителско име, не имейл:";
            Texts.Password = "Парола:";
            Texts.SaveAccount = "Запази акаунта";
            Texts.ForgetAccount = "Забрави акаунта";
            Texts.AccountSaved = "Акаунтът {0} е запазен.";
            Texts.NoAccount = "Няма запазен акаунт.";
            Texts.EnterAccount = "Въведете потребителското име и паролата си за OpenSubtitles.com.";
            Texts.PairRefused = "OpenSubtitles.com отхвърли това потребителско име и парола.";
            Texts.EmailGiven = "OpenSubtitles.com иска тук потребителското име, а не имейл адреса.";
            Texts.NotReached = "Няма връзка с OpenSubtitles.com: {0}";
            Texts.NoKey = "Тази версия няма ключ за OpenSubtitles.";

            Texts.NotePassword = "Windows пази паролата в Диспечера на идентификационни данни.";
            Texts.NoteSent = "Търсенето изпраща името на файла и кратък хеш на файла.";
            Texts.NoteVideo = "Самото видео никога не се изпраща.";
            Texts.ReportLink = "Съобщете за проблем или липсващ език";

            Texts.InstallQuestion = "Да се инсталира ли Find Subtitles за този потребител?\n\nДобавя меню Субтитри"
                + " към видео файловете.\n\n" + Texts.Credit + ".\nЛицензът MIT се запазва до програмата.";
            Texts.Installed = "Инсталирано.\n\nЩракнете с десния бутон върху видео файл, Показване на още опции,"
                + " Субтитри.";
            Texts.CloseWindows = "Затворете всички прозорци на Find Subtitles и опитайте отново.";
            Texts.RemoveQuestion = "Да се премахне ли Find Subtitles за този потребител?";
            Texts.KeepDataQuestion = "Да се запазят ли езиците на субтитрите и запазеният акаунт за бъдещо"
                + " инсталиране?\n\nДа ги запазва.\nНе ги изтрива.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Английски";
            names["sq"] = "Албански";
            names["it"] = "Италиански";
            names["de"] = "Немски";
            names["fr"] = "Френски";
            names["es"] = "Испански";
            names["pt"] = "Португалски";
            names["nl"] = "Нидерландски";
            names["el"] = "Гръцки";
            names["tr"] = "Турски";
            names["sr"] = "Сръбски";
            names["hr"] = "Хърватски";
            names["mk"] = "Македонски";
            names["bg"] = "Български";
            names["ro"] = "Румънски";
            names["pl"] = "Полски";
            names["ru"] = "Руски";
            names["uk"] = "Украински";
            names["cs"] = "Чешки";
            names["hu"] = "Унгарски";
            names["sv"] = "Шведски";
            names["no"] = "Норвежки";
            names["da"] = "Датски";
            names["fi"] = "Фински";
            names["ar"] = "Арабски";
            names["zh"] = "Китайски";
            names["ja"] = "Японски";
            names["ko"] = "Корейски";
            return names;
        }
    }
}
