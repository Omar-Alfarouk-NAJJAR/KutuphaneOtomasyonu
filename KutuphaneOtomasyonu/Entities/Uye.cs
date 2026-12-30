using System;

namespace KutuphaneOtomasyonu.Entities
{
    public class Uye : Kisi
    {
        private decimal _toplamCeza;

        public string Telefon { get; set; } = string.Empty;
        public DateTime KayitTarihi { get; set; } = DateTime.Now;
        public bool Aktif { get; set; } = true;

        public decimal ToplamCeza
        {
            get { return _toplamCeza; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Toplam ceza negatif olamaz.");
                _toplamCeza = value;
            }
        }

        public override string GetOzetBilgi()
        {
            return $"{AdSoyad} ({(Aktif ? "Aktif" : "Pasif")})";
        }
    }
}