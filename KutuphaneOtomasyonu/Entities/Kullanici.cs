using System;

namespace KutuphaneOtomasyonu.Entities
{
    public class Kullanici : Kisi
    {
        private string _kullaniciAdi;

        public string KullaniciAdi
        {
            get { return _kullaniciAdi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Kullanıcı adı boş olamaz.");
                _kullaniciAdi = value.Trim();
            }
        }

        public string SifreHash { get; set; } = string.Empty;
        public string Rol { get; set; } = "Personel";

        public override string GetOzetBilgi()
        {
            return $"{AdSoyad} [{Rol}]";
        }
    }
}