using System.Collections.Generic;

namespace FindSubtitles
{
    static class Spanish
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Subtítulos";
            Texts.MenuAll = "Todos";
            Texts.MenuSettings = "Configuración";
            Texts.MenuUpdate = "Actualizar Find Subtitles";

            Texts.FindTitle = "Buscar subtítulos";
            Texts.Close = "Cerrar";
            Texts.Done = "Listo.";
            Texts.Searching = "Buscando, puede tardar un minuto...";
            Texts.RowWaiting = "en espera";
            Texts.RowSearching = "buscando...";
            Texts.RowAlreadyHere = "ya existe";
            Texts.RowNotACode = "no es un código de idioma";
            Texts.RowFailed = "ha fallado";
            Texts.RowDownloaded = "descargado";
            Texts.RowNotFound = "no encontrado";
            Texts.RowNoKey = "esta versión no tiene clave de OpenSubtitles";
            Texts.RowNoConnection = "sin conexión con OpenSubtitles.com";
            Texts.RowAnswered = "OpenSubtitles.com respondió {0}";
            Texts.RowLimit = "límite diario de OpenSubtitles.com alcanzado";

            Texts.AccountRefused = "OpenSubtitles.com no aceptó su cuenta."
                + " Puede revisarla en Configuración.";
            Texts.NewOnesAt = " Nuevas a partir de las {0}.";
            Texts.AccountUsedUp = "Su cuenta de OpenSubtitles.com no tiene más descargas hoy.";
            Texts.AccountLeftOne = "OpenSubtitles.com permite hoy 1 descarga más con su cuenta.";
            Texts.AccountLeftMany = "OpenSubtitles.com permite hoy {0} descargas más con su cuenta.";
            Texts.AddressLeftOne = "OpenSubtitles.com permite hoy 1 descarga más sin cuenta.";
            Texts.AddressLeftMany = "OpenSubtitles.com permite hoy {0} descargas más sin cuenta.";
            Texts.AddressUsedUp = "Sin cuenta, OpenSubtitles.com permite 5 descargas al día"
                + " por dirección de internet.";
            Texts.AddAccount = "Para 20 al día, añada su cuenta gratuita de OpenSubtitles.com"
                + " en Configuración.";

            Texts.UpdateAvailable = "La versión {0} de Find Subtitles está disponible.";
            Texts.Updated = "Find Subtitles se ha actualizado a la versión {0}.";
            Texts.UpdateButton = "Actualizar";
            Texts.NotNow = "Ahora no";
            Texts.SkipVersion = "Omitir esta versión";
            Texts.UpdateHint = "La actualización se instala al cerrar esta ventana.";
            Texts.UpdateOnClose = "La versión {0} se instalará al cerrar esta ventana.";
            Texts.UpdateFailed = "La actualización no funcionó: {0}";
            Texts.UpdateDamaged = "el archivo descargado no es el publicado";

            Texts.CheckUpdates = "Buscar actualizaciones";
            Texts.Checking = "Comprobando...";
            Texts.UpToDate = "Tiene la versión más reciente.";
            Texts.CheckedNow = "Comprobado ahora mismo.";
            Texts.CheckedMinute = "Comprobado hace 1 minuto.";
            Texts.CheckedMinutes = "Comprobado hace {0} minutos.";
            Texts.CheckedHour = "Comprobado hace 1 hora aproximadamente.";
            Texts.CheckedHours = "Comprobado hace unas {0} horas.";
            Texts.CheckedDay = "Comprobado hace 1 día aproximadamente.";
            Texts.CheckedDays = "Comprobado hace unos {0} días.";
            Texts.CheckFailed = "La comprobación no funcionó: {0}";
            Texts.NotInstalledCopy = "Esta copia no está instalada y no puede actualizarse sola.";

            Texts.SettingsTitle = "Configuración de subtítulos";
            Texts.Intro = "El menú Subtítulos ofrece cada idioma marcado.";
            Texts.NoneTicked = "Ningún idioma marcado. El menú Subtítulos solo ofrece Configuración.";
            Texts.FindLanguage = "Buscar un idioma:";
            Texts.OtherCodes = "Otros códigos de idioma, separados por comas:";
            Texts.SavedAtOnce = "Los cambios de idioma se guardan automáticamente.";
            Texts.NotACode = "No es un código de idioma: {0}";
            Texts.SectionLanguages = "Idiomas de los subtítulos";
            Texts.SectionAbout = "Acerca de esta aplicación";
            Texts.ProgramLanguage = "Idioma del programa:";
            Texts.FollowWindows = "Igual que Windows";

            Texts.Limits = "Sin cuenta, OpenSubtitles.com permite 5 descargas al día por dirección de internet."
                + " Con una cuenta gratuita 20, con una cuenta VIP 1000.";
            Texts.AccountHeading = "Cuenta de OpenSubtitles.com (opcional)";
            Texts.UserName = "Nombre de usuario, no el correo:";
            Texts.Password = "Contraseña:";
            Texts.SaveAccount = "Guardar cuenta";
            Texts.ForgetAccount = "Olvidar cuenta";
            Texts.AccountSaved = "La cuenta {0} está guardada.";
            Texts.NoAccount = "No hay ninguna cuenta guardada.";
            Texts.EnterAccount = "Escriba el nombre de usuario y la contraseña de OpenSubtitles.com.";
            Texts.PairRefused = "OpenSubtitles.com rechazó el nombre de usuario y la contraseña.";
            Texts.EmailGiven = "OpenSubtitles.com espera aquí el nombre de usuario, no el correo.";
            Texts.NotReached = "No se pudo conectar con OpenSubtitles.com: {0}";
            Texts.NoKey = "Esta versión no tiene clave de OpenSubtitles.";

            Texts.NotePassword = "Windows guarda la contraseña en el Administrador de credenciales.";
            Texts.NoteSent = "Una búsqueda envía el nombre del archivo y un hash corto del archivo.";
            Texts.NoteVideo = "El vídeo en sí nunca se envía.";
            Texts.ReportLink = "Informar de un problema o de un idioma que falta";

            Texts.InstallQuestion = "¿Instalar Find Subtitles para este usuario?\n\n"
                + "Añade un menú Subtítulos a los archivos de vídeo.\n\n"
                + Texts.Credit + ".\nLa licencia MIT se guarda junto al programa.";
            Texts.Installed = "Instalado.\n\nClic derecho en un archivo de vídeo, Mostrar más opciones, Subtítulos.";
            Texts.CloseWindows = "Cierre todas las ventanas de Find Subtitles e inténtelo de nuevo.";
            Texts.RemoveQuestion = "¿Quitar Find Subtitles para este usuario?";
            Texts.KeepDataQuestion = "¿Conservar sus idiomas de subtítulos y su cuenta guardada"
                + " para una instalación posterior?\n\nSí los conserva.\nNo los elimina.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Inglés";
            names["sq"] = "Albanés";
            names["it"] = "Italiano";
            names["de"] = "Alemán";
            names["fr"] = "Francés";
            names["es"] = "Español";
            names["pt"] = "Portugués";
            names["nl"] = "Neerlandés";
            names["el"] = "Griego";
            names["tr"] = "Turco";
            names["sr"] = "Serbio";
            names["hr"] = "Croata";
            names["mk"] = "Macedonio";
            names["bg"] = "Búlgaro";
            names["ro"] = "Rumano";
            names["pl"] = "Polaco";
            names["ru"] = "Ruso";
            names["uk"] = "Ucraniano";
            names["cs"] = "Checo";
            names["hu"] = "Húngaro";
            names["sv"] = "Sueco";
            names["no"] = "Noruego";
            names["da"] = "Danés";
            names["fi"] = "Finés";
            names["ar"] = "Árabe";
            names["zh"] = "Chino";
            names["ja"] = "Japonés";
            names["ko"] = "Coreano";
            return names;
        }
    }
}
