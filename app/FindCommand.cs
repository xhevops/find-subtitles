using System;
using System.Threading;
using System.Windows.Forms;

namespace FindSubtitles
{
    static class FindCommand
    {
        public static int Run(string[] args)
        {
            var movie = args.Length > 1 ? args[1] : null;
            var languages = "";
            var option = Array.IndexOf(args, "--languages");
            if (option > 0 && option + 1 < args.Length) languages = args[option + 1];
            if (movie != null) RequestQueue.Add(movie, languages);

            bool isFirstWindow;
            using (var mutex = new Mutex(true, @"Local\FindSubtitlesWindow", out isFirstWindow))
            {
                if (!isFirstWindow) return 0;
                Application.Run(new FindWindow());
                mutex.ReleaseMutex();
            }
            return 0;
        }
    }
}
