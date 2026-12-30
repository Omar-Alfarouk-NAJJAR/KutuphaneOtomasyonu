using System;

namespace KutuphaneOtomasyonu.Entities
{
    public class Kitap : BaseEntity
    {
        private string _baslik;
        private string _yazar;
        private int _stokAdedi;
        private int _mevcutAdet;
        private int _yayinYili;

        public string ISBN { get; set; } = string.Empty;

        public string Baslik
        {
            get { return _baslik; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Kitap başlığı boş olamaz.");
                _baslik = value.Trim();
            }
        }

        public string Yazar
        {
            get { return _yazar; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Yazar adı boş olamaz.");
                _yazar = value.Trim();
            }
        }

        public int KategoriId { get; set; }

        // GridControl'de kategori adını doğrudan göstermek için (veritabanında ayrı sütun değil)
        public string KategoriAdi { get; set; } = string.Empty;

        public int StokAdedi
        {
            get { return _stokAdedi; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Stok adedi negatif olamaz.");
                _stokAdedi = value;
            }
        }

        public int MevcutAdet
        {
            get { return _mevcutAdet; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Mevcut adet negatif olamaz.");
                _mevcutAdet = value;
            }
        }

        public int YayinYili
        {
            get { return _yayinYili; }
            set
            {
                if (value != 0 && (value < 1000 || value > DateTime.Now.Year + 1))
                    throw new ArgumentException("Geçerli bir yayın yılı giriniz.");
                _yayinYili = value;
            }
        }

        public string RafNo { get; set; } = string.Empty;
        public string Ozet { get; set; } = string.Empty;

        public override string GetOzetBilgi()
        {
            return $"{Baslik} - {Yazar} ({MevcutAdet}/{StokAdedi})";
        }
    }
}