namespace MevduatProje
{
    public class DolarHesabi : MevduatHesabi
    {
        public const decimal SabitFaizOrani = 0m;

        public static decimal DovizAlisKuru
        {
            get { return SabitKurlar.DolarAlisKuru; }
        }

        public static decimal DovizSatisKuru
        {
            get { return SabitKurlar.DolarSatisKuru; }
        }

        public DolarHesabi(int musteriId, decimal usdBakiye)
            : base(musteriId, "Dolar", usdBakiye, SabitFaizOrani)
        {
        }

        public DolarHesabi(int id, int musteriId, string hesapNo, decimal usdBakiye, DateTime acilisTarihi)
            : base(id, musteriId, hesapNo, "Dolar", usdBakiye, SabitFaizOrani, acilisTarihi)
        {
        }

        public override decimal FaizHesapla()
        {
            return 0m;
        }

        public static decimal DolarMiktariHesapla(decimal tlTutar)
        {
            if (tlTutar <= 0 || DovizAlisKuru <= 0)
            {
                return 0m;
            }

            return Math.Round(tlTutar / DovizAlisKuru, 2);
        }

        public static decimal SatisTlKarsiligiHesapla(decimal satilacakUsd)
        {
            if (satilacakUsd <= 0 || DovizSatisKuru <= 0)
            {
                return 0m;
            }

            return Math.Round(satilacakUsd * DovizSatisKuru, 2);
        }

        public decimal SatisTlKarsiligiHesapla()
        {
            return SatisTlKarsiligiHesapla(this.Bakiye);
        }

        public override string BakiyeBilgisi()
        {
            decimal bozdurmaTl = this.SatisTlKarsiligiHesapla();

            return "Hesap No: " + this.HesapNo + "\n" +
                   "Hesap Türü: " + this.HesapTuru + "\n" +
                   "Güncel Bakiye: " + this.Bakiye.ToString("N2") + " USD\n" +
                   "Faiz Oranı: %" + this.FaizOrani.ToString("N0") + "\n" +
                   "Açılış Tarihi: " + this.AcilisTarihi.ToString("dd.MM.yyyy") + "\n" +
                   "Alış Kuru: 1 USD = " + DovizAlisKuru.ToString("N4") + " TL\n" +
                   "Satış (Bozdurma) Kuru: 1 USD = " + DovizSatisKuru.ToString("N4") + " TL\n" +
                   "Güncel Bozdurma Karşılığı: " + bozdurmaTl.ToString("N2") + " TL";
        }
    }
}
