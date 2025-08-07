using System;

namespace DOKTOR_İŞ.Models
{
    public class Islem
    {
        public int Id { get; set; }
        public string KullaniciAdi { get; set; }
        public string IslemTuru { get; set; }
        public string Detay { get; set; }
        public DateTime Tarih { get; set; }
    }
}
