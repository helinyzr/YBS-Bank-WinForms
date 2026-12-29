namespace MevduatProje
{
    public class FaizHesaplamaMotoru
    {
        public decimal Hesapla(decimal anapara, decimal faizOrani)
        {
            if (anapara <= 0 || faizOrani <= 0)
            {
                return 0m;
            }

            return Math.Round((anapara * faizOrani) / 100m, 2);
        }

        public decimal Hesapla(decimal anapara, decimal faizOrani, int vadeGun)
        {
            if (anapara <= 0 || faizOrani <= 0 || vadeGun <= 0)
            {
                return 0m;
            }

            return Math.Round((anapara * faizOrani * vadeGun) / 36000m, 2);
        }

        public decimal Hesapla(MevduatHesabi hesap)
        {
            if (hesap == null)
            {
                return 0m;
            }

            return hesap.FaizHesapla();
        }

        public decimal AylikKazancHesapla(decimal anapara, decimal faizOrani)
        {
            return Hesapla(anapara, faizOrani, 30);
        }

        public decimal YillikKazancHesapla(decimal anapara, decimal faizOrani)
        {
            return Hesapla(anapara, faizOrani);
        }
    }
}
