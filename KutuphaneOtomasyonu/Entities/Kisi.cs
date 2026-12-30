using System;

namespace KutuphaneOtomasyonu.Entities
{
    public abstract class Kisi : BaseEntity
    {
        private string _adSoyad;
        private string _email;

        public string AdSoyad
        {
            get { return _adSoyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ad soyad boş olamaz.");
                _adSoyad = value.Trim();
            }
        }

        public string Email
        {
            get { return _email; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _email = string.Empty;
                    return;
                }

                string temiz = value.Trim();
                if (!temiz.Contains("@") || !temiz.Contains("."))
                    throw new ArgumentException("Geçerli bir e-posta adresi giriniz.");

                _email = temiz;
            }
        }
    }
}