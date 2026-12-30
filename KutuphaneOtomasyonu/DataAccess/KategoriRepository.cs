using System;
using System.Collections.Generic;
using System.Data.SQLite;
using KutuphaneOtomasyonu.Entities;

namespace KutuphaneOtomasyonu.DataAccess
{
    public class KategoriRepository : IRepository<Kategori>
    {
        public List<Kategori> GetAll()
        {
            var liste = new List<Kategori>();
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("SELECT * FROM Kategoriler ORDER BY Ad", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    liste.Add(Map(reader));
                }
            }
            return liste;
        }

        public Kategori GetById(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("SELECT * FROM Kategoriler WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        public void Add(Kategori entity)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("INSERT INTO Kategoriler (Ad, Aciklama, OlusturmaTarihi) VALUES (@ad, @aciklama, @tarih)", conn))
            {
                cmd.Parameters.AddWithValue("@ad", entity.Ad);
                cmd.Parameters.AddWithValue("@aciklama", entity.Aciklama ?? string.Empty);
                cmd.Parameters.AddWithValue("@tarih", entity.OlusturmaTarihi.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Kategori entity)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("UPDATE Kategoriler SET Ad = @ad, Aciklama = @aciklama WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@ad", entity.Ad);
                cmd.Parameters.AddWithValue("@aciklama", entity.Aciklama ?? string.Empty);
                cmd.Parameters.AddWithValue("@id", entity.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("DELETE FROM Kategoriler WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private Kategori Map(SQLiteDataReader r)
        {
            return new Kategori
            {
                Id = Convert.ToInt32(r["Id"]),
                Ad = r["Ad"].ToString(),
                Aciklama = r["Aciklama"]?.ToString() ?? string.Empty,
                OlusturmaTarihi = DateTime.Parse(r["OlusturmaTarihi"].ToString())
            };
        }
    }
}