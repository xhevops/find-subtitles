using System.Collections.Generic;

namespace FindSubtitles
{
    static class French
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Sous-titres";
            Texts.MenuAll = "Tous";
            Texts.MenuSettings = "Paramètres";
            Texts.MenuUpdate = "Mettre à jour Find Subtitles";

            Texts.FindTitle = "Rechercher des sous-titres";
            Texts.Close = "Fermer";
            Texts.Done = "Terminé.";
            Texts.Searching = "Recherche en cours, cela peut prendre une minute...";
            Texts.RowWaiting = "en attente";
            Texts.RowSearching = "recherche...";
            Texts.RowAlreadyHere = "déjà présent";
            Texts.RowNotACode = "pas un code de langue";
            Texts.RowFailed = "échec";
            Texts.RowDownloaded = "téléchargé";
            Texts.RowNotFound = "introuvable";
            Texts.RowNoKey = "cette version n'a pas de clé OpenSubtitles";
            Texts.RowNoConnection = "pas de connexion à OpenSubtitles.com";
            Texts.RowAnswered = "OpenSubtitles.com a répondu {0}";
            Texts.RowLimit = "limite quotidienne d'OpenSubtitles.com atteinte";

            Texts.AccountRefused = "OpenSubtitles.com n'a pas accepté votre compte."
                + " Vous pouvez le vérifier dans les Paramètres.";
            Texts.NewOnesAt = " De nouveaux à partir de {0}.";
            Texts.AccountUsedUp = "Votre compte OpenSubtitles.com n'a plus de téléchargements aujourd'hui.";
            Texts.AccountLeftOne = "OpenSubtitles.com autorise encore 1 téléchargement aujourd'hui"
                + " avec votre compte.";
            Texts.AccountLeftMany = "OpenSubtitles.com autorise encore {0} téléchargements aujourd'hui"
                + " avec votre compte.";
            Texts.AddressLeftOne = "OpenSubtitles.com autorise encore 1 téléchargement aujourd'hui sans compte.";
            Texts.AddressLeftMany = "OpenSubtitles.com autorise encore {0} téléchargements aujourd'hui sans compte.";
            Texts.AddressUsedUp = "Sans compte, OpenSubtitles.com autorise 5 téléchargements par jour"
                + " et par adresse internet.";
            Texts.AddAccount = "Pour 20 par jour, ajoutez votre compte gratuit OpenSubtitles.com"
                + " dans les Paramètres.";

            Texts.UpdateAvailable = "La version {0} de Find Subtitles est disponible.";
            Texts.Updated = "Find Subtitles est mis à jour vers la version {0}.";
            Texts.UpdateButton = "Mettre à jour";
            Texts.NotNow = "Pas maintenant";
            Texts.SkipVersion = "Ignorer cette version";
            Texts.UpdateHint = "La mise à jour s'installe à la fermeture de cette fenêtre.";
            Texts.UpdateOnClose = "La version {0} sera installée à la fermeture de cette fenêtre.";
            Texts.UpdateFailed = "La mise à jour n'a pas fonctionné : {0}";
            Texts.UpdateDamaged = "le fichier téléchargé n'est pas celui publié";

            Texts.CheckUpdates = "Rechercher des mises à jour";
            Texts.Checking = "Vérification...";
            Texts.UpToDate = "Vous avez la dernière version.";
            Texts.CheckedNow = "Vérifié à l'instant.";
            Texts.CheckedMinute = "Vérifié il y a 1 minute.";
            Texts.CheckedMinutes = "Vérifié il y a {0} minutes.";
            Texts.CheckedHour = "Vérifié il y a environ 1 heure.";
            Texts.CheckedHours = "Vérifié il y a environ {0} heures.";
            Texts.CheckedDay = "Vérifié il y a environ 1 jour.";
            Texts.CheckedDays = "Vérifié il y a environ {0} jours.";
            Texts.CheckFailed = "La vérification n'a pas fonctionné : {0}";
            Texts.NotInstalledCopy = "Cette copie n'est pas installée et ne peut pas se mettre à jour seule.";

            Texts.SettingsTitle = "Paramètres des sous-titres";
            Texts.Intro = "Le menu Sous-titres propose chaque langue cochée.";
            Texts.NoneTicked = "Aucune langue cochée. Le menu Sous-titres ne propose que les Paramètres.";
            Texts.FindLanguage = "Rechercher une langue :";
            Texts.OtherCodes = "Autres codes de langue, séparés par des virgules :";
            Texts.SavedAtOnce = "Les changements de langue sont enregistrés automatiquement.";
            Texts.NotACode = "Pas un code de langue : {0}";
            Texts.SectionLanguages = "Langues des sous-titres";
            Texts.SectionAbout = "À propos de cette application";
            Texts.ProgramLanguage = "Langue du programme :";
            Texts.FollowWindows = "Comme Windows";

            Texts.Limits = "Sans compte, OpenSubtitles.com autorise 5 téléchargements par jour"
                + " et par adresse internet. Avec un compte gratuit 20, avec un compte VIP 1000.";
            Texts.AccountHeading = "Compte OpenSubtitles.com (facultatif)";
            Texts.UserName = "Nom d'utilisateur, pas l'e-mail :";
            Texts.Password = "Mot de passe :";
            Texts.SaveAccount = "Enregistrer";
            Texts.ForgetAccount = "Oublier le compte";
            Texts.AccountSaved = "Le compte {0} est enregistré.";
            Texts.NoAccount = "Aucun compte enregistré.";
            Texts.EnterAccount = "Saisissez le nom d'utilisateur et le mot de passe d'OpenSubtitles.com.";
            Texts.PairRefused = "OpenSubtitles.com a refusé le nom d'utilisateur et le mot de passe.";
            Texts.EmailGiven = "OpenSubtitles.com attend ici le nom d'utilisateur, pas l'e-mail.";
            Texts.NotReached = "OpenSubtitles.com n'a pas pu être joint : {0}";
            Texts.NoKey = "Cette version n'a pas de clé OpenSubtitles.";

            Texts.NotePassword = "Windows conserve le mot de passe dans le Gestionnaire d'identification.";
            Texts.NoteSent = "Une recherche envoie le nom du fichier et une courte empreinte du fichier.";
            Texts.NoteVideo = "La vidéo elle-même n'est jamais envoyée.";
            Texts.ReportLink = "Signaler un problème ou une langue manquante";

            Texts.InstallQuestion = "Installer Find Subtitles pour cet utilisateur ?\n\n"
                + "Il ajoute un menu Sous-titres aux fichiers vidéo.\n\n"
                + Texts.Credit + ".\nLa licence MIT est enregistrée à côté du programme.";
            Texts.Installed = "Installé.\n\nClic droit sur un fichier vidéo, Afficher plus d'options, Sous-titres.";
            Texts.CloseWindows = "Fermez toutes les fenêtres de Find Subtitles et réessayez.";
            Texts.RemoveQuestion = "Supprimer Find Subtitles pour cet utilisateur ?";
            Texts.KeepDataQuestion = "Conserver vos langues de sous-titres et votre compte enregistré"
                + " pour une installation ultérieure ?\n\nOui les conserve.\nNon les supprime.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Anglais";
            names["sq"] = "Albanais";
            names["it"] = "Italien";
            names["de"] = "Allemand";
            names["fr"] = "Français";
            names["es"] = "Espagnol";
            names["pt"] = "Portugais";
            names["nl"] = "Néerlandais";
            names["el"] = "Grec";
            names["tr"] = "Turc";
            names["sr"] = "Serbe";
            names["hr"] = "Croate";
            names["mk"] = "Macédonien";
            names["bg"] = "Bulgare";
            names["ro"] = "Roumain";
            names["pl"] = "Polonais";
            names["ru"] = "Russe";
            names["uk"] = "Ukrainien";
            names["cs"] = "Tchèque";
            names["hu"] = "Hongrois";
            names["sv"] = "Suédois";
            names["no"] = "Norvégien";
            names["da"] = "Danois";
            names["fi"] = "Finnois";
            names["ar"] = "Arabe";
            names["zh"] = "Chinois";
            names["ja"] = "Japonais";
            names["ko"] = "Coréen";
            return names;
        }
    }
}
