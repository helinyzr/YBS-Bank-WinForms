namespace MevduatProje
{
    public class VadeliHesap : MevduatHesabi
    {
        public const decimal SabitFaizOrani = 7m;

        private int vadeGun;

        public VadeliHesap(int musteriId, decimal bakiye, int vadeGun)
            : base(musteriId, "Vadeli", bakiye, SabitFaizOrani)
        {
            this.VadeGun = vadeGun;
        }

        public VadeliHesap(int id, int musteriId, string hesapNo, decimal bakiye,
                           int vadeGun, DateTime acilisTarihi)
            : base(id, musteriId, hesapNo, "Vadeli", bakiye, SabitFaizOrani, acilisTarihi)
        {
            this.VadeGun = vadeGun;
        }

        public int VadeGun
        {
            get { return vadeGun; }
            set
            {
                if (value < 1)
                {
                    throw new ArgumentException("Vade süresi en az 1 gün olmalıdır.");
                }
                vadeGun = value;
            }
        }

        public override decimal FaizHesapla()
        {
            decimal getiri = (this.Bakiye * this.FaizOrani * this.VadeGun) / 36000m;
            return Math.Round(getiri, 2);
        }

        public decimal AylikKazancHesapla()
        {
            decimal getiri = (this.Bakiye * this.FaizOrani * 30) / 36000m;
            return Math.Round(getiri, 2);
        }

        public decimal YillikKazancHesapla()
        {
            decimal getiri = (this.Bakiye * this.FaizOrani) / 100m;
            return Math.Round(getiri, 2);
        }

        public override void ParaCek(decimal tutar)
        {
            DateTime vadeBitis = this.AcilisTarihi.AddDays(this.VadeGun);

            if (DateTime.Now < vadeBitis)
            {
                throw new InvalidOperationException(
                    "Vadeli hesaptan vade dolmadan para çekilemez!\n" +
                    "Vade Bitiş Tarihi: " + vadeBitis.ToString("dd.MM.yyyy"));
            }

            base.ParaCek(tutar);
        }

        public override string BakiyeBilgisi()
        {
            decimal vadeKazanci = this.FaizHesapla();
            decimal aylikKazanc = this.AylikKazancHesapla();
            decimal yillikKazanc = this.YillikKazancHesapla();
            decimal vadeSonuToplam = this.Bakiye + vadeKazanci;

            return base.BakiyeBilgisi() + "\n" +
                   "Vade Günü: " + this.VadeGun + " Gün\n" +
                   "Seçilen Vade Kazancı: " + vadeKazanci.ToString("N2") + " TL\n" +
                   "Aylık Kazanç (30 Gün): " + aylikKazanc.ToString("N2") + " TL\n" +
                   "Yıllık Kazanç (360 Gün): " + yillikKazanc.ToString("N2") + " TL\n" +
                   "Vade Sonu Toplam: " + vadeSonuToplam.ToString("N2") + " TL";
        }
    }
}
