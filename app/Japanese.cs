using System.Collections.Generic;

namespace FindSubtitles
{
    static class Japanese
    {
        public static void Apply()
        {
            Texts.MenuTitle = "字幕";
            Texts.MenuAll = "すべて";
            Texts.MenuSettings = "設定";
            Texts.MenuUpdate = "Find Subtitles を更新";

            Texts.FindTitle = "字幕を検索";
            Texts.Close = "閉じる";
            Texts.Done = "完了しました。";
            Texts.Searching = "検索中です。1 分ほどかかる場合があります...";
            Texts.RowWaiting = "待機中";
            Texts.RowSearching = "検索中...";
            Texts.RowAlreadyHere = "すでにあります";
            Texts.RowNotACode = "言語コードではありません";
            Texts.RowFailed = "失敗";
            Texts.RowDownloaded = "ダウンロード済み";
            Texts.RowNotFound = "見つかりません";
            Texts.RowNoKey = "このバージョンには OpenSubtitles のキーがありません";
            Texts.RowNoConnection = "OpenSubtitles.com に接続できません";
            Texts.RowAnswered = "OpenSubtitles.com の応答: {0}";
            Texts.RowLimit = "OpenSubtitles.com の 1 日の上限に達しました";

            Texts.AccountRefused = "OpenSubtitles.com がアカウントを受け付けませんでした。設定で確認できます。";
            Texts.NewOnesAt = " {0} から再開されます。";
            Texts.AccountUsedUp = "お使いの OpenSubtitles.com アカウントは本日のダウンロードを使い切りました。";
            Texts.AccountLeftOne = "OpenSubtitles.com では本日、アカウントであと 1 回ダウンロードできます。";
            Texts.AccountLeftMany = "OpenSubtitles.com では本日、アカウントであと {0} 回ダウンロードできます。";
            Texts.AddressLeftOne = "OpenSubtitles.com では本日、アカウントなしであと 1 回ダウンロードできます。";
            Texts.AddressLeftMany = "OpenSubtitles.com では本日、アカウントなしであと {0} 回ダウンロードできます。";
            Texts.AddressUsedUp = "アカウントなしの場合、OpenSubtitles.com はインターネットアドレスごとに 1 日 5 回までです。";
            Texts.AddAccount = "1 日 20 回にするには、設定で無料の OpenSubtitles.com アカウントを追加してください。";

            Texts.UpdateAvailable = "Find Subtitles のバージョン {0} を利用できます。";
            Texts.Updated = "Find Subtitles をバージョン {0} に更新しました。";
            Texts.UpdateButton = "更新";
            Texts.NotNow = "今はしない";
            Texts.SkipVersion = "このバージョンをスキップ";
            Texts.UpdateHint = "このウィンドウを閉じると更新がインストールされます。";
            Texts.UpdateOnClose = "このウィンドウを閉じるとバージョン {0} がインストールされます。";
            Texts.UpdateFailed = "更新できませんでした: {0}";
            Texts.UpdateDamaged = "ダウンロードしたファイルが公開されたものと一致しません";

            Texts.CheckUpdates = "更新を確認";
            Texts.Checking = "確認中...";
            Texts.UpToDate = "最新バージョンです。";
            Texts.CheckedNow = "たった今確認しました。";
            Texts.CheckedMinute = "1 分前に確認しました。";
            Texts.CheckedMinutes = "{0} 分前に確認しました。";
            Texts.CheckedHour = "約 1 時間前に確認しました。";
            Texts.CheckedHours = "約 {0} 時間前に確認しました。";
            Texts.CheckedDay = "約 1 日前に確認しました。";
            Texts.CheckedDays = "約 {0} 日前に確認しました。";
            Texts.CheckFailed = "確認できませんでした: {0}";
            Texts.NotInstalledCopy = "このコピーはインストールされていないため、自動更新できません。";

            Texts.SettingsTitle = "字幕の設定";
            Texts.Intro = "字幕メニューには、チェックした言語がすべて表示されます。";
            Texts.NoneTicked = "言語がチェックされていません。字幕メニューには設定だけが表示されます。";
            Texts.FindLanguage = "言語を検索:";
            Texts.OtherCodes = "その他の言語コード (コンマ区切り):";
            Texts.SavedAtOnce = "言語の変更は自動的に保存されます。";
            Texts.NotACode = "言語コードではありません: {0}";
            Texts.SectionLanguages = "字幕の言語";
            Texts.SectionAbout = "このアプリについて";
            Texts.ProgramLanguage = "プログラムの言語:";
            Texts.FollowWindows = "Windows と同じ";

            Texts.Limits = "アカウントなしの場合、OpenSubtitles.com はインターネットアドレスごとに 1 日 5 回までです。無料アカウントは 20 回、VIP アカウントは"
                + " 1000 回です。";
            Texts.AccountHeading = "OpenSubtitles.com アカウント (任意)";
            Texts.UserName = "ユーザー名 (メールアドレスではありません):";
            Texts.Password = "パスワード:";
            Texts.SaveAccount = "アカウントを保存";
            Texts.ForgetAccount = "アカウントを削除";
            Texts.AccountSaved = "アカウント {0} を保存しました。";
            Texts.NoAccount = "アカウントは保存されていません。";
            Texts.EnterAccount = "OpenSubtitles.com のユーザー名とパスワードを入力してください。";
            Texts.PairRefused = "OpenSubtitles.com がこのユーザー名とパスワードを拒否しました。";
            Texts.EmailGiven = "ここにはメールアドレスではなく、OpenSubtitles.com のユーザー名を入力してください。";
            Texts.NotReached = "OpenSubtitles.com に接続できませんでした: {0}";
            Texts.NoKey = "このバージョンには OpenSubtitles のキーがありません。";

            Texts.NotePassword = "Windows はパスワードを資格情報マネージャーに保存します。";
            Texts.NoteSent = "検索では、ファイル名とファイルの短いハッシュが送信されます。";
            Texts.NoteVideo = "動画そのものが送信されることはありません。";
            Texts.ReportLink = "問題や不足している言語を報告";

            Texts.InstallQuestion = "このユーザーに Find Subtitles をインストールしますか?\n\n"
                + "動画ファイルに字幕メニューを追加します。\n\n" + Texts.Credit + "。\nMIT"
                + " ライセンスはプログラムと同じ場所に保存されます。";
            Texts.Installed = "インストールしました。\n\n動画ファイルを右クリックし、その他のオプションを確認、字幕 の順に選びます。";
            Texts.CloseWindows = "Find Subtitles のウィンドウをすべて閉じてから、もう一度お試しください。";
            Texts.RemoveQuestion = "このユーザーから Find Subtitles を削除しますか?";
            Texts.KeepDataQuestion = "後でインストールするときのために、字幕の言語と保存したアカウントを残しますか?\n\n「はい」で残します。\n「いいえ」で削除します。";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "英語";
            names["sq"] = "アルバニア語";
            names["it"] = "イタリア語";
            names["de"] = "ドイツ語";
            names["fr"] = "フランス語";
            names["es"] = "スペイン語";
            names["pt"] = "ポルトガル語";
            names["nl"] = "オランダ語";
            names["el"] = "ギリシャ語";
            names["tr"] = "トルコ語";
            names["sr"] = "セルビア語";
            names["hr"] = "クロアチア語";
            names["mk"] = "マケドニア語";
            names["bg"] = "ブルガリア語";
            names["ro"] = "ルーマニア語";
            names["pl"] = "ポーランド語";
            names["ru"] = "ロシア語";
            names["uk"] = "ウクライナ語";
            names["cs"] = "チェコ語";
            names["hu"] = "ハンガリー語";
            names["sv"] = "スウェーデン語";
            names["no"] = "ノルウェー語";
            names["da"] = "デンマーク語";
            names["fi"] = "フィンランド語";
            names["ar"] = "アラビア語";
            names["zh"] = "中国語";
            names["ja"] = "日本語";
            names["ko"] = "韓国語";
            return names;
        }
    }
}
