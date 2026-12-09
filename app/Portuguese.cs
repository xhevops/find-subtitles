using System.Collections.Generic;

namespace FindSubtitles
{
    static class Portuguese
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Legendas";
            Texts.MenuAll = "Todas";
            Texts.MenuSettings = "Configurações";
            Texts.MenuUpdate = "Atualizar o Find Subtitles";

            Texts.FindTitle = "Buscar legendas";
            Texts.Close = "Fechar";
            Texts.Done = "Concluído.";
            Texts.Searching = "Buscando, isso pode levar um minuto...";
            Texts.RowWaiting = "aguardando";
            Texts.RowSearching = "buscando...";
            Texts.RowAlreadyHere = "já existe";
            Texts.RowNotACode = "não é um código de idioma";
            Texts.RowFailed = "falhou";
            Texts.RowDownloaded = "baixada";
            Texts.RowNotFound = "não encontrada";
            Texts.RowNoKey = "esta versão não tem chave do OpenSubtitles";
            Texts.RowNoConnection = "sem conexão com o OpenSubtitles.com";
            Texts.RowAnswered = "o OpenSubtitles.com respondeu {0}";
            Texts.RowLimit = "limite diário do OpenSubtitles.com atingido";

            Texts.AccountRefused = "O OpenSubtitles.com não aceitou sua conta. Você pode verificá-la em"
                + " Configurações.";
            Texts.NewOnesAt = " Novos a partir de {0}.";
            Texts.AccountUsedUp = "Sua conta do OpenSubtitles.com não tem mais downloads hoje.";
            Texts.AccountLeftOne = "O OpenSubtitles.com permite mais 1 download hoje com sua conta.";
            Texts.AccountLeftMany = "O OpenSubtitles.com permite mais {0} downloads hoje com sua conta.";
            Texts.AddressLeftOne = "O OpenSubtitles.com permite mais 1 download hoje sem conta.";
            Texts.AddressLeftMany = "O OpenSubtitles.com permite mais {0} downloads hoje sem conta.";
            Texts.AddressUsedUp = "Sem conta, o OpenSubtitles.com permite 5 downloads por dia por endereço de"
                + " internet.";
            Texts.AddAccount = "Para 20 por dia, adicione sua conta gratuita do OpenSubtitles.com em Configurações.";

            Texts.UpdateAvailable = "A versão {0} do Find Subtitles está disponível.";
            Texts.Updated = "O Find Subtitles foi atualizado para a versão {0}.";
            Texts.UpdateButton = "Atualizar";
            Texts.NotNow = "Agora não";
            Texts.SkipVersion = "Ignorar esta versão";
            Texts.UpdateHint = "A atualização é instalada quando você fecha esta janela.";
            Texts.UpdateOnClose = "A versão {0} será instalada quando você fechar esta janela.";
            Texts.UpdateFailed = "A atualização não funcionou: {0}";
            Texts.UpdateDamaged = "o arquivo baixado não é o publicado";

            Texts.CheckUpdates = "Verificar atualizações";
            Texts.Checking = "Verificando...";
            Texts.UpToDate = "Você tem a versão mais recente.";
            Texts.CheckedNow = "Verificado agora mesmo.";
            Texts.CheckedMinute = "Verificado há 1 minuto.";
            Texts.CheckedMinutes = "Verificado há {0} minutos.";
            Texts.CheckedHour = "Verificado há cerca de 1 hora.";
            Texts.CheckedHours = "Verificado há cerca de {0} horas.";
            Texts.CheckedDay = "Verificado há cerca de 1 dia.";
            Texts.CheckedDays = "Verificado há cerca de {0} dias.";
            Texts.CheckFailed = "A verificação não funcionou: {0}";
            Texts.NotInstalledCopy = "Esta cópia não está instalada e não pode se atualizar sozinha.";

            Texts.SettingsTitle = "Configurações de legendas";
            Texts.Intro = "O menu Legendas oferece cada idioma marcado.";
            Texts.NoneTicked = "Nenhum idioma marcado. O menu Legendas oferece apenas Configurações.";
            Texts.FindLanguage = "Buscar um idioma:";
            Texts.OtherCodes = "Outros códigos de idioma, separados por vírgulas:";
            Texts.SavedAtOnce = "As alterações de idioma são salvas automaticamente.";
            Texts.NotACode = "Não é um código de idioma: {0}";
            Texts.SectionLanguages = "Idiomas das legendas";
            Texts.SectionAbout = "Sobre este aplicativo";
            Texts.ProgramLanguage = "Idioma do programa:";
            Texts.FollowWindows = "Igual ao Windows";

            Texts.Limits = "Sem conta, o OpenSubtitles.com permite 5 downloads por dia por endereço de internet."
                + " Com uma conta gratuita 20, com uma conta VIP 1000.";
            Texts.AccountHeading = "Conta do OpenSubtitles.com (opcional)";
            Texts.UserName = "Nome de usuário, não o e-mail:";
            Texts.Password = "Senha:";
            Texts.SaveAccount = "Salvar conta";
            Texts.ForgetAccount = "Esquecer conta";
            Texts.AccountSaved = "A conta {0} está salva.";
            Texts.NoAccount = "Nenhuma conta salva.";
            Texts.EnterAccount = "Digite seu nome de usuário e sua senha do OpenSubtitles.com.";
            Texts.PairRefused = "O OpenSubtitles.com recusou este nome de usuário e senha.";
            Texts.EmailGiven = "O OpenSubtitles.com quer aqui o nome de usuário, não o endereço de e-mail.";
            Texts.NotReached = "Não foi possível acessar o OpenSubtitles.com: {0}";
            Texts.NoKey = "Esta versão não tem chave do OpenSubtitles.";

            Texts.NotePassword = "O Windows guarda a senha no Gerenciador de Credenciais.";
            Texts.NoteSent = "Uma busca envia o nome do arquivo e um hash curto do arquivo.";
            Texts.NoteVideo = "O vídeo em si nunca é enviado.";
            Texts.ReportLink = "Relatar um problema ou um idioma ausente";

            Texts.InstallQuestion = "Instalar o Find Subtitles para este usuário?\n\nEle adiciona um menu Legendas"
                + " aos arquivos de vídeo.\n\n" + Texts.Credit + ".\nA licença MIT é salva ao lado do programa.";
            Texts.Installed = "Instalado.\n\nClique com o botão direito em um arquivo de vídeo, Mostrar mais"
                + " opções, Legendas.";
            Texts.CloseWindows = "Feche todas as janelas do Find Subtitles e tente novamente.";
            Texts.RemoveQuestion = "Remover o Find Subtitles deste usuário?";
            Texts.KeepDataQuestion = "Manter seus idiomas de legendas e sua conta salva para uma instalação"
                + " futura?\n\nSim mantém.\nNão exclui.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Inglês";
            names["sq"] = "Albanês";
            names["it"] = "Italiano";
            names["de"] = "Alemão";
            names["fr"] = "Francês";
            names["es"] = "Espanhol";
            names["pt"] = "Português";
            names["nl"] = "Holandês";
            names["el"] = "Grego";
            names["tr"] = "Turco";
            names["sr"] = "Sérvio";
            names["hr"] = "Croata";
            names["mk"] = "Macedônio";
            names["bg"] = "Búlgaro";
            names["ro"] = "Romeno";
            names["pl"] = "Polonês";
            names["ru"] = "Russo";
            names["uk"] = "Ucraniano";
            names["cs"] = "Tcheco";
            names["hu"] = "Húngaro";
            names["sv"] = "Sueco";
            names["no"] = "Norueguês";
            names["da"] = "Dinamarquês";
            names["fi"] = "Finlandês";
            names["ar"] = "Árabe";
            names["zh"] = "Chinês";
            names["ja"] = "Japonês";
            names["ko"] = "Coreano";
            return names;
        }
    }
}
