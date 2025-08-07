using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace DOKTOR_İŞ.Models
{
    public static class IslemJsonHelper
    {
        private static readonly string DosyaYolu = "islemler.json";

        public static List<Islem> IslemleriOku()
        {
            if (!File.Exists(DosyaYolu))
                return new List<Islem>();
            var json = File.ReadAllText(DosyaYolu);
            return JsonConvert.DeserializeObject<List<Islem>>(json) ?? new List<Islem>();
        }

        public static void IslemleriKaydet(List<Islem> islemler)
        {
            var json = JsonConvert.SerializeObject(islemler, Formatting.Indented);
            File.WriteAllText(DosyaYolu, json);
        }

        public static void IslemEkle(string kullaniciAdi, string islemTuru, string detay)
        {
            var islemler = IslemleriOku();
            var yeniIslem = new Islem
            {
                Id = islemler.Count > 0 ? islemler.Max(x => x.Id) + 1 : 1,
                KullaniciAdi = kullaniciAdi,
                IslemTuru = islemTuru,
                Detay = detay,
                Tarih = DateTime.Now
            };
            islemler.Add(yeniIslem);
            IslemleriKaydet(islemler);
        }
    }
}
