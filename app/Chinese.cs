using System.Collections.Generic;

namespace FindSubtitles
{
    static class Chinese
    {
        public static void Apply()
        {
            Texts.MenuTitle = "字幕";
            Texts.MenuAll = "全部";
            Texts.MenuSettings = "设置";
            Texts.MenuUpdate = "更新 Find Subtitles";

            Texts.FindTitle = "查找字幕";
            Texts.Close = "关闭";
            Texts.Done = "完成。";
            Texts.Searching = "正在搜索，可能需要一分钟...";
            Texts.RowWaiting = "等待中";
            Texts.RowSearching = "搜索中...";
            Texts.RowAlreadyHere = "已存在";
            Texts.RowNotACode = "不是语言代码";
            Texts.RowFailed = "失败";
            Texts.RowDownloaded = "已下载";
            Texts.RowNotFound = "未找到";
            Texts.RowNoKey = "此版本没有 OpenSubtitles 密钥";
            Texts.RowNoConnection = "无法连接 OpenSubtitles.com";
            Texts.RowAnswered = "OpenSubtitles.com 返回 {0}";
            Texts.RowLimit = "已达到 OpenSubtitles.com 的每日上限";

            Texts.AccountRefused = "OpenSubtitles.com 未接受您的账户。您可以在“设置”中检查。";
            Texts.NewOnesAt = " {0} 起恢复。";
            Texts.AccountUsedUp = "您的 OpenSubtitles.com 账户今天已没有下载次数。";
            Texts.AccountLeftOne = "OpenSubtitles.com 今天还允许您的账户下载 1 次。";
            Texts.AccountLeftMany = "OpenSubtitles.com 今天还允许您的账户下载 {0} 次。";
            Texts.AddressLeftOne = "OpenSubtitles.com 今天还允许无账户下载 1 次。";
            Texts.AddressLeftMany = "OpenSubtitles.com 今天还允许无账户下载 {0} 次。";
            Texts.AddressUsedUp = "没有账户时，OpenSubtitles.com 允许每个网络地址每天下载 5 次。";
            Texts.AddAccount = "若要每天 20 次，请在“设置”中添加您的免费 OpenSubtitles.com 账户。";

            Texts.UpdateAvailable = "Find Subtitles 的 {0} 版本已可用。";
            Texts.Updated = "Find Subtitles 已更新到 {0} 版本。";
            Texts.UpdateButton = "更新";
            Texts.NotNow = "暂不";
            Texts.SkipVersion = "跳过此版本";
            Texts.UpdateHint = "关闭此窗口时将安装更新。";
            Texts.UpdateOnClose = "关闭此窗口时将安装 {0} 版本。";
            Texts.UpdateFailed = "更新未成功：{0}";
            Texts.UpdateDamaged = "下载的文件不是已发布的文件";

            Texts.CheckUpdates = "检查更新";
            Texts.Checking = "正在检查...";
            Texts.UpToDate = "您已是最新版本。";
            Texts.CheckedNow = "刚刚检查过。";
            Texts.CheckedMinute = "1 分钟前检查过。";
            Texts.CheckedMinutes = "{0} 分钟前检查过。";
            Texts.CheckedHour = "大约 1 小时前检查过。";
            Texts.CheckedHours = "大约 {0} 小时前检查过。";
            Texts.CheckedDay = "大约 1 天前检查过。";
            Texts.CheckedDays = "大约 {0} 天前检查过。";
            Texts.CheckFailed = "检查未成功：{0}";
            Texts.NotInstalledCopy = "此副本未安装，无法自行更新。";

            Texts.SettingsTitle = "字幕设置";
            Texts.Intro = "“字幕”菜单会列出每种已勾选的语言。";
            Texts.NoneTicked = "未勾选任何语言。“字幕”菜单只提供“设置”。";
            Texts.FindLanguage = "查找语言：";
            Texts.OtherCodes = "其他语言代码，用逗号分隔：";
            Texts.SavedAtOnce = "语言更改会自动保存。";
            Texts.NotACode = "不是语言代码：{0}";
            Texts.SectionLanguages = "字幕语言";
            Texts.SectionAbout = "关于此应用";
            Texts.ProgramLanguage = "程序语言：";
            Texts.FollowWindows = "与 Windows 相同";

            Texts.Limits = "没有账户时，OpenSubtitles.com 允许每个网络地址每天下载 5 次。免费账户 20 次，VIP 账户 1000 次。";
            Texts.AccountHeading = "OpenSubtitles.com 账户（可选）";
            Texts.UserName = "用户名，不是电子邮件：";
            Texts.Password = "密码：";
            Texts.SaveAccount = "保存账户";
            Texts.ForgetAccount = "移除账户";
            Texts.AccountSaved = "账户 {0} 已保存。";
            Texts.NoAccount = "未保存账户。";
            Texts.EnterAccount = "请输入您的 OpenSubtitles.com 用户名和密码。";
            Texts.PairRefused = "OpenSubtitles.com 拒绝了此用户名和密码。";
            Texts.EmailGiven = "OpenSubtitles.com 在此需要用户名，而不是电子邮件地址。";
            Texts.NotReached = "无法连接 OpenSubtitles.com：{0}";
            Texts.NoKey = "此版本没有 OpenSubtitles 密钥。";

            Texts.NotePassword = "Windows 将密码保存在凭据管理器中。";
            Texts.NoteSent = "搜索时会发送文件名和一个简短的文件哈希。";
            Texts.NoteVideo = "视频本身绝不会被发送。";
            Texts.ReportLink = "报告问题或缺少的语言";

            Texts.InstallQuestion = "要为此用户安装 Find Subtitles 吗？\n\n它会为视频文件添加“字幕”菜单。\n\n" + Texts.Credit + "。\nMIT"
                + " 许可证保存在程序旁边。";
            Texts.Installed = "已安装。\n\n右键单击视频文件，显示更多选项，字幕。";
            Texts.CloseWindows = "请关闭所有 Find Subtitles 窗口后重试。";
            Texts.RemoveQuestion = "要为此用户移除 Find Subtitles 吗？";
            Texts.KeepDataQuestion = "要保留您的字幕语言和已保存的账户，以便日后安装吗？\n\n“是”保留。\n“否”删除。";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "英语";
            names["sq"] = "阿尔巴尼亚语";
            names["it"] = "意大利语";
            names["de"] = "德语";
            names["fr"] = "法语";
            names["es"] = "西班牙语";
            names["pt"] = "葡萄牙语";
            names["nl"] = "荷兰语";
            names["el"] = "希腊语";
            names["tr"] = "土耳其语";
            names["sr"] = "塞尔维亚语";
            names["hr"] = "克罗地亚语";
            names["mk"] = "马其顿语";
            names["bg"] = "保加利亚语";
            names["ro"] = "罗马尼亚语";
            names["pl"] = "波兰语";
            names["ru"] = "俄语";
            names["uk"] = "乌克兰语";
            names["cs"] = "捷克语";
            names["hu"] = "匈牙利语";
            names["sv"] = "瑞典语";
            names["no"] = "挪威语";
            names["da"] = "丹麦语";
            names["fi"] = "芬兰语";
            names["ar"] = "阿拉伯语";
            names["zh"] = "中文";
            names["ja"] = "日语";
            names["ko"] = "韩语";
            return names;
        }
    }
}
