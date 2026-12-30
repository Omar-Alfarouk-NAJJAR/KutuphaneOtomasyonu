using System;
using System.Collections.Generic;
using System.Data.SQLite;
using KutuphaneOtomasyonu.Entities;

namespace KutuphaneOtomasyonu.DataAccess
{
    public class UyeRepository : IRepository<Uye>
    {
        public List<Uye> GetAll()
        {
            var liste = new List<Uye>();
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("SELECT * FROM Uyeler ORDER BY AdSoyad", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    liste.Add(Map(reader));
            }
            return liste;
        }

        public Uye GetById(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("SELECT * FROM Uyeler WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        public void Add(Uye entity)
        {
            string sql = @"
                INSERT INTO Uyeler (AdSoyad, Email, Telefon, KayitTarihi, Aktif, ToplamCeza, OlusturmaTarihi)
                VALUES (@ad, @mail, @tel, @kayit, @aktif, @ceza, @tarih)";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ad", entity.AdSoyad);
                cmd.Parameters.AddWithValue("@mail", entity.Email ?? string.Empty);
                cmd.Parameters.AddWithValue("@tel", entity.Telefon ?? string.Empty);
                cmd.Parameters.AddWithValue("@kayit", entity.KayitTarihi.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@aktif", entity.Aktif ? 1 : 0);
                cmd.Parameters.AddWithValue("@ceza", entity.ToplamCeza);
                cmd.Parameters.AddWithValue("@tarih", entity.OlusturmaTarihi.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Uye entity)
        {
            string sql = @"
                UPDATE Uyeler
                SET AdSoyad = @ad, Email = @mail, Telefon = @tel, Aktif = @aktif, ToplamCeza = @ceza
                WHERE Id = @id";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ad", entity.AdSoyad);
                cmd.Parameters.AddWithValue("@mail", entity.Email ?? string.Empty);
                cmd.Parameters.AddWithValue("@tel", entity.Telefon ?? string.Empty);
                cmd.Parameters.AddWithValue("@aktif", entity.Aktif ? 1 : 0);
                cmd.Parameters.AddWithValue("@ceza", entity.ToplamCeza);
                cmd.Parameters.AddWithValue("@id", entity.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void AddCeza(int uyeId, decimal tutar)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("UPDATE Uyeler SET ToplamCeza = ToplamCeza + @tutar WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@tutar", tutar);
                cmd.Parameters.AddWithValue("@id", uyeId);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("DELETE FROM Uyeler WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private Uye Map(SQLiteDataReader r)
        {
            return new Uye
            {
                Id = Convert.ToInt32(r["Id"]),
                AdSoyad = r["AdSoyad"].ToString(),
                Email = r["Email"]?.ToString() ?? string.Empty,
                Telefon = r["Telefon"]?.ToString() ?? string.Empty,
                KayitTarihi = DateTime.Parse(r["KayitTarihi"].ToString()),
                Aktif = Convert.ToInt32(r["Aktif"]) == 1,
                ToplamCeza = Convert.ToDecimal(r["ToplamCeza"]),
                OlusturmaTarihi = DateTime.Parse(r["OlusturmaTarihi"].ToString())
            };
        }
    }
}