namespace TatilSitesiYonetimi
{
    public class AileReisi : Oturan
    {
        public int AileNo { get; set; }

        public AileReisi(int oturanID, string ad, string soyad, string telefon, string tip, int daireID, int aileNo)
            : base(oturanID, ad, soyad, telefon, tip, daireID)
        {
            AileNo = aileNo;
        }

        public override string ToString()
        {
            return $"{base.ToString()},{AileNo}";
        }
    }
}
