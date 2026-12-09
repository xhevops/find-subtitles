using System.Collections.Generic;

namespace FindSubtitles
{
    static class Catalan
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Subtítols";
            Texts.MenuAll = "Tots";
            Texts.MenuSettings = "Configuració";
            Texts.MenuUpdate = "Actualitza Find Subtitles";

            Texts.FindTitle = "Cerca subtítols";
            Texts.Close = "Tanca";
            Texts.Done = "Fet.";
            Texts.Searching = "S'està cercant, pot trigar un minut...";
            Texts.RowWaiting = "en espera";
            Texts.RowSearching = "cercant...";
            Texts.RowAlreadyHere = "ja existeix";
            Texts.RowNotACode = "no és un codi d'idioma";
            Texts.RowFailed = "ha fallat";
            Texts.RowDownloaded = "baixat";
            Texts.RowNotFound = "no trobat";
            Texts.RowNoKey = "aquesta versió no té clau d'OpenSubtitles";
            Texts.RowNoConnection = "sense connexió amb OpenSubtitles.com";
            Texts.RowAnswered = "OpenSubtitles.com ha respost {0}";
            Texts.RowLimit = "s'ha arribat al límit diari d'OpenSubtitles.com";

            Texts.AccountRefused = "OpenSubtitles.com no ha acceptat el vostre compte. El podeu comprovar a"
                + " Configuració.";
            Texts.NewOnesAt = " Nous a partir de {0}.";
            Texts.AccountUsedUp = "El vostre compte d'OpenSubtitles.com no té més baixades avui.";
            Texts.AccountLeftOne = "OpenSubtitles.com permet 1 baixada més avui amb el vostre compte.";
            Texts.AccountLeftMany = "OpenSubtitles.com permet {0} baixades més avui amb el vostre compte.";
            Texts.AddressLeftOne = "OpenSubtitles.com permet 1 baixada més avui sense compte.";
            Texts.AddressLeftMany = "OpenSubtitles.com permet {0} baixades més avui sense compte.";
            Texts.AddressUsedUp = "Sense compte, OpenSubtitles.com permet 5 baixades al dia per adreça d'internet.";
            Texts.AddAccount = "Per a 20 al dia, afegiu el vostre compte gratuït d'OpenSubtitles.com a Configuració.";

            Texts.UpdateAvailable = "La versió {0} de Find Subtitles està disponible.";
            Texts.Updated = "Find Subtitles s'ha actualitzat a la versió {0}.";
            Texts.UpdateButton = "Actualitza";
            Texts.NotNow = "Ara no";
            Texts.SkipVersion = "Omet aquesta versió";
            Texts.UpdateHint = "L'actualització s'instal·la quan tanqueu aquesta finestra.";
            Texts.UpdateOnClose = "La versió {0} s'instal·larà quan tanqueu aquesta finestra.";
            Texts.UpdateFailed = "L'actualització no ha funcionat: {0}";
            Texts.UpdateDamaged = "el fitxer baixat no és el publicat";

            Texts.CheckUpdates = "Cerca actualitzacions";
            Texts.Checking = "S'està comprovant...";
            Texts.UpToDate = "Teniu la versió més recent.";
            Texts.CheckedNow = "Comprovat ara mateix.";
            Texts.CheckedMinute = "Comprovat fa 1 minut.";
            Texts.CheckedMinutes = "Comprovat fa {0} minuts.";
            Texts.CheckedHour = "Comprovat fa aproximadament 1 hora.";
            Texts.CheckedHours = "Comprovat fa aproximadament {0} hores.";
            Texts.CheckedDay = "Comprovat fa aproximadament 1 dia.";
            Texts.CheckedDays = "Comprovat fa aproximadament {0} dies.";
            Texts.CheckFailed = "La comprovació no ha funcionat: {0}";
            Texts.NotInstalledCopy = "Aquesta còpia no està instal·lada i no es pot actualitzar sola.";

            Texts.SettingsTitle = "Configuració dels subtítols";
            Texts.Intro = "El menú Subtítols ofereix cada idioma marcat.";
            Texts.NoneTicked = "Cap idioma marcat. El menú Subtítols només ofereix Configuració.";
            Texts.FindLanguage = "Cerca un idioma:";
            Texts.OtherCodes = "Altres codis d'idioma, separats per comes:";
            Texts.SavedAtOnce = "Els canvis d'idioma es desen automàticament.";
            Texts.NotACode = "No és un codi d'idioma: {0}";
            Texts.SectionLanguages = "Idiomes dels subtítols";
            Texts.SectionAbout = "Quant a aquesta aplicació";
            Texts.ProgramLanguage = "Idioma del programa:";
            Texts.FollowWindows = "Igual que el Windows";

            Texts.Limits = "Sense compte, OpenSubtitles.com permet 5 baixades al dia per adreça d'internet. Amb"
                + " un compte gratuït 20, amb un compte VIP 1000.";
            Texts.AccountHeading = "Compte d'OpenSubtitles.com (opcional)";
            Texts.UserName = "Nom d'usuari, no el correu:";
            Texts.Password = "Contrasenya:";
            Texts.SaveAccount = "Desa el compte";
            Texts.ForgetAccount = "Oblida el compte";
            Texts.AccountSaved = "El compte {0} està desat.";
            Texts.NoAccount = "Cap compte desat.";
            Texts.EnterAccount = "Introduïu el nom d'usuari i la contrasenya d'OpenSubtitles.com.";
            Texts.PairRefused = "OpenSubtitles.com ha rebutjat aquest nom d'usuari i contrasenya.";
            Texts.EmailGiven = "OpenSubtitles.com vol aquí el nom d'usuari, no l'adreça electrònica.";
            Texts.NotReached = "No s'ha pogut contactar amb OpenSubtitles.com: {0}";
            Texts.NoKey = "Aquesta versió no té clau d'OpenSubtitles.";

            Texts.NotePassword = "El Windows desa la contrasenya al Gestor de credencials.";
            Texts.NoteSent = "Una cerca envia el nom del fitxer i un hash curt del fitxer.";
            Texts.NoteVideo = "El vídeo en si no s'envia mai.";
            Texts.ReportLink = "Informeu d'un problema o d'un idioma que falta";

            Texts.InstallQuestion = "Voleu instal·lar Find Subtitles per a aquest usuari?\n\nAfegeix un menú"
                + " Subtítols als fitxers de vídeo.\n\n" + Texts.Credit + ".\nLa llicència MIT es desa al costat del"
                + " programa.";
            Texts.Installed = "Instal·lat.\n\nFeu clic amb el botó dret en un fitxer de vídeo, Mostra més opcions,"
                + " Subtítols.";
            Texts.CloseWindows = "Tanqueu totes les finestres de Find Subtitles i torneu-ho a provar.";
            Texts.RemoveQuestion = "Voleu suprimir Find Subtitles d'aquest usuari?";
            Texts.KeepDataQuestion = "Voleu conservar els idiomes dels subtítols i el compte desat per a una"
                + " instal·lació posterior?\n\nSí els conserva.\nNo els suprimeix.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Anglès";
            names["sq"] = "Albanès";
            names["it"] = "Italià";
            names["de"] = "Alemany";
            names["fr"] = "Francès";
            names["es"] = "Espanyol";
            names["pt"] = "Portuguès";
            names["nl"] = "Neerlandès";
            names["el"] = "Grec";
            names["tr"] = "Turc";
            names["sr"] = "Serbi";
            names["hr"] = "Croat";
            names["mk"] = "Macedoni";
            names["bg"] = "Búlgar";
            names["ro"] = "Romanès";
            names["pl"] = "Polonès";
            names["ru"] = "Rus";
            names["uk"] = "Ucraïnès";
            names["cs"] = "Txec";
            names["hu"] = "Hongarès";
            names["sv"] = "Suec";
            names["no"] = "Noruec";
            names["da"] = "Danès";
            names["fi"] = "Finès";
            names["ar"] = "Àrab";
            names["zh"] = "Xinès";
            names["ja"] = "Japonès";
            names["ko"] = "Coreà";
            return names;
        }
    }
}
