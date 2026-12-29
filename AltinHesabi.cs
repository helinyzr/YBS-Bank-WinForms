namespace MevduatProje
{
    public class AltinHesabi : MevduatHesabi
    {
        public const decimal SabitFaizOrani = 0m;

        public static decimal AltinAlisKuru
        {
            get { return SabitKurlar.AltinAlisKuru; }
        }

        public static decimal AltinSatisKuru
        {
            get { return SabitKurlar.AltinSatisKuru; }
        }

        public AltinHesabi(int musteriId, decimal gramBakiye)
            : base(musteriId, "Altin", gramBakiye, SabitFaizOrani)
        {
        }

        public AltinHesabi(int id, int musteriId, string hesapNo, decimal gramBakiye, DateTime acilisTarihi)
            : base(id, musteriId, hesapNo, "Altin", gramBakiye, SabitFaizOrani, acilisTarihi)
        {
        }

        public override decimal FaizHesapla()
        {
            return 0m;
        }

        public static decimal GramAltinHesapla(decimal tlTutar)
        {
            if (tlTutar <= 0 || AltinAlisKuru <= 0)
            {
                return 0m;
            }

            return Math.Round(tlTutar / AltinAlisKuru, 2);
        }

        public static decimal SatisTlKarsiligiHesapla(decimal satilacakGram)
        {
            if (satilacakGram <= 0 || AltinSatisKuru <= 0)
            {
                return 0m;
            }

            return Math.Round(satilacakGram * AltinSatisKuru, 2);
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
                   "Güncel Bakiye: " + this.Bakiye.ToString("N2") + " gr Altın\n" +
                   "Faiz Oranı: %" + this.FaizOrani.ToString("N0") + "\n" +
                   "Açılış Tarihi: " + this.AcilisTarihi.ToString("dd.MM.yyyy") + "\n" +
                   "Alış Kuru: 1 gr Altın = " + AltinAlisKuru.ToString("N2") + " TL\n" +
                   "Satış (Bozdurma) Kuru: 1 gr Altın = " + AltinSatisKuru.ToString("N2") + " TL\n" +
                   "Güncel Bozdurma Karşılığı: " + bozdurmaTl.ToString("N2") + " TL";
        }
    }
}
