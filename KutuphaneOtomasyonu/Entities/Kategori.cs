using System;

namespace KutuphaneOtomasyonu.Entities
{
    public class Kategori : BaseEntity
    {
        private string _ad;

        public string Ad
        {
            get { return _ad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Kategori adı boş olamaz.");
                _ad = value.Trim();
            }
        }

        public string Aciklama { get; set; } = string.Empty;

        public override string GetOzetBilgi()
        {
            return Ad;
        }
    }
}