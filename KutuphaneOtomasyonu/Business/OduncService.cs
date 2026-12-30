using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.Linq;
using KutuphaneOtomasyonu.DataAccess;
using KutuphaneOtomasyonu.Entities;

namespace KutuphaneOtomasyonu.Business
{
    public class DashboardIstatistik
    {
        public int ToplamKitap { get; set; }
        public int ToplamUye { get; set; }
        public int AktifOdunc { get; set; }
        public int GecikmisOdunc { get; set; }
    }

    public class OduncService
    {
        private readonly KitapRepository _kitapRepo = new KitapRepository();
        private readonly UyeRepository _uyeRepo = new UyeRepository();
        private readonly OduncRepository _oduncRepo = new OduncRepository();

        private const string GunlukCezaAnahtari = "GunlukGecikmeCezasi";
        private const decimal VarsayilanGunlukCeza = 5.0m;

        public OduncService()
        {
            AyarlarTablosunuOlustur();
        }

        private void AyarlarTablosunuOlustur()
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("CREATE TABLE IF NOT EXISTS Ayarlar (Anahtar TEXT PRIMARY KEY, Deger TEXT)", conn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        public decimal GetGunlukCeza()
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("SELECT Deger FROM Ayarlar WHERE Anahtar = @anahtar", conn))
            {
                cmd.Parameters.AddWithValue("@anahtar", GunlukCezaAnahtari);
                var sonuc = cmd.ExecuteScalar();
                if (sonuc != null && decimal.TryParse(sonuc.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal tutar))
                    return tutar;
            }
            return VarsayilanGunlukCeza;
        }

        public void SetGunlukCeza(decimal yeniTutar)
        {
            if (yeniTutar < 0)
                throw new ArgumentException("Günlük ceza tutarı 0'dan küçük olamaz.");

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SQLiteCommand("INSERT OR REPLACE INTO Ayarlar (Anahtar, Deger) VALUES (@anahtar, @deger)", conn))
            {
                cmd.Parameters.AddWithValue("@anahtar", GunlukCezaAnahtari);
                cmd.Parameters.AddWithValue("@deger", yeniTutar.ToString(CultureInfo.InvariantCulture));
                cmd.ExecuteNonQuery();
            }
        }

        public void KitapOduncVer(int kitapId, int uyeId, int gunSayisi = 14, DateTime? oduncTarihi = null)
        {
            if (gunSayisi <= 0)
                throw new ArgumentException("Ödünç süresi en az 1 gün olmalıdır.");

            var kitap = _kitapRepo.GetById(kitapId);
            if (kitap == null)
                throw new Exception("Seçilen kitap bulunamadı.");
            if (kitap.MevcutAdet <= 0)
                throw new Exception("Bu kitabın şu an müsait kopyası yok.");

            var uye = _uyeRepo.GetById(uyeId);
            if (uye == null)
                throw new Exception("Seçilen üye bulunamadı.");
            if (!uye.Aktif)
                throw new Exception("Pasif durumdaki üyeye kitap verilemez.");

            DateTime baslangic = oduncTarihi ?? DateTime.Now;

            var islem = new OduncIslem
            {
                KitapId = kitapId,
                UyeId = uyeId,
                OduncTarihi = baslangic,
                SonTeslimTarihi = baslangic.AddDays(gunSayisi),
                Durum = "Ödünçte"
            };

            _oduncRepo.Add(islem);
            _kitapRepo.UpdateMevcutAdet(kitapId, -1);
        }

        public decimal KitapIadeAl(int oduncId)
        {
            var islem = _oduncRepo.GetById(oduncId);
            if (islem == null)
                throw new Exception("Ödünç kaydı bulunamadı.");
            if (islem.Durum == "İade Edildi")
                throw new Exception("Bu kitap zaten iade edilmiş.");

            islem.IadeTarihi = DateTime.Now;
            int gecikmeGunu = islem.GecikmeGunuHesapla();
            decimal ceza = gecikmeGunu * GetGunlukCeza();

            islem.CezaTutari = ceza;
            islem.Durum = "İade Edildi";

            _oduncRepo.Update(islem);
            _kitapRepo.UpdateMevcutAdet(islem.KitapId, +1);

            if (ceza > 0)
                _uyeRepo.AddCeza(islem.UyeId, ceza);

            return ceza;
        }

        public DashboardIstatistik GetDashboardIstatistikleri()
        {
            var kitaplar = _kitapRepo.GetAll();
            var uyeler = _uyeRepo.GetAll();
            var oduncler = _oduncRepo.GetAll();

            var aktifler = oduncler.Where(o => o.Durum == "Ödünçte").ToList();
            int gecikmis = aktifler.Count(o => o.GecikmeGunuHesapla() > 0);

            return new DashboardIstatistik
            {
                ToplamKitap = kitaplar.Count,
                ToplamUye = uyeler.Count,
                AktifOdunc = aktifler.Count,
                GecikmisOdunc = gecikmis
            };
        }
    }
}