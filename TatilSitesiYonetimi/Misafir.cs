namespace TatilSitesiYonetimi
{
    public class Misafir : Oturan
    {
        public int KalmaSuresi { get; set; }

        public Misafir(int oturanID, string ad, string soyad, string telefon, string tip, int daireID, int kalmaSuresi)
            : base(oturanID, ad, soyad, telefon, tip, daireID)
        {
            KalmaSuresi = kalmaSuresi;
        }

        public override string ToString()
        {
            return $"{base.ToString()},{KalmaSuresi}";
        }
    }
}
