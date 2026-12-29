namespace MevduatProje
{
    public partial class HesapOlusturForm : Form
    {
        private Musteri aktifMusteri;
        private VeritabaniYardimcisi veritabani = new VeritabaniYardimcisi();
        private HesapAcilisDogrulayici dogrulayici = new HesapAcilisDogrulayici();
        private FaizHesaplamaMotoru faizMotoru = new FaizHesaplamaMotoru();

        public HesapOlusturForm(Musteri musteri)
        {
            InitializeComponent();
            this.aktifMusteri = musteri;
            cmbHesapTuru.SelectedIndex = 0;
            cmbVadeGun.SelectedIndex = 0;
            HesapTuruArayuzunuGuncelle();
        }

        private void cmbHesapTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            HesapTuruArayuzunuGuncelle();
        }

        private void cmbVadeGun_SelectedIndexChanged(object sender, EventArgs e)
        {
            CanliKazancGuncelle();
        }

        private void txtAcilisBakiyesi_TextChanged(object sender, EventArgs e)
        {
            CanliKazancGuncelle();
        }

        private string SeciliHesapTurunuAl()
        {
            if (cmbHesapTuru.SelectedItem != null)
            {
                return cmbHesapTuru.SelectedItem.ToString();
            }
            return "Vadesiz";
        }

        private void HesapTuruArayuzunuGuncelle()
        {
            string secilenTur = SeciliHesapTurunuAl();

            if (secilenTur == "Vadeli")
            {
                lblFaizBilgi.Text = "Faiz Oranı: %7 (Sabit Vadeli Faizi - 360 Gün Esası)";
                lblAcilisBakiyesi.Text = "Açılış Bakiyesi - TL (En az 5.000 TL):";
                txtAcilisBakiyesi.PlaceholderText = "Örn: 5000";
                cmbVadeGun.Enabled = true;
            }
            else if (secilenTur == "Dolar")
            {
                lblFaizBilgi.Text = "Faiz Oranı: %0  |  Alış Kuru: 1 USD = " + DolarHesabi.DovizAlisKuru.ToString("N4") + " TL";
                lblAcilisBakiyesi.Text = "Açılış Bakiyesi - TL (En az 1.000 TL):";
                txtAcilisBakiyesi.PlaceholderText = "Örn: 1000";
                cmbVadeGun.Enabled = false;
            }
            else if (secilenTur == "Euro")
            {
                lblFaizBilgi.Text = "Faiz Oranı: %0  |  Alış Kuru: 1 EUR = " + EuroHesabi.DovizAlisKuru.ToString("N4") + " TL";
                lblAcilisBakiyesi.Text = "Açılış Bakiyesi - TL (En az 1.000 TL):";
                txtAcilisBakiyesi.PlaceholderText = "Örn: 1000";
                cmbVadeGun.Enabled = false;
            }
            else if (secilenTur == "Altin")
            {
                lblFaizBilgi.Text = "Faiz Oranı: %0  |  Alış Kuru: 1 gr Altın = " + AltinHesabi.AltinAlisKuru.ToString("N2") + " TL";
                lblAcilisBakiyesi.Text = "Açılış Bakiyesi - TL (En az 1.000 TL):";
                txtAcilisBakiyesi.PlaceholderText = "Örn: 1000";
                cmbVadeGun.Enabled = false;
            }
            else
            {
                lblFaizBilgi.Text = "Faiz Oranı: %0 (Sabit Vadesiz Faizi)";
                lblAcilisBakiyesi.Text = "Açılış Bakiyesi - TL (En az 5.000 TL):";
                txtAcilisBakiyesi.PlaceholderText = "Örn: 5000";
                cmbVadeGun.Enabled = false;
            }

            CanliKazancGuncelle();
        }

        private void CanliKazancGuncelle()
        {
            string secilenTur = SeciliHesapTurunuAl();

            if (secilenTur == "Vadesiz")
            {
                lblKazancOzeti.Text = "Vadesiz hesapta sabit %0 faiz uygulanır.\nFaiz Kazancı: 0,00 TL";
                return;
            }

            if (secilenTur == "Dolar" || secilenTur == "Euro" || secilenTur == "Altin")
            {
                if (!SayiCevirici.DecimalCevir(txtAcilisBakiyesi.Text, out decimal tlTutar) || tlTutar <= 0)
                {
                    lblKazancOzeti.Text = "Yaklaşık alınan miktarı görmek için tutar giriniz (En az 1.000 TL).";
                    return;
                }

                if (secilenTur == "Dolar")
                {
                    decimal usdMiktar = DolarHesabi.DolarMiktariHesapla(tlTutar);
                    lblKazancOzeti.Text =
                        "Alış Kuru: " + DolarHesabi.DovizAlisKuru.ToString("N4") + " TL  |  Satış: " + DolarHesabi.DovizSatisKuru.ToString("N4") + " TL\n" +
                        "Yaklaşık Alınan Miktar: " + usdMiktar.ToString("N2") + " USD\n" +
                        "Faiz Oranı: %0 (Faiz Kazancı: 0,00 TL)";
                }
                else if (secilenTur == "Euro")
                {
                    decimal eurMiktar = EuroHesabi.EuroMiktariHesapla(tlTutar);
                    lblKazancOzeti.Text =
                        "Alış Kuru: " + EuroHesabi.DovizAlisKuru.ToString("N4") + " TL  |  Satış: " + EuroHesabi.DovizSatisKuru.ToString("N4") + " TL\n" +
                        "Yaklaşık Alınan Miktar: " + eurMiktar.ToString("N2") + " EUR\n" +
                        "Faiz Oranı: %0 (Faiz Kazancı: 0,00 TL)";
                }
                else
                {
                    decimal gramAltin = AltinHesabi.GramAltinHesapla(tlTutar);
                    lblKazancOzeti.Text =
                        "Alış Kuru: " + AltinHesabi.AltinAlisKuru.ToString("N2") + " TL  |  Satış: " + AltinHesabi.AltinSatisKuru.ToString("N2") + " TL\n" +
                        "Yaklaşık Alınan Miktar: " + gramAltin.ToString("N2") + " gr Altın\n" +
                        "Faiz Oranı: %0 (Faiz Kazancı: 0,00 TL)";
                }

                return;
            }

            if (!SayiCevirici.DecimalCevir(txtAcilisBakiyesi.Text, out decimal anapara) || anapara <= 0)
            {
                lblKazancOzeti.Text = "Tahmini kazançları görmek için açılış bakiyesi giriniz (En az 5.000 TL).";
                return;
            }

            int vadeGun = 30;
            if (cmbVadeGun.SelectedItem != null)
            {
                SayiCevirici.TamSayiCevir(cmbVadeGun.SelectedItem.ToString(), out vadeGun);
            }

            decimal vadeKazanci = faizMotoru.Hesapla(anapara, VadeliHesap.SabitFaizOrani, vadeGun);
            decimal aylikKazanc = faizMotoru.AylikKazancHesapla(anapara, VadeliHesap.SabitFaizOrani);
            decimal yillikKazanc = faizMotoru.YillikKazancHesapla(anapara, VadeliHesap.SabitFaizOrani);

            lblKazancOzeti.Text =
                "Seçilen Vade Kazancı (" + vadeGun + " Gün): " + vadeKazanci.ToString("N2") + " TL\n" +
                "Aylık Kazanç (30 Gün): " + aylikKazanc.ToString("N2") + " TL\n" +
                "Yıllık Kazanç (360 Gün): " + yillikKazanc.ToString("N2") + " TL";
        }

        private void btnOlustur_Click(object sender, EventArgs e)
        {
            try
            {
                string hesapTuru = SeciliHesapTurunuAl();

                if (!SayiCevirici.DecimalCevir(txtAcilisBakiyesi.Text, out decimal acilisBakiyesi))
                {
                    MessageBox.Show("Lütfen geçerli bir açılış bakiyesi giriniz (Örn: 5000 veya 5000,50).",
                        "Geçersiz Tutar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int vadeGun = 0;
                if (hesapTuru == "Vadeli")
                {
                    if (cmbVadeGun.SelectedItem == null || !SayiCevirici.TamSayiCevir(cmbVadeGun.SelectedItem.ToString(), out vadeGun))
                    {
                        MessageBox.Show("Lütfen listeden bir vade süresi seçiniz.",
                            "Geçersiz Vade", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                if (!dogrulayici.YeniHesapDogrula(hesapTuru, acilisBakiyesi, vadeGun, out string hataMesaji))
                {
                    MessageBox.Show(hataMesaji, "Doğrulama Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MevduatHesabi yeniHesap;

                if (hesapTuru == "Vadeli")
                {
                    MevduatHesabi anaHesap = veritabani.AnaHesapGetir(aktifMusteri.Id);

                    if (anaHesap == null || anaHesap.Bakiye < acilisBakiyesi)
                    {
                        string anaBakiyeBilgi = anaHesap != null ? anaHesap.Bakiye.ToString("N2") + " TL" : "0,00 TL";

                        MessageBox.Show(
                            "Vadeli hesap açılışı için ana hesap bakiyesi yetersiz!\n\n" +
                            "Ana Hesap Bakiyesi: " + anaBakiyeBilgi + "\n" +
                            "İstenen Açılış Tutarı: " + acilisBakiyesi.ToString("N2") + " TL",
                            "Yetersiz Bakiye", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    anaHesap.Bakiye = anaHesap.Bakiye - acilisBakiyesi;
                    veritabani.BakiyeGuncelle(anaHesap.Id, anaHesap.Bakiye);

                    VadeliHesap vadeliHesap = new VadeliHesap(aktifMusteri.Id, acilisBakiyesi, vadeGun);
                    vadeliHesap.Id = veritabani.HesapEkle(vadeliHesap);
                    yeniHesap = vadeliHesap;

                    MessageBox.Show(
                        "Yeni Vadeli hesabınız ana hesabınızdan aktarım ile başarıyla açıldı!\n\n" +
                        "Yeni Hesap No: " + vadeliHesap.HesapNo + "\n" +
                        "Açılış Bakiyesi: " + vadeliHesap.Bakiye.ToString("N2") + " TL\n" +
                        "Vade Süresi: " + vadeliHesap.VadeGun + " Gün (%7 Sabit Faiz)\n" +
                        "Seçilen Vade Kazancı: " + vadeliHesap.FaizHesapla().ToString("N2") + " TL\n" +
                        "Aylık Kazanç (30 Gün): " + vadeliHesap.AylikKazancHesapla().ToString("N2") + " TL\n" +
                        "Yıllık Kazanç (360 Gün): " + vadeliHesap.YillikKazancHesapla().ToString("N2") + " TL\n" +
                        "Ana Hesap Kalan Bakiye: " + anaHesap.Bakiye.ToString("N2") + " TL",
                        "Vadeli Hesap Oluşturuldu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (hesapTuru == "Dolar" || hesapTuru == "Euro" || hesapTuru == "Altin")
                {
                    MevduatHesabi anaHesap = veritabani.AnaHesapGetir(aktifMusteri.Id);

                    if (anaHesap == null || anaHesap.HesapTuru != "Vadesiz")
                    {
                        MessageBox.Show(
                            "Bu işlemi gerçekleştirmek için aktif bir ana Vadesiz hesabınız bulunmalıdır.",
                            "Ana Vadesiz Hesap Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (anaHesap.Bakiye < acilisBakiyesi)
                    {
                        MessageBox.Show(
                            hesapTuru + " hesabı açılışı için ana Vadesiz hesap bakiyesi yetersiz!\n\n" +
                            "Ana Vadesiz Hesap Bakiyesi: " + anaHesap.Bakiye.ToString("N2") + " TL\n" +
                            "İstenen Açılış Tutarı: " + acilisBakiyesi.ToString("N2") + " TL",
                            "Yetersiz Bakiye", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    anaHesap.Bakiye = anaHesap.Bakiye - acilisBakiyesi;
                    veritabani.BakiyeGuncelle(anaHesap.Id, anaHesap.Bakiye);

                    string alinanMiktarBilgi = "";

                    if (hesapTuru == "Dolar")
                    {
                        decimal alinanUsd = DolarHesabi.DolarMiktariHesapla(acilisBakiyesi);
                        DolarHesabi dolarHesabi = new DolarHesabi(aktifMusteri.Id, alinanUsd);
                        dolarHesabi.Id = veritabani.HesapEkle(dolarHesabi);
                        yeniHesap = dolarHesabi;
                        alinanMiktarBilgi = alinanUsd.ToString("N2") + " USD (Alış Kuru: " + DolarHesabi.DovizAlisKuru.ToString("N4") + " TL)";
                    }
                    else if (hesapTuru == "Euro")
                    {
                        decimal alinanEur = EuroHesabi.EuroMiktariHesapla(acilisBakiyesi);
                        EuroHesabi euroHesabi = new EuroHesabi(aktifMusteri.Id, alinanEur);
                        euroHesabi.Id = veritabani.HesapEkle(euroHesabi);
                        yeniHesap = euroHesabi;
                        alinanMiktarBilgi = alinanEur.ToString("N2") + " EUR (Alış Kuru: " + EuroHesabi.DovizAlisKuru.ToString("N4") + " TL)";
                    }
                    else
                    {
                        decimal alinanGram = AltinHesabi.GramAltinHesapla(acilisBakiyesi);
                        AltinHesabi altinHesabi = new AltinHesabi(aktifMusteri.Id, alinanGram);
                        altinHesabi.Id = veritabani.HesapEkle(altinHesabi);
                        yeniHesap = altinHesabi;
                        alinanMiktarBilgi = alinanGram.ToString("N2") + " gr Altın (Alış Kuru: " + AltinHesabi.AltinAlisKuru.ToString("N2") + " TL)";
                    }

                    MessageBox.Show(
                        "Yeni " + yeniHesap.HesapTuru + " hesabınız ana Vadesiz hesabınızdan aktarım ile başarıyla açıldı!\n\n" +
                        "Yeni Hesap No: " + yeniHesap.HesapNo + "\n" +
                        "Hesap Türü: " + yeniHesap.HesapTuru + " (%0 Sabit Faiz)\n" +
                        "Ödenen TL Tutarı: " + acilisBakiyesi.ToString("N2") + " TL\n" +
                        "Hesaba Geçen Miktar: " + alinanMiktarBilgi + "\n" +
                        "Ana Vadesiz Hesap Kalan Bakiye: " + anaHesap.Bakiye.ToString("N2") + " TL",
                        yeniHesap.HesapTuru + " Hesabı Oluşturuldu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    yeniHesap = new VadesizHesap(aktifMusteri.Id, acilisBakiyesi);
                    yeniHesap.Id = veritabani.HesapEkle(yeniHesap);

                    MessageBox.Show(
                        "Yeni hesabınız başarıyla açıldı!\n\n" +
                        "Hesap No: " + yeniHesap.HesapNo + "\n" +
                        "Hesap Türü: " + yeniHesap.HesapTuru + " (%" + yeniHesap.FaizOrani.ToString("N0") + ")\n" +
                        "Açılış Bakiyesi: " + yeniHesap.Bakiye.ToString("N2") + " TL",
                        "Hesap Oluşturuldu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hesap oluşturulurken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
