using System;

namespace TatilSitesiYonetimi
{
    public class Odeme
    {
        public int OdemeID { get; set; }
        public int DaireID { get; set; }
        public decimal Tutar { get; set; }
        public DateTime Tarih { get; set; }

        public Odeme(int odemeID, int daireID, decimal tutar, DateTime tarih)
        {
            OdemeID = odemeID;
            DaireID = daireID;
            Tutar = tutar;
            Tarih = tarih;
        }

        public override string ToString()
        {
            return $"{OdemeID},{DaireID},{Tutar},{Tarih:dd.MM.yyyy}";
        }
    }
}

