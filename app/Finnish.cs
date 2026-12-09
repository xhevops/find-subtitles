using System.Collections.Generic;

namespace FindSubtitles
{
    static class Finnish
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Tekstitykset";
            Texts.MenuAll = "Kaikki";
            Texts.MenuSettings = "Asetukset";
            Texts.MenuUpdate = "Päivitä Find Subtitles";

            Texts.FindTitle = "Etsi tekstityksiä";
            Texts.Close = "Sulje";
            Texts.Done = "Valmis.";
            Texts.Searching = "Haetaan, tämä voi kestää minuutin...";
            Texts.RowWaiting = "odottaa";
            Texts.RowSearching = "haetaan...";
            Texts.RowAlreadyHere = "on jo olemassa";
            Texts.RowNotACode = "ei ole kielikoodi";
            Texts.RowFailed = "epäonnistui";
            Texts.RowDownloaded = "ladattu";
            Texts.RowNotFound = "ei löytynyt";
            Texts.RowNoKey = "tässä versiossa ei ole OpenSubtitles-avainta";
            Texts.RowNoConnection = "ei yhteyttä OpenSubtitles.com-palveluun";
            Texts.RowAnswered = "OpenSubtitles.com vastasi {0}";
            Texts.RowLimit = "OpenSubtitles.com-palvelun päiväraja on täynnä";

            Texts.AccountRefused = "OpenSubtitles.com ei hyväksynyt tiliäsi. Voit tarkistaa sen Asetuksista.";
            Texts.NewOnesAt = " Uusia alkaen {0}.";
            Texts.AccountUsedUp = "OpenSubtitles.com-tililläsi ei ole latauksia jäljellä tänään.";
            Texts.AccountLeftOne = "Tililläsi jäljellä olevat OpenSubtitles.com-lataukset tänään: 1.";
            Texts.AccountLeftMany = "Tililläsi jäljellä olevat OpenSubtitles.com-lataukset tänään: {0}.";
            Texts.AddressLeftOne = "Ilman tiliä jäljellä olevat OpenSubtitles.com-lataukset tänään: 1.";
            Texts.AddressLeftMany = "Ilman tiliä jäljellä olevat OpenSubtitles.com-lataukset tänään: {0}.";
            Texts.AddressUsedUp = "Ilman tiliä OpenSubtitles.com sallii 5 latausta päivässä internetosoitetta"
                + " kohden.";
            Texts.AddAccount = "Saat 20 päivässä lisäämällä ilmaisen OpenSubtitles.com-tilisi Asetuksiin.";

            Texts.UpdateAvailable = "Find Subtitles -ohjelman versio {0} on saatavilla.";
            Texts.Updated = "Find Subtitles on päivitetty versioon {0}.";
            Texts.UpdateButton = "Päivitä";
            Texts.NotNow = "Ei nyt";
            Texts.SkipVersion = "Ohita tämä versio";
            Texts.UpdateHint = "Päivitys asennetaan, kun suljet tämän ikkunan.";
            Texts.UpdateOnClose = "Versio {0} asennetaan, kun suljet tämän ikkunan.";
            Texts.UpdateFailed = "Päivitys ei onnistunut: {0}";
            Texts.UpdateDamaged = "ladattu tiedosto ei ole julkaistu tiedosto";

            Texts.CheckUpdates = "Tarkista päivitykset";
            Texts.Checking = "Tarkistetaan...";
            Texts.UpToDate = "Sinulla on uusin versio.";
            Texts.CheckedNow = "Tarkistettu juuri äsken.";
            Texts.CheckedMinute = "Tarkistettu 1 minuutti sitten.";
            Texts.CheckedMinutes = "Tarkistettu {0} minuuttia sitten.";
            Texts.CheckedHour = "Tarkistettu noin 1 tunti sitten.";
            Texts.CheckedHours = "Tarkistettu noin {0} tuntia sitten.";
            Texts.CheckedDay = "Tarkistettu noin 1 päivä sitten.";
            Texts.CheckedDays = "Tarkistettu noin {0} päivää sitten.";
            Texts.CheckFailed = "Tarkistus ei onnistunut: {0}";
            Texts.NotInstalledCopy = "Tätä kopiota ei ole asennettu, joten se ei voi päivittää itseään.";

            Texts.SettingsTitle = "Tekstitysasetukset";
            Texts.Intro = "Tekstitykset-valikko tarjoaa jokaisen valitun kielen.";
            Texts.NoneTicked = "Yhtään kieltä ei ole valittu. Tekstitykset-valikko tarjoaa vain Asetukset.";
            Texts.FindLanguage = "Etsi kieli:";
            Texts.OtherCodes = "Muut kielikoodit pilkuilla erotettuina:";
            Texts.SavedAtOnce = "Kielimuutokset tallennetaan automaattisesti.";
            Texts.NotACode = "Ei ole kielikoodi: {0}";
            Texts.SectionLanguages = "Tekstityskielet";
            Texts.SectionAbout = "Tietoja sovelluksesta";
            Texts.ProgramLanguage = "Ohjelman kieli:";
            Texts.FollowWindows = "Sama kuin Windows";

            Texts.Limits = "Ilman tiliä OpenSubtitles.com sallii 5 latausta päivässä internetosoitetta kohden."
                + " Ilmaisella tilillä 20, VIP-tilillä 1000.";
            Texts.AccountHeading = "OpenSubtitles.com-tili (valinnainen)";
            Texts.UserName = "Käyttäjätunnus, ei sähköpostiosoite:";
            Texts.Password = "Salasana:";
            Texts.SaveAccount = "Tallenna tili";
            Texts.ForgetAccount = "Unohda tili";
            Texts.AccountSaved = "Tili {0} on tallennettu.";
            Texts.NoAccount = "Tiliä ei ole tallennettu.";
            Texts.EnterAccount = "Anna OpenSubtitles.com-käyttäjätunnuksesi ja salasanasi.";
            Texts.PairRefused = "OpenSubtitles.com hylkäsi tämän käyttäjätunnuksen ja salasanan.";
            Texts.EmailGiven = "OpenSubtitles.com haluaa tähän käyttäjätunnuksen, ei sähköpostiosoitetta.";
            Texts.NotReached = "OpenSubtitles.com-palveluun ei saatu yhteyttä: {0}";
            Texts.NoKey = "Tässä versiossa ei ole OpenSubtitles-avainta.";

            Texts.NotePassword = "Windows säilyttää salasanan Tunnistetietojen hallinnassa.";
            Texts.NoteSent = "Haku lähettää tiedoston nimen ja lyhyen tiivisteen tiedostosta.";
            Texts.NoteVideo = "Itse videota ei koskaan lähetetä.";
            Texts.ReportLink = "Ilmoita ongelmasta tai puuttuvasta kielestä";

            Texts.InstallQuestion = "Asennetaanko Find Subtitles tälle käyttäjälle?\n\nSe lisää videotiedostoihin"
                + " Tekstitykset-valikon.\n\n" + Texts.Credit + ".\nMIT-lisenssi tallennetaan ohjelman viereen.";
            Texts.Installed = "Asennettu.\n\nNapsauta videotiedostoa hiiren kakkospainikkeella, Näytä lisää"
                + " vaihtoehtoja, Tekstitykset.";
            Texts.CloseWindows = "Sulje kaikki Find Subtitles -ikkunat ja yritä uudelleen.";
            Texts.RemoveQuestion = "Poistetaanko Find Subtitles tältä käyttäjältä?";
            Texts.KeepDataQuestion = "Säilytetäänkö tekstityskielesi ja tallennettu tilisi myöhempää asennusta"
                + " varten?\n\nKyllä säilyttää ne.\nEi poistaa ne.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Englanti";
            names["sq"] = "Albania";
            names["it"] = "Italia";
            names["de"] = "Saksa";
            names["fr"] = "Ranska";
            names["es"] = "Espanja";
            names["pt"] = "Portugali";
            names["nl"] = "Hollanti";
            names["el"] = "Kreikka";
            names["tr"] = "Turkki";
            names["sr"] = "Serbia";
            names["hr"] = "Kroatia";
            names["mk"] = "Makedonia";
            names["bg"] = "Bulgaria";
            names["ro"] = "Romania";
            names["pl"] = "Puola";
            names["ru"] = "Venäjä";
            names["uk"] = "Ukraina";
            names["cs"] = "Tšekki";
            names["hu"] = "Unkari";
            names["sv"] = "Ruotsi";
            names["no"] = "Norja";
            names["da"] = "Tanska";
            names["fi"] = "Suomi";
            names["ar"] = "Arabia";
            names["zh"] = "Kiina";
            names["ja"] = "Japani";
            names["ko"] = "Korea";
            return names;
        }
    }
}
