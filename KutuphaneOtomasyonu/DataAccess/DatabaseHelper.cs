using System;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace KutuphaneOtomasyonu.DataAccess
{
    public static class DatabaseHelper
    {
        private static readonly string DbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "kutuphane.db");
        private static readonly string ConnectionString = $"Data Source={DbPath};Version=3;";

        public static SQLiteConnection GetConnection()
        {
            var conn = new SQLiteConnection(ConnectionString);
            conn.Open();
            using (var pragma = new SQLiteCommand("PRAGMA foreign_keys = ON;", conn))
            {
                pragma.ExecuteNonQuery();
            }
            return conn;
        }

        public static string HashSifre(string sifre)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(sifre));
                var sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static void InitializeDatabase()
        {
            if (!File.Exists(DbPath))
            {
                SQLiteConnection.CreateFile(DbPath);
            }

            using (var conn = GetConnection())
            {
                string sql = @"
                    CREATE TABLE IF NOT EXISTS Kategoriler (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Ad TEXT NOT NULL UNIQUE,
                        Aciklama TEXT,
                        OlusturmaTarihi TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Kitaplar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ISBN TEXT,
                        Baslik TEXT NOT NULL,
                        Yazar TEXT NOT NULL,
                        KategoriId INTEGER NOT NULL,
                        StokAdedi INTEGER NOT NULL DEFAULT 1,
                        MevcutAdet INTEGER NOT NULL DEFAULT 1,
                        YayinYili INTEGER DEFAULT 0,
                        RafNo TEXT,
                        Ozet TEXT,
                        OlusturmaTarihi TEXT NOT NULL,
                        FOREIGN KEY (KategoriId) REFERENCES Kategoriler(Id)
                    );

                    CREATE TABLE IF NOT EXISTS Uyeler (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        AdSoyad TEXT NOT NULL,
                        Email TEXT,
                        Telefon TEXT,
                        KayitTarihi TEXT NOT NULL,
                        Aktif INTEGER NOT NULL DEFAULT 1,
                        ToplamCeza REAL NOT NULL DEFAULT 0,
                        OlusturmaTarihi TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Kullanicilar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        AdSoyad TEXT NOT NULL,
                        Email TEXT,
                        KullaniciAdi TEXT NOT NULL UNIQUE,
                        SifreHash TEXT NOT NULL,
                        Rol TEXT NOT NULL DEFAULT 'Personel',
                        OlusturmaTarihi TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS OduncIslemleri (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KitapId INTEGER NOT NULL,
                        UyeId INTEGER NOT NULL,
                        OduncTarihi TEXT NOT NULL,
                        SonTeslimTarihi TEXT NOT NULL,
                        IadeTarihi TEXT,
                        CezaTutari REAL NOT NULL DEFAULT 0,
                        Durum TEXT NOT NULL DEFAULT 'Ödünçte',
                        OlusturmaTarihi TEXT NOT NULL,
                        FOREIGN KEY (KitapId) REFERENCES Kitaplar(Id),
                        FOREIGN KEY (UyeId) REFERENCES Uyeler(Id)
                    );";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                SeedDefaultData(conn);
            }
        }

        private static void SeedDefaultData(SQLiteConnection conn)
        {
            string simdi = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // Varsayılan admin kullanıcısı (admin / 1234)
            using (var checkCmd = new SQLiteCommand("SELECT COUNT(*) FROM Kullanicilar", conn))
            {
                long count = (long)checkCmd.ExecuteScalar();
                if (count == 0)
                {
                    using (var insertCmd = new SQLiteCommand(
                        "INSERT INTO Kullanicilar (AdSoyad, Email, KullaniciAdi, SifreHash, Rol, OlusturmaTarihi) VALUES (@ad, @mail, @kadi, @sifre, @rol, @tarih)", conn))
                    {
                        insertCmd.Parameters.AddWithValue("@ad", "Sistem Yöneticisi");
                        insertCmd.Parameters.AddWithValue("@mail", "admin@kutuphane.com");
                        insertCmd.Parameters.AddWithValue("@kadi", "admin");
                        insertCmd.Parameters.AddWithValue("@sifre", HashSifre("1234"));
                        insertCmd.Parameters.AddWithValue("@rol", "Admin");
                        insertCmd.Parameters.AddWithValue("@tarih", simdi);
                        insertCmd.ExecuteNonQuery();
                    }
                }
            }

            // Varsayılan kategoriler
            using (var checkCat = new SQLiteCommand("SELECT COUNT(*) FROM Kategoriler", conn))
            {
                long catCount = (long)checkCat.ExecuteScalar();
                if (catCount == 0)
                {
                    string[] kategoriler = { "Roman", "Bilim ve Teknoloji", "Yazılım Mühendisliği", "Tarih", "Felsefe", "Kişisel Gelişim" };
                    foreach (var kat in kategoriler)
                    {
                        using (var ins = new SQLiteCommand("INSERT INTO Kategoriler (Ad, Aciklama, OlusturmaTarihi) VALUES (@ad, '', @tarih)", conn))
                        {
                            ins.Parameters.AddWithValue("@ad", kat);
                            ins.Parameters.AddWithValue("@tarih", simdi);
                            ins.ExecuteNonQuery();
                        }
                    }
                }
            }
        }
    }
}