namespace MevduatProje
{
    public partial class MusteriOlForm : Form
    {
        private VeritabaniYardimcisi veritabani = new VeritabaniYardimcisi();
        private HesapAcilisDogrulayici dogrulayici = new HesapAcilisDogrulayici();
        private Musteri kayitliMusteri;

        public Musteri KayitliMusteri
        {
            get { return kayitliMusteri; }
        }

        public MusteriOlForm()
        {
            InitializeComponent();
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            try
            {
                string tcNo = txtTcNo.Text.Trim();
                string adSoyad = txtAdSoyad.Text.Trim();
                string sifre = txtSifre.Text.Trim();

                if (!SayiCevirici.DecimalCevir(txtAcilisBakiyesi.Text, out decimal acilisBakiyesi))
                {
                    MessageBox.Show("Lütfen geçerli bir açılış bakiyesi giriniz (Örn: 5000 veya 5000,50).",
                        "Geçersiz Tutar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!dogrulayici.MusteriOlDogrula(tcNo, adSoyad, sifre, acilisBakiyesi, out string hataMesaji))
                {
                    MessageBox.Show(hataMesaji, "Doğrulama Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (veritabani.TcNoVarMi(tcNo))
                {
                    MessageBox.Show("Bu TC Kimlik No ile zaten kayıtlı bir müşteri bulunmaktadır.",
                        "Kayıt Mevcut", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Musteri yeniMusteri = veritabani.MusteriEkle(tcNo, adSoyad, sifre);

                VadesizHesap ilkHesap = new VadesizHesap(yeniMusteri.Id, acilisBakiyesi);
                ilkHesap.Id = veritabani.HesapEkle(ilkHesap);

                MessageBox.Show(
                    "YBS Bank'a hoş geldiniz! Kaydınız tamamlandı.\n\n" +
                    "Ad Soyad: " + yeniMusteri.AdSoyad + "\n" +
                    "TC Kimlik No: " + yeniMusteri.TcNo + "\n" +
                    "Otomatik Müşteri Numaranız: " + yeniMusteri.MusteriNo + "\n" +
                    "İlk Hesap Türü: Vadesiz (%0 Faiz)\n" +
                    "Açılış Bakiyesi: " + ilkHesap.Bakiye.ToString("N2") + " TL",
                    "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.kayitliMusteri = yeniMusteri;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında bir hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVazgec_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
