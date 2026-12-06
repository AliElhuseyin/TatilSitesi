namespace TatilSitesiYonetimi
{
    public class Fitness : Mekan
    {
        public string Saat { get; set; }

        public Fitness(int mekanID, string ad, string tip, string saat)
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
