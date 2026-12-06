
using System;

namespace TatilSitesiYonetimi
{
    public class Mekan
    {
        public int MekanID { get; set; }
        public string Ad { get; set; }
        public string Tip { get; set; }

        public Mekan(int mekanID, string ad, string tip)
        {
            MekanID = mekanID;
            Ad = ad;
            Tip = tip;
        }

        public override string ToString()
        {
            return $"{MekanID},{Ad},{Tip}";
        }
    }
}
