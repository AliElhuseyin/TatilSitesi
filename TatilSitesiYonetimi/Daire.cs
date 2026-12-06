
namespace TatilSitesiYonetimi
{
    public class Daire : Mekan
    {
        public int DaireNo { get; set; }
        public int Kat { get; set; }
        public int OdaSayisi { get; set; }

        public Daire(int mekanID, string ad, string tip, int daireNo, int kat, int odaSayisi)
            : base(mekanID, ad, tip)
        {
            DaireNo = daireNo;
            Kat = kat;
            OdaSayisi = odaSayisi;
        }

        public override string ToString()
        {
            return $"{base.ToString()},{DaireNo},{Kat},{OdaSayisi}";
        }
    }
}
