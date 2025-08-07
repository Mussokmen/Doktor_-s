using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using System.Linq; // Added for .Where() and .ToList()

namespace DOKTOR_İŞ.Models
{
    public static class RandevuJsonHelper
    {
        private static readonly string DosyaYolu = "randevular.json";

        public static List<Randevu> RandevulariOku()
        {
            if (!File.Exists(DosyaYolu))
                return new List<Randevu>();
            var json = File.ReadAllText(DosyaYolu);
            return JsonConvert.DeserializeObject<List<Randevu>>(json) ?? new List<Randevu>();
        }

        public static void RandevulariKaydet(List<Randevu> randevular)
        {
            var json = JsonConvert.SerializeObject(randevular, Formatting.Indented);
            File.WriteAllText(DosyaYolu, json);
        }

        public static void Arsivle()
        {
            var tumRandevular = RandevulariOku();
            var bugun = System.DateTime.Today;
            var dortHaftaOnce = bugun.AddDays(-28);
            var eskiRandevular = tumRandevular.Where(r => r.Tarih < dortHaftaOnce).ToList();
            var yeniRandevular = tumRandevular.Where(r => r.Tarih >= dortHaftaOnce).ToList();
            // Arşiv klasörü ve dosya yolu
            var arsivKlasoru = "Arsivler";
            if (!Directory.Exists(arsivKlasoru)) Directory.CreateDirectory(arsivKlasoru);
            var yil = bugun.Year;
            var arsivDosyaYolu = Path.Combine(arsivKlasoru, $"randevular_arsiv_{yil}.json");
            List<Randevu> arsivRandevular = new List<Randevu>();
            if (File.Exists(arsivDosyaYolu))
            {
                var arsivJson = File.ReadAllText(arsivDosyaYolu);
                arsivRandevular = JsonConvert.DeserializeObject<List<Randevu>>(arsivJson) ?? new List<Randevu>();
            }
            arsivRandevular.AddRange(eskiRandevular);
            // Arşiv dosyasını güncelle
            var yeniArsivJson = JsonConvert.SerializeObject(arsivRandevular, Formatting.Indented);
            File.WriteAllText(arsivDosyaYolu, yeniArsivJson);
            // Ana dosyada sadece yeni randevular kalsın
            RandevulariKaydet(yeniRandevular);
        }

        public static void OtomatikArsivle()
        {
            var tarihDosya = "arsiv_tarih.txt";
            System.DateTime sonArsivTarihi = System.DateTime.MinValue;
            if (File.Exists(tarihDosya))
            {
                var tarihStr = File.ReadAllText(tarihDosya);
                System.DateTime.TryParse(tarihStr, out sonArsivTarihi);
            }
            var bugun = System.DateTime.Today;
            if ((bugun - sonArsivTarihi).TotalDays >= 28)
            {
                Arsivle();
                File.WriteAllText(tarihDosya, bugun.ToString("yyyy-MM-dd"));
            }
        }

        public static List<string> GetArsivDosyalari()
        {
            var arsivKlasoru = "Arsivler";
            if (!Directory.Exists(arsivKlasoru)) return new List<string>();
            return Directory.GetFiles(arsivKlasoru, "randevular_arsiv_*.json").Select(Path.GetFileName).OrderByDescending(x => x).ToList();
        }

        public static List<Randevu> ArsivRandevulariniOku(string dosyaAdi)
        {
            var arsivKlasoru = "Arsivler";
            var arsivDosyaYolu = Path.Combine(arsivKlasoru, dosyaAdi);
            if (!File.Exists(arsivDosyaYolu))
                return new List<Randevu>();
            var json = File.ReadAllText(arsivDosyaYolu);
            return JsonConvert.DeserializeObject<List<Randevu>>(json) ?? new List<Randevu>();
        }
    }
}
