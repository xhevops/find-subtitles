using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FindSubtitles
{
    class SearchRequest
    {
        public string Movie;
        public string Languages;
    }

    static class RequestQueue
    {
        static readonly string Folder = Path.Combine(Path.GetTempPath(), "find-subtitles-queue");

        public static void Add(string movie, string languages)
        {
            Directory.CreateDirectory(Folder);
            var name = Path.Combine(Folder, Guid.NewGuid().ToString());
            File.WriteAllLines(name + ".tmp", new[] { movie, languages });
            File.Move(name + ".tmp", name + ".txt");
        }

        public static List<SearchRequest> Take()
        {
            var requests = new List<SearchRequest>();
            if (!Directory.Exists(Folder)) return requests;

            var files = new DirectoryInfo(Folder).GetFiles("*.txt").OrderBy(file => file.LastWriteTimeUtc);
            foreach (var file in files)
            {
                var lines = File.ReadAllLines(file.FullName);
                var isFresh = file.LastWriteTimeUtc > DateTime.UtcNow.AddMinutes(-1);
                file.Delete();
                if (!isFresh || lines.Length == 0) continue;
                var languages = lines.Length > 1 ? lines[1] : "";
                requests.Add(new SearchRequest { Movie = lines[0], Languages = languages });
            }
            return requests;
        }
    }
}
