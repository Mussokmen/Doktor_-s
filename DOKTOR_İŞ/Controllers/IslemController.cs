using Microsoft.AspNetCore.Mvc;
using DOKTOR_İŞ.Models;

namespace DOKTOR_İŞ.Controllers
{
    public class IslemController : Controller
    {
        public IActionResult Index()
        {
            if (!LoginController.GirisKontrol(HttpContext)) 
                return RedirectToAction("Giris", "Login");
            
            var islemler = IslemJsonHelper.IslemleriOku();
            return View(islemler.OrderByDescending(x => x.Tarih).ToList());
        }
    }
}
