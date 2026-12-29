namespace MevduatProje
{
    public abstract class MevduatHesabi : IHesapIslemleri
    {
        private int id;
        private int musteriId;
        private string hesapNo;
        private string hesapTuru;
        private decimal bakiye;
        private decimal faizOrani;
        private DateTime acilisTarihi;

        private static int hesapSayaci = 0;

        public MevduatHesabi(int musteriId, string hesapTuru, decimal bakiye, decimal faizOrani)
        {
            hesapSayaci++;

            this.MusteriId = musteriId;
            this.HesapTuru = hesapTuru;
            this.Bakiye = bakiye;
            this.FaizOrani = faizOrani;
            this.AcilisTarihi = DateTime.Now;
            this.HesapNo = "YBS" + DateTime.Now.ToString("yyMMddHHmmss") + hesapSayaci;
        }

        public MevduatHesabi(int id, int musteriId, string hesapNo, string hesapTuru,
                             decimal bakiye, decimal faizOrani, DateTime acilisTarihi)
            : this(musteriId, hesapTuru, bakiye, faizOrani)
        {
            this.Id = id;
            this.HesapNo = hesapNo;
            this.AcilisTarihi = acilisTarihi;
        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public int MusteriId
        {
            get { return musteriId; }
            set { musteriId = value; }
        }

        public string HesapNo
        {
            get { return hesapNo; }
            set { hesapNo = value; }
        }

        public string HesapTuru
        {
            get { return hesapTuru; }
            set { hesapTuru = value; }
        }

        public decimal Bakiye
        {
            get { return bakiye; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Bakiye sıfırdan küçük olamaz.");
                }
                bakiye = value;
            }
        }

        public decimal FaizOrani
        {
            get { return faizOrani; }
            set { faizOrani = value; }
        }

        public DateTime AcilisTarihi
        {
            get { return acilisTarihi; }
            set { acilisTarihi = value; }
        }

        public static int HesapSayaci
        {
            get { return hesapSayaci; }
        }

        public virtual void ParaYatir(decimal tutar)
        {
            if (tutar <= 0)
            {
                throw new ArgumentException("Yatırılacak tutar sıfırdan büyük olmalıdır.");
            }

            this.Bakiye = this.Bakiye + tutar;
        }

        public virtual void ParaCek(decimal tutar)
        {
            if (tutar <= 0)
            {
                throw new ArgumentException("Çekilecek tutar sıfırdan büyük olmalıdır.");
            }

            if (tutar > this.Bakiye)
            {
                throw new InvalidOperationException("Yetersiz bakiye! Mevcut bakiye: " + this.Bakiye.ToString("N2") + " TL");
            }

            this.Bakiye = this.Bakiye - tutar;
        }

        public virtual string BakiyeBilgisi()
        {
            return "Hesap No: " + this.HesapNo + "\n" +
                   "Hesap Türü: " + this.HesapTuru + "\n" +
                   "Güncel Bakiye: " + this.Bakiye.ToString("N2") + " TL\n" +
                   "Faiz Oranı: %" + this.FaizOrani.ToString("N0") + "\n" +
                   "Açılış Tarihi: " + this.AcilisTarihi.ToString("dd.MM.yyyy");
        }

        public abstract decimal FaizHesapla();
    }
}
