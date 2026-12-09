using System.Collections.Generic;

namespace FindSubtitles
{
    static class Indonesian
    {
        public static void Apply()
        {
            Texts.MenuTitle = "Subtitle";
            Texts.MenuAll = "Semua";
            Texts.MenuSettings = "Pengaturan";
            Texts.MenuUpdate = "Perbarui Find Subtitles";

            Texts.FindTitle = "Cari subtitle";
            Texts.Close = "Tutup";
            Texts.Done = "Selesai.";
            Texts.Searching = "Sedang mencari, ini bisa memakan waktu satu menit...";
            Texts.RowWaiting = "menunggu";
            Texts.RowSearching = "mencari...";
            Texts.RowAlreadyHere = "sudah ada";
            Texts.RowNotACode = "bukan kode bahasa";
            Texts.RowFailed = "gagal";
            Texts.RowDownloaded = "diunduh";
            Texts.RowNotFound = "tidak ditemukan";
            Texts.RowNoKey = "versi ini tidak memiliki kunci OpenSubtitles";
            Texts.RowNoConnection = "tidak ada koneksi ke OpenSubtitles.com";
            Texts.RowAnswered = "OpenSubtitles.com menjawab {0}";
            Texts.RowLimit = "batas harian OpenSubtitles.com tercapai";

            Texts.AccountRefused = "OpenSubtitles.com tidak menerima akun Anda. Anda dapat memeriksanya di"
                + " Pengaturan.";
            Texts.NewOnesAt = " Yang baru mulai {0}.";
            Texts.AccountUsedUp = "Akun OpenSubtitles.com Anda tidak memiliki sisa unduhan hari ini.";
            Texts.AccountLeftOne = "OpenSubtitles.com mengizinkan 1 unduhan lagi hari ini dengan akun Anda.";
            Texts.AccountLeftMany = "OpenSubtitles.com mengizinkan {0} unduhan lagi hari ini dengan akun Anda.";
            Texts.AddressLeftOne = "OpenSubtitles.com mengizinkan 1 unduhan lagi hari ini tanpa akun.";
            Texts.AddressLeftMany = "OpenSubtitles.com mengizinkan {0} unduhan lagi hari ini tanpa akun.";
            Texts.AddressUsedUp = "Tanpa akun, OpenSubtitles.com mengizinkan 5 unduhan per hari per alamat internet.";
            Texts.AddAccount = "Untuk 20 per hari, tambahkan akun gratis OpenSubtitles.com Anda di Pengaturan.";

            Texts.UpdateAvailable = "Versi {0} dari Find Subtitles tersedia.";
            Texts.Updated = "Find Subtitles diperbarui ke versi {0}.";
            Texts.UpdateButton = "Perbarui";
            Texts.NotNow = "Nanti saja";
            Texts.SkipVersion = "Lewati versi ini";
            Texts.UpdateHint = "Pembaruan dipasang saat Anda menutup jendela ini.";
            Texts.UpdateOnClose = "Versi {0} akan dipasang saat Anda menutup jendela ini.";
            Texts.UpdateFailed = "Pembaruan tidak berhasil: {0}";
            Texts.UpdateDamaged = "berkas yang diunduh bukan berkas yang dirilis";

            Texts.CheckUpdates = "Periksa pembaruan";
            Texts.Checking = "Memeriksa...";
            Texts.UpToDate = "Anda memiliki versi terbaru.";
            Texts.CheckedNow = "Baru saja diperiksa.";
            Texts.CheckedMinute = "Diperiksa 1 menit yang lalu.";
            Texts.CheckedMinutes = "Diperiksa {0} menit yang lalu.";
            Texts.CheckedHour = "Diperiksa sekitar 1 jam yang lalu.";
            Texts.CheckedHours = "Diperiksa sekitar {0} jam yang lalu.";
            Texts.CheckedDay = "Diperiksa sekitar 1 hari yang lalu.";
            Texts.CheckedDays = "Diperiksa sekitar {0} hari yang lalu.";
            Texts.CheckFailed = "Pemeriksaan tidak berhasil: {0}";
            Texts.NotInstalledCopy = "Salinan ini tidak terpasang, jadi tidak dapat memperbarui dirinya sendiri.";

            Texts.SettingsTitle = "Pengaturan subtitle";
            Texts.Intro = "Menu Subtitle menawarkan setiap bahasa yang dicentang.";
            Texts.NoneTicked = "Tidak ada bahasa yang dicentang. Menu Subtitle hanya menawarkan Pengaturan.";
            Texts.FindLanguage = "Cari bahasa:";
            Texts.OtherCodes = "Kode bahasa lain, dipisahkan dengan koma:";
            Texts.SavedAtOnce = "Perubahan bahasa disimpan secara otomatis.";
            Texts.NotACode = "Bukan kode bahasa: {0}";
            Texts.SectionLanguages = "Bahasa subtitle";
            Texts.SectionAbout = "Tentang aplikasi ini";
            Texts.ProgramLanguage = "Bahasa program:";
            Texts.FollowWindows = "Sama seperti Windows";

            Texts.Limits = "Tanpa akun, OpenSubtitles.com mengizinkan 5 unduhan per hari per alamat internet."
                + " Dengan akun gratis 20, dengan akun VIP 1000.";
            Texts.AccountHeading = "Akun OpenSubtitles.com (opsional)";
            Texts.UserName = "Nama pengguna, bukan email:";
            Texts.Password = "Kata sandi:";
            Texts.SaveAccount = "Simpan akun";
            Texts.ForgetAccount = "Lupakan akun";
            Texts.AccountSaved = "Akun {0} tersimpan.";
            Texts.NoAccount = "Tidak ada akun tersimpan.";
            Texts.EnterAccount = "Masukkan nama pengguna dan kata sandi OpenSubtitles.com Anda.";
            Texts.PairRefused = "OpenSubtitles.com menolak nama pengguna dan kata sandi ini.";
            Texts.EmailGiven = "OpenSubtitles.com meminta nama pengguna di sini, bukan alamat email.";
            Texts.NotReached = "OpenSubtitles.com tidak dapat dihubungi: {0}";
            Texts.NoKey = "Versi ini tidak memiliki kunci OpenSubtitles.";

            Texts.NotePassword = "Windows menyimpan kata sandi di Pengelola Kredensial.";
            Texts.NoteSent = "Pencarian mengirim nama berkas dan hash pendek berkas.";
            Texts.NoteVideo = "Video itu sendiri tidak pernah dikirim.";
            Texts.ReportLink = "Laporkan masalah atau bahasa yang belum ada";

            Texts.InstallQuestion = "Pasang Find Subtitles untuk pengguna ini?\n\nProgram ini menambahkan menu"
                + " Subtitle ke berkas video.\n\n" + Texts.Credit + ".\nLisensi MIT disimpan di samping program.";
            Texts.Installed = "Terpasang.\n\nKlik kanan berkas video, Tampilkan opsi lainnya, Subtitle.";
            Texts.CloseWindows = "Tutup semua jendela Find Subtitles lalu coba lagi.";
            Texts.RemoveQuestion = "Hapus Find Subtitles dari pengguna ini?";
            Texts.KeepDataQuestion = "Simpan bahasa subtitle dan akun tersimpan Anda untuk pemasangan"
                + " berikutnya?\n\nYa menyimpannya.\nTidak menghapusnya.";

            Texts.LanguageNames = Names();
        }

        static Dictionary<string, string> Names()
        {
            var names = new Dictionary<string, string>();
            names["en"] = "Inggris";
            names["sq"] = "Albania";
            names["it"] = "Italia";
            names["de"] = "Jerman";
            names["fr"] = "Prancis";
            names["es"] = "Spanyol";
            names["pt"] = "Portugis";
            names["nl"] = "Belanda";
            names["el"] = "Yunani";
            names["tr"] = "Turki";
            names["sr"] = "Serbia";
            names["hr"] = "Kroasia";
            names["mk"] = "Makedonia";
            names["bg"] = "Bulgaria";
            names["ro"] = "Rumania";
            names["pl"] = "Polandia";
            names["ru"] = "Rusia";
            names["uk"] = "Ukraina";
            names["cs"] = "Ceko";
            names["hu"] = "Hungaria";
            names["sv"] = "Swedia";
            names["no"] = "Norwegia";
            names["da"] = "Denmark";
            names["fi"] = "Finlandia";
            names["ar"] = "Arab";
            names["zh"] = "Tionghoa";
            names["ja"] = "Jepang";
            names["ko"] = "Korea";
            return names;
        }
    }
}
