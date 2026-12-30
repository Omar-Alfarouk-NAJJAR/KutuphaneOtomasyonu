using System;
using System.Collections.Generic;
using System.Data.SQLite;
using KutuphaneOtomasyonu.Entities;

namespace KutuphaneOtomasyonu.DataAccess
{
    public class OduncRepository : IRepository<OduncIslem>
    {
        public List<OduncIslem> GetAll()
        {
            var liste = new List<OduncIslem>();
            string sql = @"
                SELECT o.*, k.Baslik AS KitapBaslik, u.AdSoyad AS UyeAdSoyad
                FROM OduncIslemleri o
                INNER JOIN Kitaplar k ON o.KitapId = k.Id
                INNER JOIN Uyeler u ON o.UyeId = u.Id
                ORDER BY o.OduncTarihi DESC";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    liste.Add(Map(reader));
            }
            return liste;
        }

        public OduncIslem GetById(int id)
        {
            string sql = @"
                SELECT o.*, k.Baslik AS KitapBaslik, u.AdSoyad AS UyeAdSoyad
                FROM OduncIslemleri o
                INNER JOIN Kitaplar k ON o.KitapId = k.Id
                INNER JOIN Uyeler u ON o.UyeId = u.Id
                WHERE o.Id = @id";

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

        public void Add(OduncIslem entity)
        {
            string sql = @"
                INSERT INTO OduncIslemleri (KitapId, UyeId, OduncTarihi, SonTeslimTarihi, IadeTarihi, CezaTutari, Durum, OlusturmaTarihi)
                VALUES (@kitapId, @uyeId, @odunc, @sonTeslim, @iade, @ceza, @durum, @tarih)";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@kitapId", entity.KitapId);
                cmd.Parameters.AddWithValue("@uyeId", entity.UyeId);
                cmd.Parameters.AddWithValue("@odunc", entity.OduncTarihi.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@sonTeslim", entity.SonTeslimTarihi.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@iade", entity.IadeTarihi.HasValue ? (object)entity.IadeTarihi.Value.ToString("yyyy-MM-dd HH:mm:ss") : DBNull.Value);
                cmd.Parameters.AddWithValue("@ceza", entity.CezaTutari);
                cmd.Parameters.AddWithValue("@durum", entity.Durum);
                cmd.Parameters.AddWithValue("@tarih", entity.OlusturmaTarihi.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(OduncIslem entity)
        {
            string sql = @"
                UPDATE OduncIslemleri
                SET IadeTarihi = @iade, CezaTutari = @ceza, Durum = @durum
                WHERE Id = @id";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@iade", entity.IadeTarihi.HasValue ? (object)entity.IadeTarihi.Value.ToString("yyyy-MM-dd HH:mm:ss") : DBNull.Value);
                cmd.Parameters.AddWithValue("@ceza", entity.CezaTutari);
                cmd.Parameters.AddWithValue("@durum", entity.Durum);
                cmd.Parameters.AddWithValue("@id", entity.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("DELETE FROM OduncIslemleri WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private OduncIslem Map(SQLiteDataReader r)
        {
            return new OduncIslem
            {
                Id = Convert.ToInt32(r["Id"]),
                KitapId = Convert.ToInt32(r["KitapId"]),
                UyeId = Convert.ToInt32(r["UyeId"]),
                KitapBaslik = r["KitapBaslik"].ToString(),
                UyeAdSoyad = r["UyeAdSoyad"].ToString(),
                OduncTarihi = DateTime.Parse(r["OduncTarihi"].ToString()),
                SonTeslimTarihi = DateTime.Parse(r["SonTeslimTarihi"].ToString()),
                IadeTarihi = r["IadeTarihi"] == DBNull.Value || string.IsNullOrEmpty(r["IadeTarihi"].ToString())
                    ? (DateTime?)null
                    : DateTime.Parse(r["IadeTarihi"].ToString()),
                CezaTutari = Convert.ToDecimal(r["CezaTutari"]),
                Durum = r["Durum"].ToString(),
                OlusturmaTarihi = DateTime.Parse(r["OlusturmaTarihi"].ToString())
            };
        }
    }
}