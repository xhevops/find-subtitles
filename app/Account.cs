using System;
using System.Runtime.InteropServices;

namespace FindSubtitles
{
    static class Account
    {
        const string Target = "FindSubtitles:OpenSubtitles.com";
        const string PassTarget = "FindSubtitles:OpenSubtitles.com:pass";
        const int Generic = 1;
        const int LocalMachine = 2;
        const int PassHours = 20;

        public static string UserName = "";
        public static string Password = "";

        public static bool Exists
        {
            get { return UserName != ""; }
        }

        public static void Load()
        {
            var entry = Read(Target);
            UserName = entry == null ? "" : entry.Item1;
            Password = entry == null ? "" : entry.Item2;
        }

        public static void Save(string userName, string password)
        {
            ForgetPass();
            if (userName == "") CredDelete(Target, Generic, 0);
            else Write(Target, userName, password);
            Load();
        }

        public static void Delete()
        {
            Save("", "");
        }

        public static void SavePass(string host, string token)
        {
            Write(PassTarget, host + "|" + DateTime.UtcNow.AddHours(PassHours).Ticks, token);
        }

        public static bool LoadPass(out string host, out string token)
        {
            host = "";
            token = "";
            var entry = Read(PassTarget);
            var parts = entry == null ? new string[0] : entry.Item1.Split('|');
            long until;
            if (parts.Length != 2 || !long.TryParse(parts[1], out until)) return false;
            if (until < DateTime.UtcNow.Ticks || entry.Item2 == "") return false;
            host = parts[0];
            token = entry.Item2;
            return true;
        }

        public static void ForgetPass()
        {
            CredDelete(PassTarget, Generic, 0);
        }

        static void Write(string target, string userName, string secret)
        {
            var blob = Marshal.StringToCoTaskMemUni(secret);
            try
            {
                var entry = new Credential { Type = Generic, TargetName = target, UserName = userName };
                entry.CredentialBlob = blob;
                entry.CredentialBlobSize = secret.Length * 2;
                entry.Persist = LocalMachine;
                CredWrite(ref entry, 0);
            }
            finally
            {
                Marshal.FreeCoTaskMem(blob);
            }
        }

        static Tuple<string, string> Read(string target)
        {
            IntPtr pointer;
            if (!CredRead(target, Generic, 0, out pointer)) return null;
            try
            {
                var entry = (Credential)Marshal.PtrToStructure(pointer, typeof(Credential));
                var hasSecret = entry.CredentialBlob != IntPtr.Zero && entry.CredentialBlobSize > 0;
                var length = entry.CredentialBlobSize / 2;
                var secret = hasSecret ? Marshal.PtrToStringUni(entry.CredentialBlob, length) : "";
                return Tuple.Create(entry.UserName ?? "", secret);
            }
            finally
            {
                CredFree(pointer);
            }
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct Credential
        {
            public int Flags;
            public int Type;
            public string TargetName;
            public string Comment;
            public int LastWrittenLow;
            public int LastWrittenHigh;
            public int CredentialBlobSize;
            public IntPtr CredentialBlob;
            public int Persist;
            public int AttributeCount;
            public IntPtr Attributes;
            public string TargetAlias;
            public string UserName;
        }

        [DllImport("advapi32.dll", EntryPoint = "CredWriteW", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool CredWrite(ref Credential credential, int flags);

        [DllImport("advapi32.dll", EntryPoint = "CredReadW", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool CredRead(string target, int type, int flags, out IntPtr credential);

        [DllImport("advapi32.dll", EntryPoint = "CredDeleteW", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool CredDelete(string target, int type, int flags);

        [DllImport("advapi32.dll")]
        static extern void CredFree(IntPtr credential);
    }
}
