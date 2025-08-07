using Microsoft.AspNetCore.Mvc;
using DOKTOR_İŞ.Models;
using System.Linq;
using System;

namespace DOKTOR_İŞ.Controllers
{
    public class RandevuController : Controller
    {
        private bool GirisYapildiMi()
        {
            return LoginController.GirisKontrol(HttpContext);
        }

        public IActionResult Index(string arama = null, DateTime? tarih = null, string durum = null)
        {
            RandevuJsonHelper.OtomatikArsivle();
            if (!GirisYapildiMi()) return RedirectToAction("Giris", "Login");
            var randevular = RandevuJsonHelper.RandevulariOku();
            if (!string.IsNullOrWhiteSpace(arama))
                randevular = randevular.Where(r => r.HastaAdi.Contains(arama, StringComparison.OrdinalIgnoreCase)).ToList();
            if (tarih.HasValue)
                randevular = randevular.Where(r => r.Tarih.Date == tarih.Value.Date).ToList();
            if (!string.IsNullOrWhiteSpace(durum) && durum != "Tümü")
                randevular = randevular.Where(r => r.Durum == durum).ToList();
            var son50 = randevular.OrderByDescending(r => r.Tarih).Take(50).ToList();
            return View(son50);
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            if (!GirisYapildiMi()) return RedirectToAction("Giris", "Login");
            return View();
        }

        [HttpPost]
        public IActionResult Ekle([FromBody] Randevu randevu)
        {
            if (!GirisYapildiMi()) return Json(new { success = false, message = "Giriş yapılmamış" });
            
            try
            {
                var randevular = RandevuJsonHelper.RandevulariOku();
                randevu.Id = randevular.Count > 0 ? randevular.Max(x => x.Id) + 1 : 1;
                randevu.OlusturanKullanici = LoginController.GirisYapanKullanici(HttpContext);
                randevular.Add(randevu);
                RandevuJsonHelper.RandevulariKaydet(randevular);
                
                // İşlem logu ekle
                IslemJsonHelper.IslemEkle(
                    LoginController.GirisYapanKullanici(HttpContext),
                    "Ekleme",
                    $"Yeni randevu eklendi: {randevu.HastaAdi} - {randevu.Tarih.ToString("dd.MM.yyyy HH:mm")}"
                );
                
                return Json(new { success = true, message = "Randevu başarıyla eklendi" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Randevu eklenirken bir hata oluştu" });
            }
        }

        [HttpPost]
        public IActionResult Sil(int id)
        {
            if (!GirisYapildiMi()) return Json(new { success = false, message = "Giriş yapılmamış" });
            var randevular = RandevuJsonHelper.RandevulariOku();
            var silinecek = randevular.FirstOrDefault(x => x.Id == id);
            if (silinecek != null)
            {
                // İşlem logu ekle
                IslemJsonHelper.IslemEkle(
                    LoginController.GirisYapanKullanici(HttpContext),
                    "Silme",
                    $"Randevu silindi: {silinecek.HastaAdi} - {silinecek.Tarih.ToString("dd.MM.yyyy HH:mm")}"
                );
                
                randevular.Remove(silinecek);
                RandevuJsonHelper.RandevulariKaydet(randevular);
                return Json(new { success = true, message = "Randevu başarıyla silindi" });
            }
            return Json(new { success = false, message = "Randevu bulunamadı" });
        }

        [HttpGet]
        public IActionResult Duzenle(int id)
        {
            if (!GirisYapildiMi()) return RedirectToAction("Giris", "Login");
            var randevular = RandevuJsonHelper.RandevulariOku();
            var randevu = randevular.FirstOrDefault(x => x.Id == id);
            if (randevu == null) return RedirectToAction("Index");
            return View(randevu);
        }

        [HttpPost]
        public IActionResult Duzenle(Randevu guncelRandevu)
        {
            if (!GirisYapildiMi()) return RedirectToAction("Giris", "Login");
            var randevular = RandevuJsonHelper.RandevulariOku();
            var eski = randevular.FirstOrDefault(x => x.Id == guncelRandevu.Id);
            if (eski != null)
            {
                // İşlem logu ekle
                IslemJsonHelper.IslemEkle(
                    LoginController.GirisYapanKullanici(HttpContext),
                    "Güncelleme",
                    $"Randevu güncellendi: {guncelRandevu.HastaAdi} - {guncelRandevu.Tarih.ToString("dd.MM.yyyy HH:mm")}"
                );
                
                eski.HastaAdi = guncelRandevu.HastaAdi;
                eski.Tarih = guncelRandevu.Tarih;
                eski.Aciklama = guncelRandevu.Aciklama;
                RandevuJsonHelper.RandevulariKaydet(randevular);
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public PartialViewResult HaftalikRandevu()
        {
            if (!GirisYapildiMi()) return PartialView();
            var randevular = RandevuJsonHelper.RandevulariOku();
            var baslangic = DateTime.Today;
            var bitis = baslangic.AddDays(7);
            var haftalik = randevular
                .Where(r => r.Tarih >= baslangic && r.Tarih < bitis)
                .GroupBy(r => r.Tarih.DayOfWeek)
                .ToDictionary(g => g.Key, g => g.ToList());
            return PartialView("~/Views/Shared/_HaftalikRandevu.cshtml", haftalik);
        }

        [HttpPost]
        public IActionResult Tamamla(int id)
        {
            if (!GirisYapildiMi()) return Json(new { success = false, message = "Giriş yapılmamış" });
            var randevular = RandevuJsonHelper.RandevulariOku();
            var randevu = randevular.FirstOrDefault(x => x.Id == id);
            if (randevu != null)
            {
                randevu.Durum = "Tamamlandı";
                randevu.TamamlanmaTarihi = DateTime.Now;
                randevu.TamamlayanKullanici = LoginController.GirisYapanKullanici(HttpContext);
                RandevuJsonHelper.RandevulariKaydet(randevular);
                
                // İşlem logu ekle
                IslemJsonHelper.IslemEkle(
                    LoginController.GirisYapanKullanici(HttpContext),
                    "Tamamlama",
                    $"Randevu tamamlandı: {randevu.HastaAdi} - {randevu.Tarih.ToString("dd.MM.yyyy HH:mm")}"
                );
                
                return Json(new { success = true, message = "Randevu başarıyla tamamlandı" });
            }
            return Json(new { success = false, message = "Randevu bulunamadı" });
        }

        [HttpPost]
        public IActionResult Iptal(int id)
        {
            if (!GirisYapildiMi()) return Json(new { success = false, message = "Giriş yapılmamış" });
            var randevular = RandevuJsonHelper.RandevulariOku();
            var randevu = randevular.FirstOrDefault(x => x.Id == id);
            if (randevu != null)
            {
                randevu.Durum = "İptal";
                RandevuJsonHelper.RandevulariKaydet(randevular);
                
                // İşlem logu ekle
                IslemJsonHelper.IslemEkle(
                    LoginController.GirisYapanKullanici(HttpContext),
                    "İptal",
                    $"Randevu iptal edildi: {randevu.HastaAdi} - {randevu.Tarih.ToString("dd.MM.yyyy HH:mm")}"
                );
                
                return Json(new { success = true, message = "Randevu iptal edildi" });
            }
            return Json(new { success = false, message = "Randevu bulunamadı" });
        }

        public IActionResult Tamamlananlar()
        {
            if (!GirisYapildiMi()) return RedirectToAction("Giris", "Login");
            var randevular = RandevuJsonHelper.RandevulariOku();
            var tamamlananlar = randevular.Where(r => r.Durum == "Tamamlandı").OrderByDescending(r => r.TamamlanmaTarihi).ToList();
            return View(tamamlananlar);
        }

        public IActionResult Istatistikler()
        {
            if (!GirisYapildiMi()) return RedirectToAction("Giris", "Login");
            var randevular = RandevuJsonHelper.RandevulariOku();
            var bekleyen = randevular.Count(r => r.Durum == "Bekliyor");
            var tamamlanan = randevular.Count(r => r.Durum == "Tamamlandı");
            var iptal = randevular.Count(r => r.Durum == "İptal");
            var toplam = randevular.Count;
            
            ViewBag.Bekleyen = bekleyen;
            ViewBag.Tamamlanan = tamamlanan;
            ViewBag.Iptal = iptal;
            ViewBag.Toplam = toplam;
            
            return View();
        }

        public IActionResult Arsiv(string dosya = null)
        {
            var arsivDosyalari = RandevuJsonHelper.GetArsivDosyalari();
            List<DOKTOR_İŞ.Models.Randevu> arsivRandevular = null;
            if (!string.IsNullOrEmpty(dosya))
            {
                arsivRandevular = RandevuJsonHelper.ArsivRandevulariniOku(dosya);
            }
            ViewBag.ArsivDosyalari = arsivDosyalari;
            ViewBag.SeciliDosya = dosya;
            return View(arsivRandevular);
        }
    }
}
