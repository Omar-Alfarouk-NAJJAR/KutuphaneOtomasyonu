using System;

namespace KutuphaneOtomasyonu.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Alt sınıfların kendi özet bilgisini döndürmesi için soyut metot (Polymorphism)
        public abstract string GetOzetBilgi();

        public override string ToString()
        {
            return GetOzetBilgi();
        }
    }
}