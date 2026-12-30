using System;

namespace KutuphaneOtomasyonu.Entities
{
    public class OduncIslem : BaseEntity
    {
        private decimal _cezaTutari;

        public int KitapId { get; set; }
        public int UyeId { get; set; }

        // GridControl gösterimi için JOIN alanları
        public string KitapBaslik { get; set; } = string.Empty;
        public string UyeAdSoyad { get; set; } = string.Empty;

        public DateTime OduncTarihi { get; set; } = DateTime.Now;
        public DateTime SonTeslimTarihi { get; set; } = DateTime.Now.AddDays(14);
        public DateTime? IadeTarihi { get; set; }

        public decimal CezaTutari
        {
            get { return _cezaTutari; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Ceza tutarı negatif olamaz.");
                _cezaTutari = value;
            }
        }

        public string Durum { get; set; } = "Ödünçte";

        public int GecikmeGunuHesapla()
        {
            DateTime referansTarih = IadeTarihi.HasValue ? IadeTarihi.Value.Date : DateTime.Now.Date;
            int fark = (referansTarih - SonTeslimTarihi.Date).Days;
            return fark > 0 ? fark : 0;
        }

        public override string GetOzetBilgi()
        {
            return $"{UyeAdSoyad} -> {KitapBaslik} ({Durum})";
        }
    }
}