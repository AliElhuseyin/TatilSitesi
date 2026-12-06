
namespace TatilSitesiYonetimi
{
    public class Havuz : Mekan
    {
        public string Saat { get; set; }

        public Havuz(int mekanID, string ad, string tip, string saat)
            : base(mekanID, ad, tip)
        {
            Saat = saat;
        }

        public override string ToString()
        {
            return $"{base.ToString()},{Saat}";
        }
    }
}
