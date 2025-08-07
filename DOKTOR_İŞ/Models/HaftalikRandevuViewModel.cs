using System;
using System.Collections.Generic;

namespace DOKTOR_İŞ.Models
{
    public class HaftalikRandevuViewModel
    {
        public Dictionary<DayOfWeek, List<Randevu>> GunlereGoreRandevular { get; set; } = new();
    }
}
