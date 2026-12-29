namespace MevduatProje
{
    public class VadesizHesap : MevduatHesabi
    {
        public const decimal SabitFaizOrani = 0m;
        public const decimal VarsayilanGunlukLimit = 20000m;

        private decimal gunlukCekimLimiti;

        public VadesizHesap(int musteriId, decimal bakiye, decimal gunlukCekimLimiti = VarsayilanGunlukLimit)
            : base(musteriId, "Vadesiz", bakiye, SabitFaizOrani)
        {
            this.GunlukCekimLimiti = gunlukCekimLimiti;
        }

        public VadesizHesap(int id, int musteriId, string hesapNo, decimal bakiye,
                            decimal gunlukCekimLimiti, DateTime acilisTarihi)
            : base(id, musteriId, hesapNo, "Vadesiz", bakiye, SabitFaizOrani, acilisTarihi)
        {
            this.GunlukCekimLimiti = gunlukCekimLimiti;
        }

        public decimal GunlukCekimLimiti
        {
            get { return gunlukCekimLimiti; }
            set { gunlukCekimLimiti = value < 0 ? 0m : value; }
        }

        public override decimal FaizHesapla()
        {
            return 0m;
        }

        public override void ParaCek(decimal tutar)
        {
            if (this.GunlukCekimLimiti > 0 && tutar > this.GunlukCekimLimiti)
            {
                throw new InvalidOperationException(
                    "Günlük çekim limiti aşıldı! Limit: " + this.GunlukCekimLimiti.ToString("N2") + " TL");
            }

            base.ParaCek(tutar);
        }

        public override string BakiyeBilgisi()
        {
            return base.BakiyeBilgisi() + "\n" +
                   "Günlük Çekim Limiti: " + this.GunlukCekimLimiti.ToString("N2") + " TL";
        }
    }
}
