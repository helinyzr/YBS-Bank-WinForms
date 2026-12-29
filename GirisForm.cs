namespace MevduatProje
{
    public partial class GirisForm : Form
    {
        private VeritabaniYardimcisi veritabani = new VeritabaniYardimcisi();
        private HesapAcilisDogrulayici dogrulayici = new HesapAcilisDogrulayici();

        public GirisForm()
        {
            InitializeComponent();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            try
            {
                string tcNo = txtTcNo.Text.Trim();
                string sifre = txtSifre.Text.Trim();

                if (!dogrulayici.TcNoGecerliMi(tcNo))
                {
                    MessageBox.Show("Lütfen 11 haneli geçerli bir TC Kimlik No giriniz.",
                        "Geçersiz TC Kimlik No", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(sifre))
                {
                    MessageBox.Show("Lütfen şifrenizi giriniz.",
                        "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Musteri musteri = veritabani.MusteriGiris(tcNo, sifre);

                if (musteri == null)
                {
                    MessageBox.Show("TC Kimlik No veya Şifre hatalı!",
                        "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                HesabinizEkraniniAc(musteri);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş sırasında bir hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMusteriOl_Click(object sender, EventArgs e)
        {
            try
            {
                using (MusteriOlForm musteriOlForm = new MusteriOlForm())
                {
                    if (musteriOlForm.ShowDialog() == DialogResult.OK && musteriOlForm.KayitliMusteri != null)
                    {
                        HesabinizEkraniniAc(musteriOlForm.KayitliMusteri);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteri Ol ekranı açılırken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HesabinizEkraniniAc(Musteri musteri)
        {
            txtSifre.Clear();
            this.Hide();

            using (Form1 hesabinizForm = new Form1(musteri))
            {
                hesabinizForm.ShowDialog();
            }

            txtTcNo.Text = musteri.TcNo;
            this.Show();
        }
    }
}
