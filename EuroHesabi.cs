namespace MevduatProje
{
    public class EuroHesabi : MevduatHesabi
    {
        public const decimal SabitFaizOrani = 0m;

        public static decimal DovizAlisKuru
        {
            get { return SabitKurlar.EuroAlisKuru; }
        }

        public static decimal DovizSatisKuru
        {
            get { return SabitKurlar.EuroSatisKuru; }
        }

        public EuroHesabi(int musteriId, decimal eurBakiye)
            : base(musteriId, "Euro", eurBakiye, SabitFaizOrani)
        {
        }

        public EuroHesabi(int id, int musteriId, string hesapNo, decimal eurBakiye, DateTime acilisTarihi)
            : base(id, musteriId, hesapNo, "Euro", eurBakiye, SabitFaizOrani, acilisTarihi)
        {
        }

        public override decimal FaizHesapla()
        {
            return 0m;
        }

        public static decimal EuroMiktariHesapla(decimal tlTutar)
        {
            if (tlTutar <= 0 || DovizAlisKuru <= 0)
            {
                return 0m;
            }

            return Math.Round(tlTutar / DovizAlisKuru, 2);
        }

        public static decimal SatisTlKarsiligiHesapla(decimal satilacakEur)
        {
            if (satilacakEur <= 0 || DovizSatisKuru <= 0)
            {
                return 0m;
            }

            return Math.Round(satilacakEur * DovizSatisKuru, 2);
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
                   "Güncel Bakiye: " + this.Bakiye.ToString("N2") + " EUR\n" +
                   "Faiz Oranı: %" + this.FaizOrani.ToString("N0") + "\n" +
                   "Açılış Tarihi: " + this.AcilisTarihi.ToString("dd.MM.yyyy") + "\n" +
                   "Alış Kuru: 1 EUR = " + DovizAlisKuru.ToString("N4") + " TL\n" +
                   "Satış (Bozdurma) Kuru: 1 EUR = " + DovizSatisKuru.ToString("N4") + " TL\n" +
                   "Güncel Bozdurma Karşılığı: " + bozdurmaTl.ToString("N2") + " TL";
        }
    }
}
