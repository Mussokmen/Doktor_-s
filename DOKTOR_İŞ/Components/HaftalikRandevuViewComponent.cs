using Microsoft.AspNetCore.Mvc;
using DOKTOR_İŞ.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DOKTOR_İŞ.Components
{
    public class HaftalikRandevuViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var randevular = RandevuJsonHelper.RandevulariOku();
            var bugun = DateTime.Today;
            // Haftanın başı Pazartesi
            int diff = (7 + (bugun.DayOfWeek - DayOfWeek.Monday)) % 7;
            var haftabaslangic = bugun.AddDays(-diff);
            var haftaBitis = haftabaslangic.AddDays(7);
            var haftalik = new HaftalikRandevuViewModel();
            foreach (DayOfWeek gun in Enum.GetValues(typeof(DayOfWeek)))
            {
                haftalik.GunlereGoreRandevular[gun] = new List<Randevu>();
            }
            foreach (var r in randevular.Where(r => r.Tarih >= haftabaslangic && r.Tarih < haftaBitis))
            {
                haftalik.GunlereGoreRandevular[r.Tarih.DayOfWeek].Add(r);
            }
            return View("~/Views/Shared/_HaftalikRandevu.cshtml", haftalik);
        }
    }
}
