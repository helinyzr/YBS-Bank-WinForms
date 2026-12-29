namespace MevduatProje
{
    public class Musteri
    {
        private int id;
        private string tcNo;
        private string musteriNo;
        private string sifre;
        private string adSoyad;

        public Musteri()
        {
        }

        public Musteri(int id, string tcNo, string musteriNo, string sifre, string adSoyad)
        {
            this.Id = id;
            this.TcNo = tcNo;
            this.MusteriNo = musteriNo;
            this.Sifre = sifre;
            this.AdSoyad = adSoyad;
        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string TcNo
        {
            get { return tcNo; }
            set { tcNo = value; }
        }

        public string MusteriNo
        {
            get { return musteriNo; }
            set { musteriNo = value; }
        }

        public string Sifre
        {
            get { return sifre; }
            set { sifre = value; }
        }

        public string AdSoyad
        {
            get { return adSoyad; }
            set { adSoyad = value; }
        }
    }
}
