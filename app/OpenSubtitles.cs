using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace FindSubtitles
{
    class Outcome
    {
        public string State;
        public bool Succeeded;
        public bool NotFound;
        public bool LimitReached;
        public bool SignedIn;
        public int Remaining = -1;
        public string ResetsAt = "";
    }

    static class OpenSubtitles
    {
        public const string Site = "https://www.opensubtitles.com";

        const string Api = "https://api.opensubtitles.com/api/v1/";
        const int BadRequest = 400;
        const int Unauthorized = 401;
        const int LimitStatus = 406;
        const int TimeoutMs = 20000;

        static readonly string Agent = "FindSubtitles v" + Application.ProductVersion;
        static readonly JavaScriptSerializer Json = new JavaScriptSerializer();
        static readonly object SignInLock = new object();
        static string host = Api;
        static string token;

        public static bool SignInRefused;

        static OpenSubtitles()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        }

        public static Outcome Fetch(string movie, string code, string target)
        {
            if (ApiKey.Value == "") return Failed(Texts.RowNoKey);
            for (var attempt = 0; ; attempt++)
            {
                try
                {
                    SignIn();
                    var fileId = BestFileId(movie, code);
                    if (fileId == null) return new Outcome { State = Texts.RowNotFound, NotFound = true };
                    return Download(fileId, target);
                }
                catch (WebException error)
                {
                    int status;
                    var answer = ErrorAnswer(error, out status);
                    var isLimit = status == LimitStatus && answer.ContainsKey("remaining");
                    var isPassRefused = token != null && !isLimit && (status == Unauthorized || status == LimitStatus);
                    if (attempt > 0 || !isPassRefused) return FromError(status, isLimit, answer);
                    DropPass();
                }
                catch (IOException error)
                {
                    return Failed(error.Message);
                }
            }
        }

        public static string CheckAccount(string userName, string password)
        {
            if (ApiKey.Value == "") return Texts.NoKey;
            DropPass();
            try
            {
                KeepPass(Send("POST", Api + "login", LoginBody(userName, password)));
                return null;
            }
            catch (WebException error)
            {
                int status;
                ErrorAnswer(error, out status);
                if (status == Unauthorized) return Texts.PairRefused;
                if (status == BadRequest) return Texts.EmailGiven;
                return string.Format(Texts.NotReached, error.Message);
            }
        }

        public static void RememberPass()
        {
            if (token != null) Account.SavePass(host, token);
        }

        static void SignIn()
        {
            lock (SignInLock)
            {
                if (token != null || SignInRefused || !Account.Exists) return;
                if (Account.LoadPass(out host, out token)) return;
                host = Api;
                token = null;
                try
                {
                    KeepPass(Send("POST", Api + "login", LoginBody(Account.UserName, Account.Password)));
                    RememberPass();
                }
                catch (WebException error)
                {
                    int status;
                    ErrorAnswer(error, out status);
                    if (status != Unauthorized) throw;
                    SignInRefused = true;
                }
            }
        }

        static void KeepPass(Dictionary<string, object> answer)
        {
            var baseUrl = Text(answer, "base_url");
            host = baseUrl == "" ? Api : "https://" + baseUrl + "/api/v1/";
            token = Text(answer, "token");
            if (token == "") token = null;
        }

        static void DropPass()
        {
            lock (SignInLock)
            {
                host = Api;
                token = null;
                Account.ForgetPass();
            }
        }

        static string LoginBody(string userName, string password)
        {
            var body = new Dictionary<string, string>();
            body["username"] = userName;
            body["password"] = password;
            return Json.Serialize(body);
        }

        static string BestFileId(string movie, string code)
        {
            var name = Path.GetFileNameWithoutExtension(movie).ToLowerInvariant();
            var hash = MovieHash.Of(movie);
            var query = "languages=" + ApiLanguages(code);
            if (hash != null) query += "&moviehash=" + hash;
            query += "&query=" + Uri.EscapeDataString(name);

            var answer = Send("GET", host + "subtitles?" + query, null);
            var subtitles = Items(answer, "data").Select(item => Child(item, "attributes"));
            var words = Words(name);
            var best = subtitles.OrderByDescending(subtitle => Score(subtitle, words)).FirstOrDefault();
            if (best == null) return null;
            var file = Items(best, "files").FirstOrDefault();
            return file == null ? null : Text(file, "file_id");
        }

        static Outcome Download(string fileId, string target)
        {
            var answer = Send("POST", host + "download", "{\"file_id\":" + fileId + "}");
            SaveFile(Text(answer, "link"), target);
            var outcome = new Outcome { State = Texts.RowDownloaded, Succeeded = true, SignedIn = token != null };
            outcome.Remaining = (int)Number(answer, "remaining");
            outcome.ResetsAt = Text(answer, "reset_time_utc");
            return outcome;
        }

        static void SaveFile(string link, string target)
        {
            var request = (HttpWebRequest)WebRequest.Create(link);
            request.UserAgent = Agent;
            request.Timeout = TimeoutMs;
            request.ReadWriteTimeout = TimeoutMs;
            using (var response = request.GetResponse())
            using (var content = new MemoryStream())
            {
                response.GetResponseStream().CopyTo(content);
                File.WriteAllBytes(target, content.ToArray());
            }
        }

        static string ApiLanguages(string code)
        {
            if (code == "pt") return "pt-br,pt-pt";
            if (code == "zh") return "zh-cn,zh-tw";
            return code.ToLowerInvariant();
        }

        static long Score(Dictionary<string, object> subtitle, HashSet<string> words)
        {
            var score = Math.Min(Number(subtitle, "download_count"), 999999999L);
            if (Flag(subtitle, "from_trusted")) score += 1000000000L;
            score += Words(Text(subtitle, "release")).Count(words.Contains) * 10000000000L;
            score += TitleWordsInName(Child(subtitle, "feature_details"), words) * 1000000000000L;
            if (Flag(subtitle, "moviehash_match")) score += 100000000000000L;
            return score;
        }

        static int TitleWordsInName(Dictionary<string, object> feature, HashSet<string> words)
        {
            var series = Text(feature, "parent_title");
            var title = Words(series == "" ? Text(feature, "title") : series);
            if (title.Count == 0 || !title.All(words.Contains)) return 0;
            return title.Count + (words.Contains(Text(feature, "year")) ? 1 : 0);
        }

        static HashSet<string> Words(string name)
        {
            return new HashSet<string>(Regex.Split(name.ToLowerInvariant(), "[^a-z0-9]+").Where(word => word != ""));
        }

        static Dictionary<string, object> Send(string method, string url, string body)
        {
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = method;
            request.UserAgent = Agent;
            request.Accept = "*/*";
            request.Timeout = TimeoutMs;
            request.ReadWriteTimeout = TimeoutMs;
            request.Headers["Api-Key"] = ApiKey.Value;
            if (token != null) request.Headers["Authorization"] = "Bearer " + token;
            if (body != null)
            {
                var bytes = Encoding.UTF8.GetBytes(body);
                request.ContentType = "application/json";
                using (var stream = request.GetRequestStream()) stream.Write(bytes, 0, bytes.Length);
            }
            using (var response = request.GetResponse()) return Read(response);
        }

        static Dictionary<string, object> Read(WebResponse response)
        {
            using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
            {
                var text = reader.ReadToEnd();
                try
                {
                    return Json.Deserialize<Dictionary<string, object>>(text) ?? new Dictionary<string, object>();
                }
                catch (ArgumentException)
                {
                    return new Dictionary<string, object>();
                }
                catch (InvalidOperationException)
                {
                    return new Dictionary<string, object>();
                }
            }
        }

        static Dictionary<string, object> ErrorAnswer(WebException error, out int status)
        {
            var response = error.Response as HttpWebResponse;
            status = response == null ? 0 : (int)response.StatusCode;
            return response == null ? new Dictionary<string, object>() : Read(response);
        }

        static Outcome FromError(int status, bool isLimit, Dictionary<string, object> answer)
        {
            if (status == 0) return Failed(Texts.RowNoConnection);
            if (!isLimit) return Failed(string.Format(Texts.RowAnswered, status));

            var outcome = Failed(Texts.RowLimit);
            outcome.LimitReached = true;
            outcome.SignedIn = token != null;
            outcome.ResetsAt = Text(answer, "reset_time_utc");
            return outcome;
        }

        static Outcome Failed(string reason)
        {
            return new Outcome { State = reason };
        }

        static IEnumerable<Dictionary<string, object>> Items(Dictionary<string, object> parent, string name)
        {
            var list = parent.ContainsKey(name) ? parent[name] as IEnumerable : null;
            if (list == null) return new Dictionary<string, object>[0];
            return list.OfType<Dictionary<string, object>>();
        }

        static Dictionary<string, object> Child(Dictionary<string, object> parent, string name)
        {
            var child = parent.ContainsKey(name) ? parent[name] as Dictionary<string, object> : null;
            return child ?? new Dictionary<string, object>();
        }

        static string Text(Dictionary<string, object> parent, string name)
        {
            return parent.ContainsKey(name) ? Convert.ToString(parent[name]) : "";
        }

        static long Number(Dictionary<string, object> parent, string name)
        {
            long number;
            return long.TryParse(Text(parent, name), out number) ? number : 0;
        }

        static bool Flag(Dictionary<string, object> parent, string name)
        {
            return parent.ContainsKey(name) && parent[name] is bool && (bool)parent[name];
        }
    }
}
