using System;

namespace TatilSitesiYonetimi
{
    public class HavuzKullanim
    {
        public int KayitID { get; set; }
        public int OturanID { get; set; }
        public DateTime Tarih { get; set; }
        public string Durum { get; set; }

        public HavuzKullanim(int kayitID, int oturanID, DateTime tarih, string durum)
        {
            KayitID = kayitID;
            OturanID = oturanID;
            Tarih = tarih;
            Durum = durum;
        }

        public override string ToString()
        {
            return $"{KayitID},{OturanID},{Tarih:dd.MM.yyyy},{Durum}";
        }
    }
}