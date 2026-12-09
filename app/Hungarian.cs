using System.Collections.Generic;

namespace FindSubtitles
{
    static class Hungarian
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Feliratok";
            Texts.MenuAll = "Mind";
            Texts.MenuSettings = "Beállítások";
            Texts.MenuUpdate = "Find Subtitles frissítése";

            Texts.FindTitle = "Feliratok keresése";
            Texts.Close = "Bezárás";
            Texts.Done = "Kész.";
            Texts.Searching = "Keresés, ez egy percig is eltarthat...";
            Texts.RowWaiting = "várakozik";
            Texts.RowSearching = "keresés...";
            Texts.RowAlreadyHere = "már megvan";
            Texts.RowNotACode = "nem nyelvkód";
            Texts.RowFailed = "sikertelen";
            Texts.RowDownloaded = "letöltve";
            Texts.RowNotFound = "nem található";
            Texts.RowNoKey = "ebben a verzióban nincs OpenSubtitles-kulcs";
            Texts.RowNoConnection = "nincs kapcsolat az OpenSubtitles.com oldallal";
            Texts.RowAnswered = "az OpenSubtitles.com válasza: {0}";
            Texts.RowLimit = "elérte az OpenSubtitles.com napi korlátját";

            Texts.AccountRefused = "Az OpenSubtitles.com nem fogadta el a fiókját. A Beállításokban ellenőrizheti.";
            Texts.NewOnesAt = " Újak ettől: {0}.";
            Texts.AccountUsedUp = "OpenSubtitles.com-fiókjának ma nincs több letöltése.";
            Texts.AccountLeftOne = "Ma még hátralévő letöltések az OpenSubtitles.com-fiókjával: 1.";
            Texts.AccountLeftMany = "Ma még hátralévő letöltések az OpenSubtitles.com-fiókjával: {0}.";
            Texts.AddressLeftOne = "Ma még hátralévő letöltések OpenSubtitles.com-fiók nélkül: 1.";
            Texts.AddressLeftMany = "Ma még hátralévő letöltések OpenSubtitles.com-fiók nélkül: {0}.";
            Texts.AddressUsedUp = "Fiók nélkül az OpenSubtitles.com internetcímenként napi 5 letöltést engedélyez.";
            Texts.AddAccount = "Napi 20-hoz adja meg ingyenes OpenSubtitles.com-fiókját a Beállításokban.";

            Texts.UpdateAvailable = "Elérhető a Find Subtitles {0} verziója.";
            Texts.Updated = "A Find Subtitles frissült a(z) {0} verzióra.";
            Texts.UpdateButton = "Frissítés";
            Texts.NotNow = "Most nem";
            Texts.SkipVersion = "Verzió kihagyása";
            Texts.UpdateHint = "A frissítés az ablak bezárásakor települ.";
            Texts.UpdateOnClose = "A(z) {0} verzió az ablak bezárásakor települ.";
            Texts.UpdateFailed = "A frissítés nem sikerült: {0}";
            Texts.UpdateDamaged = "a letöltött fájl nem a közzétett fájl";

            Texts.CheckUpdates = "Frissítések keresése";
            Texts.Checking = "Ellenőrzés...";
            Texts.UpToDate = "Önnek a legújabb verziója van.";
            Texts.CheckedNow = "Épp most ellenőrizve.";
            Texts.CheckedMinute = "1 perce ellenőrizve.";
            Texts.CheckedMinutes = "{0} perce ellenőrizve.";
            Texts.CheckedHour = "Körülbelül 1 órája ellenőrizve.";
            Texts.CheckedHours = "Körülbelül {0} órája ellenőrizve.";
            Texts.CheckedDay = "Körülbelül 1 napja ellenőrizve.";
            Texts.CheckedDays = "Körülbelül {0} napja ellenőrizve.";
            Texts.CheckFailed = "Az ellenőrzés nem sikerült: {0}";
            Texts.NotInstalledCopy = "Ez a példány nincs telepítve, ezért nem tudja frissíteni magát.";

            Texts.SettingsTitle = "Feliratbeállítások";
            Texts.Intro = "A Feliratok menü minden bejelölt nyelvet felkínál.";
            Texts.NoneTicked = "Nincs bejelölt nyelv. A Feliratok menü csak a Beállításokat kínálja.";
            Texts.FindLanguage = "Nyelv keresése:";
            Texts.OtherCodes = "További nyelvkódok, vesszővel elválasztva:";
            Texts.SavedAtOnce = "A nyelvek módosításai automatikusan mentődnek.";
            Texts.NotACode = "Nem nyelvkód: {0}";
            Texts.SectionLanguages = "Feliratnyelvek";
            Texts.SectionAbout = "Az alkalmazásról";
            Texts.ProgramLanguage = "A program nyelve:";
            Texts.FollowWindows = "Mint a Windows";

            Texts.Limits = "Fiók nélkül az OpenSubtitles.com internetcímenként napi 5 letöltést engedélyez."
                + " Ingyenes fiókkal 20-at, VIP-fiókkal 1000-et.";
            Texts.AccountHeading = "OpenSubtitles.com-fiók (nem kötelező)";
            Texts.UserName = "Felhasználónév, nem az e-mail:";
            Texts.Password = "Jelszó:";
            Texts.SaveAccount = "Fiók mentése";
            Texts.ForgetAccount = "Fiók törlése";
            Texts.AccountSaved = "A(z) {0} fiók mentve.";
            Texts.NoAccount = "Nincs mentett fiók.";
            Texts.EnterAccount = "Adja meg OpenSubtitles.com-felhasználónevét és jelszavát.";
            Texts.PairRefused = "Az OpenSubtitles.com elutasította ezt a felhasználónevet és jelszót.";
            Texts.EmailGiven = "Az OpenSubtitles.com itt a felhasználónevet kéri, nem az e-mail-címet.";
            Texts.NotReached = "Az OpenSubtitles.com nem volt elérhető: {0}";
            Texts.NoKey = "Ebben a verzióban nincs OpenSubtitles-kulcs.";

            Texts.NotePassword = "A Windows a jelszót a Hitelesítőadat-kezelőben tárolja.";
            Texts.NoteSent = "A keresés a fájl nevét és a fájl egy rövid kivonatát küldi el.";
            Texts.NoteVideo = "Maga a videó soha nem kerül elküldésre.";
            Texts.ReportLink = "Hiba vagy hiányzó nyelv bejelentése";

            Texts.InstallQuestion = "Telepíti a Find Subtitles programot ennek a felhasználónak?\n\nFeliratok menüt"
                + " ad a videofájlokhoz.\n\n" + Texts.Credit + ".\nAz MIT-licenc a program mellé kerül.";
            Texts.Installed = "Telepítve.\n\nKattintson jobb gombbal egy videofájlra, További lehetőségek"
                + " megjelenítése, Feliratok.";
            Texts.CloseWindows = "Zárja be a Find Subtitles összes ablakát, majd próbálja újra.";
            Texts.RemoveQuestion = "Eltávolítja a Find Subtitles programot ennél a felhasználónál?";
            Texts.KeepDataQuestion = "Megtartja a feliratnyelveket és a mentett fiókot egy későbbi"
                + " telepítéshez?\n\nAz Igen megtartja.\nA Nem törli.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Angol";
            names["sq"] = "Albán";
            names["it"] = "Olasz";
            names["de"] = "Német";
            names["fr"] = "Francia";
            names["es"] = "Spanyol";
            names["pt"] = "Portugál";
            names["nl"] = "Holland";
            names["el"] = "Görög";
            names["tr"] = "Török";
            names["sr"] = "Szerb";
            names["hr"] = "Horvát";
            names["mk"] = "Macedón";
            names["bg"] = "Bolgár";
            names["ro"] = "Román";
            names["pl"] = "Lengyel";
            names["ru"] = "Orosz";
            names["uk"] = "Ukrán";
            names["cs"] = "Cseh";
            names["hu"] = "Magyar";
            names["sv"] = "Svéd";
            names["no"] = "Norvég";
            names["da"] = "Dán";
            names["fi"] = "Finn";
            names["ar"] = "Arab";
            names["zh"] = "Kínai";
            names["ja"] = "Japán";
            names["ko"] = "Koreai";
            return names;
        }
    }
}
