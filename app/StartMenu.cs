using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace FindSubtitles
{
    static class StartMenu
    {
        static readonly string Programs = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
        static readonly string Shortcut = Path.Combine(Programs, "Find Subtitles.lnk");

        public static void Add(string exePath)
        {
            var shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) return;

            var shell = Activator.CreateInstance(shellType);
            var link = Call(shell, "CreateShortcut", Shortcut);
            Set(link, "TargetPath", exePath);
            Set(link, "Arguments", "languages");
            Set(link, "WorkingDirectory", Path.GetDirectoryName(exePath));
            Set(link, "Description", Texts.SettingsTitle);
            Call(link, "Save");
            Marshal.ReleaseComObject(link);
            Marshal.ReleaseComObject(shell);
        }

        public static void Remove()
        {
            File.Delete(Shortcut);
        }

        static object Call(object target, string method, params object[] arguments)
        {
            return target.GetType().InvokeMember(method, BindingFlags.InvokeMethod, null, target, arguments);
        }

        static void Set(object target, string property, object value)
        {
            target.GetType().InvokeMember(property, BindingFlags.SetProperty, null, target, new[] { value });
        }
    }
}
