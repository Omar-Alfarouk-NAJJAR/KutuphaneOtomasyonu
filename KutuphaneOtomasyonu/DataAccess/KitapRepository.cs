using System;
using System.Collections.Generic;
using System.Data.SQLite;
using KutuphaneOtomasyonu.Entities;

namespace KutuphaneOtomasyonu.DataAccess
{
    public class KitapRepository : IRepository<Kitap>
    {
        public List<Kitap> GetAll()
        {
            var liste = new List<Kitap>();
            string sql = @"
                SELECT k.*, c.Ad AS KategoriAdi
                FROM Kitaplar k
                LEFT JOIN Kategoriler c ON k.KategoriId = c.Id
                ORDER BY k.Baslik";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    liste.Add(Map(reader));
            }
            return liste;
        }

        public Kitap GetById(int id)
        {
            string sql = @"
                SELECT k.*, c.Ad AS KategoriAdi
                FROM Kitaplar k
                LEFT JOIN Kategoriler c ON k.KategoriId = c.Id
                WHERE k.Id = @id";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        public void Add(Kitap entity)
        {
            string sql = @"
                INSERT INTO Kitaplar (ISBN, Baslik, Yazar, KategoriId, StokAdedi, MevcutAdet, YayinYili, RafNo, Ozet, OlusturmaTarihi)
                VALUES (@isbn, @baslik, @yazar, @katId, @stok, @mevcut, @yil, @raf, @ozet, @tarih)";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@isbn", entity.ISBN ?? string.Empty);
                cmd.Parameters.AddWithValue("@baslik", entity.Baslik);
                cmd.Parameters.AddWithValue("@yazar", entity.Yazar);
                cmd.Parameters.AddWithValue("@katId", entity.KategoriId);
                cmd.Parameters.AddWithValue("@stok", entity.StokAdedi);
                cmd.Parameters.AddWithValue("@mevcut", entity.MevcutAdet);
                cmd.Parameters.AddWithValue("@yil", entity.YayinYili);
                cmd.Parameters.AddWithValue("@raf", entity.RafNo ?? string.Empty);
                cmd.Parameters.AddWithValue("@ozet", entity.Ozet ?? string.Empty);
                cmd.Parameters.AddWithValue("@tarih", entity.OlusturmaTarihi.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Kitap entity)
        {
            string sql = @"
                UPDATE Kitaplar
                SET ISBN = @isbn, Baslik = @baslik, Yazar = @yazar, KategoriId = @katId,
                    StokAdedi = @stok, MevcutAdet = @mevcut, YayinYili = @yil, RafNo = @raf, Ozet = @ozet
                WHERE Id = @id";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@isbn", entity.ISBN ?? string.Empty);
                cmd.Parameters.AddWithValue("@baslik", entity.Baslik);
                cmd.Parameters.AddWithValue("@yazar", entity.Yazar);
                cmd.Parameters.AddWithValue("@katId", entity.KategoriId);
                cmd.Parameters.AddWithValue("@stok", entity.StokAdedi);
                cmd.Parameters.AddWithValue("@mevcut", entity.MevcutAdet);
                cmd.Parameters.AddWithValue("@yil", entity.YayinYili);
                cmd.Parameters.AddWithValue("@raf", entity.RafNo ?? string.Empty);
                cmd.Parameters.AddWithValue("@ozet", entity.Ozet ?? string.Empty);
                cmd.Parameters.AddWithValue("@id", entity.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateMevcutAdet(int kitapId, int degisim)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("UPDATE Kitaplar SET MevcutAdet = MevcutAdet + @degisim WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@degisim", degisim);
                cmd.Parameters.AddWithValue("@id", kitapId);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("DELETE FROM Kitaplar WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private Kitap Map(SQLiteDataReader r)
        {
            return new Kitap
            {
                Id = Convert.ToInt32(r["Id"]),
                ISBN = r["ISBN"]?.ToString() ?? string.Empty,
                Baslik = r["Baslik"].ToString(),
                Yazar = r["Yazar"].ToString(),
                KategoriId = Convert.ToInt32(r["KategoriId"]),
                KategoriAdi = r["KategoriAdi"]?.ToString() ?? string.Empty,
                StokAdedi = Convert.ToInt32(r["StokAdedi"]),
                MevcutAdet = Convert.ToInt32(r["MevcutAdet"]),
                YayinYili = Convert.ToInt32(r["YayinYili"]),
                RafNo = r["RafNo"]?.ToString() ?? string.Empty,
                Ozet = r["Ozet"]?.ToString() ?? string.Empty,
                OlusturmaTarihi = DateTime.Parse(r["OlusturmaTarihi"].ToString())
            };
        }
    }
}