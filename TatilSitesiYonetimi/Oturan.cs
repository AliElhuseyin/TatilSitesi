namespace TatilSitesiYonetimi
{
    public class Oturan
    {
        public int OturanID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Telefon { get; set; }
        public string Tip { get; set; }
        public int DaireID { get; set; }

        public Oturan(int oturanID, string ad, string soyad, string telefon, string tip, int daireID)
        {
            OturanID = oturanID;
            Ad = ad;
            Soyad = soyad;
            Telefon = telefon;
            Tip = tip;
            DaireID = daireID;
        }

        public override string ToString()
        {
            return $"{OturanID},{Ad},{Soyad},{Telefon},{Tip},{DaireID}";
        }
    }
}
