using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace DOKTOR_İŞ.Controllers
{
    public class LoginController : Controller
    {
        private static readonly Dictionary<string, string> Kullanicilar = new Dictionary<string, string>
        {
            {"irem", "İrem"},
            {"betul", "Betül"},
            {"fatma", "Fatma"},
            {"ilyas", "İlyas"},
            {"omer", "Ömer"},
            {"ramazan", "Ramazan"},
            {"ilayda", "İlayda"},
            {"ebrar", "Ebrar"},
            {"deniz", "Deniz"},
            {"koray", "Koray"}
        };
        private const string Sifre = "12345";
        private const string SessionKey = "GirisYapildi";
        private const string KullaniciAdiKey = "KullaniciAdi";

        [HttpGet]
        public IActionResult Giris()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Giris(string kullaniciAdi, string sifre)
        {
            if (Kullanicilar.ContainsKey(kullaniciAdi.ToLower()) && sifre == Sifre)
            {
                HttpContext.Session.SetString(SessionKey, "ok");
                HttpContext.Session.SetString(KullaniciAdiKey, Kullanicilar[kullaniciAdi.ToLower()]);
                return RedirectToAction("Index", "Randevu");
            }
            ViewBag.Hata = "Kullanıcı adı veya şifre yanlış.";
            return View();
        }

        public IActionResult Cikis()
        {
            HttpContext.Session.Remove(SessionKey);
            HttpContext.Session.Remove(KullaniciAdiKey);
            return RedirectToAction("Giris");
        }

        public static bool GirisKontrol(HttpContext context)
        {
            return context.Session.GetString(SessionKey) == "ok";
        }

        public static string GirisYapanKullanici(HttpContext context)
        {
            return context.Session.GetString(KullaniciAdiKey) ?? "";
        }
    }
}
