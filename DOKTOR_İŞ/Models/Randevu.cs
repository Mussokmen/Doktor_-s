using System;

namespace DOKTOR_İŞ.Models
{
    public class Randevu
    {
        public int Id { get; set; }
        public string HastaAdi { get; set; }
        public DateTime Tarih { get; set; }
        public string Aciklama { get; set; }
        public string OlusturanKullanici { get; set; }
        public string Durum { get; set; } = "Bekliyor"; // Bekliyor, Tamamlandı, İptal
        public DateTime? TamamlanmaTarihi { get; set; }
        public string TamamlayanKullanici { get; set; }
    }
}
