using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace FindSubtitles
{
    class Release
    {
        public string Version;
        public string ExeUrl;
        public string HashUrl;
    }

    static class Updater
    {
        const string Latest = "https://api.github.com/repos/xhevops/find-subtitles/releases/latest";
        const string Downloads = "https://github.com/xhevops/find-subtitles/releases/download/";
        const string ExeName = "FindSubtitles.exe";
        const int TimeoutMs = 20000;
        const int QuietHours = 24;

        static readonly string AppData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        static readonly string SkippedFile = Path.Combine(AppData, "FindSubtitles", "update-skipped.txt");

        static readonly string LaterFile = Path.Combine(AppData, "FindSubtitles", "update-later.txt");

        public static Release Pending;

        static Version installed;

        public static Release Find()
        {
            if (!Installer.IsInstalledCopy()) return null;
            try
            {
                return NewerOrNothing(Fetch());
            }
            catch (WebException)
            {
                return null;
            }
            catch (IOException)
            {
                return null;
            }
        }

        public static Release CheckNow(out string problem)
        {
            problem = null;
            try
            {
                return NewerOrNothing(Fetch());
            }
            catch (WebException error)
            {
                problem = error.Message;
            }
            catch (IOException error)
            {
                problem = error.Message;
            }
            return null;
        }

        static Release NewerOrNothing(Release release)
        {
            var isComplete = release.ExeUrl != "" && release.HashUrl != "";
            return isComplete && IsNewer(release.Version) ? release : null;
        }

        public static string Install(Release release)
        {
            var exe = Application.ExecutablePath;
            var fresh = exe + ".new";
            var old = exe + ".old";
            try
            {
                File.WriteAllBytes(fresh, Download(release.ExeUrl));
                var expected = Encoding.ASCII.GetString(Download(release.HashUrl)).Trim().Split(' ')[0];
                if (!string.Equals(expected, HashOf(fresh), StringComparison.OrdinalIgnoreCase))
                {
                    File.Delete(fresh);
                    return Texts.UpdateDamaged;
                }
                File.Delete(SkippedFile);
                File.Delete(LaterFile);
                File.Delete(old);
                File.Move(exe, old);
                File.Move(fresh, exe);
                Process.Start(exe, "install --quiet");
                Version.TryParse(release.Version, out installed);
                return null;
            }
            catch (WebException error)
            {
                return error.Message;
            }
            catch (IOException error)
            {
                return error.Message;
            }
            catch (UnauthorizedAccessException error)
            {
                return error.Message;
            }
        }

        public static void AskLater()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LaterFile));
            File.WriteAllText(LaterFile, DateTime.UtcNow.Ticks.ToString());
        }

        public static bool IsQuiet()
        {
            long askedAt;
            if (!File.Exists(LaterFile)) return false;
            if (!long.TryParse(File.ReadAllText(LaterFile).Trim(), out askedAt)) return false;
            return new DateTime(askedAt).AddHours(QuietHours) > DateTime.UtcNow;
        }

        public static void Skip(string version)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SkippedFile));
            File.WriteAllText(SkippedFile, version);
        }

        public static bool HasSkipped()
        {
            return File.Exists(SkippedFile);
        }

        public static bool IsSkipped(string version)
        {
            return HasSkipped() && File.ReadAllText(SkippedFile).Trim() == version;
        }

        public static void InstallPending()
        {
            if (Pending == null) return;
            var problem = Install(Pending);
            var done = string.Format(Texts.Updated, Pending.Version);
            var message = problem == null ? done : string.Format(Texts.UpdateFailed, problem);
            var icon = problem == null ? MessageBoxIcon.Information : MessageBoxIcon.Warning;
            Box.Show(message, Texts.FindTitle, MessageBoxButtons.OK, icon);
        }

        public static int UpdateFromMenu()
        {
            string problem;
            var release = CheckNow(out problem);
            var message = problem == null ? Texts.UpToDate : string.Format(Texts.CheckFailed, problem);
            if (release != null)
            {
                problem = Install(release);
                var done = string.Format(Texts.Updated, release.Version);
                message = problem == null ? done : string.Format(Texts.UpdateFailed, problem);
            }
            else if (problem == null)
            {
                File.Delete(SkippedFile);
                ExplorerMenu.Register(Application.ExecutablePath);
            }
            Box.Show(message, Texts.FindTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return problem == null ? 0 : 1;
        }

        public static void CleanUp()
        {
            try
            {
                File.Delete(Application.ExecutablePath + ".old");
                File.Delete(Application.ExecutablePath + ".new");
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        static Release Fetch()
        {
            var json = Encoding.UTF8.GetString(Download(Latest));
            var answer = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(json);
            var release = new Release { Version = Convert.ToString(answer["tag_name"]).TrimStart('v') };
            release.ExeUrl = AssetUrl(answer, ExeName);
            release.HashUrl = AssetUrl(answer, ExeName + ".sha256");
            return release;
        }

        static string AssetUrl(Dictionary<string, object> answer, string name)
        {
            var assets = answer.ContainsKey("assets") ? answer["assets"] as IEnumerable : null;
            if (assets == null) return "";
            var urls = assets.OfType<Dictionary<string, object>>()
                .Where(asset => Convert.ToString(asset["name"]) == name)
                .Select(asset => Convert.ToString(asset["browser_download_url"]));
            return urls.FirstOrDefault() ?? "";
        }

        static bool IsNewer(string version)
        {
            Version latest;
            if (!Version.TryParse(version, out latest)) return false;
            return latest > (installed ?? new Version(Application.ProductVersion));
        }

        static byte[] Download(string url)
        {
            var isOurs = url == Latest || url.StartsWith(Downloads, StringComparison.Ordinal);
            if (!isOurs) throw new IOException(Texts.UpdateDamaged);

            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.UserAgent = "FindSubtitles";
            request.Timeout = TimeoutMs;
            request.ReadWriteTimeout = TimeoutMs;
            using (var response = request.GetResponse())
            using (var content = new MemoryStream())
            {
                response.GetResponseStream().CopyTo(content);
                return content.ToArray();
            }
        }

        static string HashOf(string file)
        {
            using (var sha = SHA256.Create())
            using (var stream = File.OpenRead(file))
            {
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "");
            }
        }
    }
}
