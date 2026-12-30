using System;
using System.Collections.Generic;
using System.Data.SQLite;
using KutuphaneOtomasyonu.Entities;

namespace KutuphaneOtomasyonu.DataAccess
{
    public class KullaniciRepository : IRepository<Kullanici>
    {
        public Kullanici GirisYap(string kullaniciAdi, string sifre)
        {
            string hash = DatabaseHelper.HashSifre(sifre);
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("SELECT * FROM Kullanicilar WHERE KullaniciAdi = @kadi AND SifreHash = @hash", conn))
            {
                cmd.Parameters.AddWithValue("@kadi", kullaniciAdi.Trim());
                cmd.Parameters.AddWithValue("@hash", hash);
                using (var reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        public List<Kullanici> GetAll()
        {
            var liste = new List<Kullanici>();
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("SELECT * FROM Kullanicilar ORDER BY AdSoyad", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    liste.Add(Map(reader));
            }
            return liste;
        }

        public Kullanici GetById(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("SELECT * FROM Kullanicilar WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        public void Add(Kullanici entity)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand(
                "INSERT INTO Kullanicilar (AdSoyad, Email, KullaniciAdi, SifreHash, Rol, OlusturmaTarihi) VALUES (@ad, @mail, @kadi, @hash, @rol, @tarih)", conn))
            {
                cmd.Parameters.AddWithValue("@ad", entity.AdSoyad);
                cmd.Parameters.AddWithValue("@mail", entity.Email ?? string.Empty);
                cmd.Parameters.AddWithValue("@kadi", entity.KullaniciAdi);
                cmd.Parameters.AddWithValue("@hash", entity.SifreHash);
                cmd.Parameters.AddWithValue("@rol", entity.Rol);
                cmd.Parameters.AddWithValue("@tarih", entity.OlusturmaTarihi.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Kullanici entity)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand(
                "UPDATE Kullanicilar SET AdSoyad = @ad, Email = @mail, KullaniciAdi = @kadi, Rol = @rol WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@ad", entity.AdSoyad);
                cmd.Parameters.AddWithValue("@mail", entity.Email ?? string.Empty);
                cmd.Parameters.AddWithValue("@kadi", entity.KullaniciAdi);
                cmd.Parameters.AddWithValue("@rol", entity.Rol);
                cmd.Parameters.AddWithValue("@id", entity.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("DELETE FROM Kullanicilar WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private Kullanici Map(SQLiteDataReader r)
        {
            return new Kullanici
            {
                Id = Convert.ToInt32(r["Id"]),
                AdSoyad = r["AdSoyad"].ToString(),
                Email = r["Email"]?.ToString() ?? string.Empty,
                KullaniciAdi = r["KullaniciAdi"].ToString(),
                SifreHash = r["SifreHash"].ToString(),
                Rol = r["Rol"].ToString(),
                OlusturmaTarihi = DateTime.Parse(r["OlusturmaTarihi"].ToString())
            };
        }
    }
}