namespace MevduatProje
{
    public partial class Form1 : Form
    {
        private Musteri aktifMusteri;
        private VeritabaniYardimcisi veritabani = new VeritabaniYardimcisi();
        private FaizHesaplamaMotoru faizMotoru = new FaizHesaplamaMotoru();
        private List<MevduatHesabi> musteriHesaplari = new List<MevduatHesabi>();

        public Form1()
        {
            InitializeComponent();
        }

        public Form1(Musteri musteri) : this()
        {
            this.aktifMusteri = musteri;
            lblMusteriBilgi.Text = "Hoş Geldiniz, " + aktifMusteri.AdSoyad + "  |  Müşteri No: " + aktifMusteri.MusteriNo;
            TabloSutunlariniHazirla();
            HesaplariYenile();
        }

        private void TabloSutunlariniHazirla()
        {
            dgvHesaplar.Columns.Clear();
            dgvHesaplar.AutoGenerateColumns = false;

            dgvHesaplar.Columns.Add("Id", "Id");
            dgvHesaplar.Columns["Id"].Visible = false;

            dgvHesaplar.Columns.Add("HesapNo", "Hesap No");
            dgvHesaplar.Columns.Add("HesapTuru", "Hesap Türü");
            dgvHesaplar.Columns.Add("Bakiye", "Güncel Bakiye");
            dgvHesaplar.Columns.Add("FaizOrani", "Faiz");
            dgvHesaplar.Columns.Add("VadeGun", "Vade (Gün)");
            dgvHesaplar.Columns.Add("GunlukLimit", "Günlük Limit");
            dgvHesaplar.Columns.Add("AcilisTarihi", "Açılış Tarihi");
        }

        private string HesapBirimiGetir(MevduatHesabi hesap)
        {
            if (hesap is DolarHesabi)
            {
                return "USD";
            }
            else if (hesap is EuroHesabi)
            {
                return "EUR";
            }
            else if (hesap is AltinHesabi)
            {
                return "gr Altın";
            }
            else
            {
                return "TL";
            }
        }

        private void HesaplariYenile(int seciliHesapId = 0)
        {
            try
            {
                if (aktifMusteri == null)
                {
                    return;
                }

                musteriHesaplari = veritabani.MusteriHesaplariniGetir(aktifMusteri.Id);
                dgvHesaplar.Rows.Clear();

                decimal toplamBakiye = 0m;

                foreach (MevduatHesabi hesap in musteriHesaplari)
                {
                    int vadeGun = 0;
                    decimal gunlukLimit = 0m;
                    string birim = HesapBirimiGetir(hesap);

                    if (hesap is VadeliHesap)
                    {
                        vadeGun = ((VadeliHesap)hesap).VadeGun;
                    }
                    else if (hesap is VadesizHesap)
                    {
                        gunlukLimit = ((VadesizHesap)hesap).GunlukCekimLimiti;
                    }

                    dgvHesaplar.Rows.Add(
                        hesap.Id,
                        hesap.HesapNo,
                        hesap.HesapTuru,
                        hesap.Bakiye.ToString("N2") + " " + birim,
                        "%" + hesap.FaizOrani.ToString("N0"),
                        vadeGun > 0 ? vadeGun + " Gün" : "-",
                        gunlukLimit > 0 ? gunlukLimit.ToString("N2") + " TL" : "-",
                        hesap.AcilisTarihi.ToString("dd.MM.yyyy")
                    );

                    if (hesap is DolarHesabi)
                    {
                        toplamBakiye += ((DolarHesabi)hesap).SatisTlKarsiligiHesapla();
                    }
                    else if (hesap is EuroHesabi)
                    {
                        toplamBakiye += ((EuroHesabi)hesap).SatisTlKarsiligiHesapla();
                    }
                    else if (hesap is AltinHesabi)
                    {
                        toplamBakiye += ((AltinHesabi)hesap).SatisTlKarsiligiHesapla();
                    }
                    else
                    {
                        toplamBakiye += hesap.Bakiye;
                    }
                }

                lblToplamBakiye.Text = "Toplam Bakiye (TL): " + toplamBakiye.ToString("N2") + " TL";

                if (dgvHesaplar.Rows.Count > 0)
                {
                    int secilecekIndex = 0;

                    if (seciliHesapId > 0)
                    {
                        for (int i = 0; i < dgvHesaplar.Rows.Count; i++)
                        {
                            if (Convert.ToInt32(dgvHesaplar.Rows[i].Cells["Id"].Value) == seciliHesapId)
                            {
                                secilecekIndex = i;
                                break;
                            }
                        }
                    }

                    dgvHesaplar.ClearSelection();
                    dgvHesaplar.Rows[secilecekIndex].Selected = true;
                    SeciliHesapKartiniGuncelle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hesaplar yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private MevduatHesabi SeciliHesabiGetir()
        {
            if (dgvHesaplar.SelectedRows.Count == 0)
            {
                return null;
            }

            int seciliId = Convert.ToInt32(dgvHesaplar.SelectedRows[0].Cells["Id"].Value);
            return veritabani.HesapGetir(seciliId);
        }

        private void SeciliHesapKartiniGuncelle()
        {
            if (dgvHesaplar.SelectedRows.Count == 0)
            {
                btnSat.Visible = false;
                return;
            }

            int seciliId = Convert.ToInt32(dgvHesaplar.SelectedRows[0].Cells["Id"].Value);

            foreach (MevduatHesabi hesap in musteriHesaplari)
            {
                if (hesap.Id == seciliId)
                {
                    string birim = HesapBirimiGetir(hesap);

                    lblSeciliTur.Text = hesap.HesapTuru.ToUpper() + " HESAP  (%" + hesap.FaizOrani.ToString("N0") + " Faiz)";
                    lblSeciliHesapNo.Text = "Hesap No: " + hesap.HesapNo;
                    lblSeciliBakiye.Text = hesap.Bakiye.ToString("N2") + " " + birim;

                    if (hesap.HesapTuru == "Dolar" || hesap.HesapTuru == "Euro" || hesap.HesapTuru == "Altin")
                    {
                        btnSat.Visible = true;
                        lblTutar.Text = "Tutar (Yatır: TL  |  Sat: " + birim + "):";
                        lblBilgiNotu.Text = "Not: Para Yatır'da girilen TL alış kurundan " + birim + "'e çevrilir. Sat (Bozdur)'da girilen " + birim + " satış kurundan TL'ye çevrilir.";
                    }
                    else
                    {
                        btnSat.Visible = false;
                        lblTutar.Text = "İşlem Tutarı (TL):";
                        lblBilgiNotu.Text = "Not: Vadeli hesaba para yatırılırken ana hesabınızın bakiyesi kontrol edilir ve yeterliyse ana hesaptan aktarılır.";
                    }

                    break;
                }
            }
        }

        private void dgvHesaplar_SelectionChanged(object sender, EventArgs e)
        {
            SeciliHesapKartiniGuncelle();
        }

        private bool TutariOku(out decimal tutar)
        {
            if (!SayiCevirici.DecimalCevir(txtTutar.Text, out tutar) || tutar <= 0)
            {
                MessageBox.Show("Lütfen sıfırdan büyük geçerli bir tutar giriniz (Örn: 1000 veya 1000,50).",
                    "Geçersiz Tutar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnParaYatir_Click(object sender, EventArgs e)
        {
            try
            {
                MevduatHesabi seciliHesap = SeciliHesabiGetir();
                if (seciliHesap == null)
                {
                    MessageBox.Show("Lütfen tablodan bir hesap seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!TutariOku(out decimal tutar))
                {
                    return;
                }

                if (seciliHesap is VadeliHesap)
                {
                    VadeliHesabaAktar(seciliHesap, tutar);
                    return;
                }

                if (seciliHesap is DolarHesabi || seciliHesap is EuroHesabi || seciliHesap is AltinHesabi)
                {
                    DovizAltinHesabinaTlYatir(seciliHesap, tutar);
                    return;
                }

                seciliHesap.ParaYatir(tutar);
                veritabani.BakiyeGuncelle(seciliHesap.Id, seciliHesap.Bakiye);

                txtTutar.Clear();
                HesaplariYenile(seciliHesap.Id);

                string birim = HesapBirimiGetir(seciliHesap);
                MessageBox.Show(
                    tutar.ToString("N2") + " " + birim + " hesabınıza yatırıldı.\n" +
                    "Yeni Bakiye: " + seciliHesap.Bakiye.ToString("N2") + " " + birim,
                    "Para Yatırma Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Para yatırma işlemi sırasında hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DovizAltinHesabinaTlYatir(MevduatHesabi hedefHesap, decimal tlTutar)
        {
            MevduatHesabi anaHesap = veritabani.AnaHesapGetir(aktifMusteri.Id);

            if (anaHesap == null || anaHesap.HesapTuru != "Vadesiz")
            {
                MessageBox.Show("Bu işlem için aktif bir ana Vadesiz hesabınız bulunmalıdır.",
                    "Ana Vadesiz Hesap Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (anaHesap.Bakiye < tlTutar)
            {
                MessageBox.Show(
                    hedefHesap.HesapTuru + " hesabına yatırım için ana Vadesiz hesap bakiyesi yetersiz!\n\n" +
                    "Ana Vadesiz Hesap Bakiyesi: " + anaHesap.Bakiye.ToString("N2") + " TL\n" +
                    "Yatırılmak İstenen Tutar: " + tlTutar.ToString("N2") + " TL",
                    "Yetersiz Bakiye", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal alinanMiktar = 0m;
            string birim = HesapBirimiGetir(hedefHesap);
            string kurBilgisi = "";

            if (hedefHesap is DolarHesabi)
            {
                alinanMiktar = DolarHesabi.DolarMiktariHesapla(tlTutar);
                kurBilgisi = "1 USD = " + DolarHesabi.DovizAlisKuru.ToString("N4") + " TL";
            }
            else if (hedefHesap is EuroHesabi)
            {
                alinanMiktar = EuroHesabi.EuroMiktariHesapla(tlTutar);
                kurBilgisi = "1 EUR = " + EuroHesabi.DovizAlisKuru.ToString("N4") + " TL";
            }
            else if (hedefHesap is AltinHesabi)
            {
                alinanMiktar = AltinHesabi.GramAltinHesapla(tlTutar);
                kurBilgisi = "1 gr Altın = " + AltinHesabi.AltinAlisKuru.ToString("N2") + " TL";
            }

            if (alinanMiktar <= 0)
            {
                MessageBox.Show("Girilen TL tutarı en az 0,01 " + birim + " almak için yetersizdir.",
                    "Yetersiz Tutar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            anaHesap.Bakiye = anaHesap.Bakiye - tlTutar;
            hedefHesap.ParaYatir(alinanMiktar);

            veritabani.BakiyeGuncelle(anaHesap.Id, anaHesap.Bakiye);
            veritabani.BakiyeGuncelle(hedefHesap.Id, hedefHesap.Bakiye);

            txtTutar.Clear();
            HesaplariYenile(hedefHesap.Id);

            MessageBox.Show(
                tlTutar.ToString("N2") + " TL ana Vadesiz hesabınızdan düşülerek " + hedefHesap.HesapTuru + " hesabınıza aktarıldı.\n\n" +
                "Uygulanan Alış Kuru: " + kurBilgisi + "\n" +
                "Hesaba Eklenen Miktar: " + alinanMiktar.ToString("N2") + " " + birim + "\n" +
                hedefHesap.HesapTuru + " Hesabı Yeni Bakiye: " + hedefHesap.Bakiye.ToString("N2") + " " + birim + "\n" +
                "Ana Vadesiz Hesap Kalan Bakiye: " + anaHesap.Bakiye.ToString("N2") + " TL",
                "Alım İşlemi Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnParaCek_Click(object sender, EventArgs e)
        {
            try
            {
                MevduatHesabi seciliHesap = SeciliHesabiGetir();
                if (seciliHesap == null)
                {
                    MessageBox.Show("Lütfen tablodan bir hesap seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!TutariOku(out decimal tutar))
                {
                    return;
                }

                seciliHesap.ParaCek(tutar);
                veritabani.BakiyeGuncelle(seciliHesap.Id, seciliHesap.Bakiye);

                txtTutar.Clear();
                HesaplariYenile(seciliHesap.Id);

                string birim = HesapBirimiGetir(seciliHesap);
                MessageBox.Show(
                    tutar.ToString("N2") + " " + birim + " hesabınızdan çekildi.\n" +
                    "Kalan Bakiye: " + seciliHesap.Bakiye.ToString("N2") + " " + birim,
                    "Para Çekme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "İşlem Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnVadeliYatir_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TutariOku(out decimal tutar))
                {
                    return;
                }

                MevduatHesabi seciliHesap = SeciliHesabiGetir();
                MevduatHesabi hedefVadeli = null;

                if (seciliHesap is VadeliHesap)
                {
                    hedefVadeli = seciliHesap;
                }
                else
                {
                    foreach (MevduatHesabi hesap in musteriHesaplari)
                    {
                        if (hesap is VadeliHesap)
                        {
                            hedefVadeli = veritabani.HesapGetir(hesap.Id);
                            break;
                        }
                    }
                }

                if (hedefVadeli == null)
                {
                    MessageBox.Show("Vadeli hesabınız bulunmamaktadır. Önce 'Hesap Oluştur' ile Vadeli hesap açınız.",
                        "Vadeli Hesap Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                VadeliHesabaAktar(hedefVadeli, tutar);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Vadeli hesaba para yatırma sırasında hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void VadeliHesabaAktar(MevduatHesabi hedefVadeli, decimal tutar)
        {
            MevduatHesabi anaHesap = veritabani.AnaHesapGetir(aktifMusteri.Id);

            if (anaHesap == null || anaHesap.Bakiye < tutar)
            {
                string anaBakiyeBilgi = anaHesap != null ? anaHesap.Bakiye.ToString("N2") + " TL" : "0,00 TL";

                MessageBox.Show(
                    "Vadeli hesap için ana hesap limiti yetersiz.\n\n" +
                    "Ana Hesap Bakiyesi: " + anaBakiyeBilgi + "\n" +
                    "Yatırılmak İstenen Tutar: " + tutar.ToString("N2") + " TL",
                    "Yetersiz Limit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (anaHesap.Id != hedefVadeli.Id)
            {
                anaHesap.Bakiye = anaHesap.Bakiye - tutar;
                hedefVadeli.ParaYatir(tutar);

                veritabani.BakiyeGuncelle(anaHesap.Id, anaHesap.Bakiye);
                veritabani.BakiyeGuncelle(hedefVadeli.Id, hedefVadeli.Bakiye);

                txtTutar.Clear();
                HesaplariYenile(hedefVadeli.Id);

                MessageBox.Show(
                    tutar.ToString("N2") + " TL ana hesabınızdan düşülerek Vadeli hesabınıza aktarıldı.\n\n" +
                    "Ana Hesap Yeni Bakiye: " + anaHesap.Bakiye.ToString("N2") + " TL\n" +
                    "Vadeli Hesap Yeni Bakiye: " + hedefVadeli.Bakiye.ToString("N2") + " TL",
                    "Aktarım Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                hedefVadeli.ParaYatir(tutar);
                veritabani.BakiyeGuncelle(hedefVadeli.Id, hedefVadeli.Bakiye);

                txtTutar.Clear();
                HesaplariYenile(hedefVadeli.Id);

                MessageBox.Show(
                    tutar.ToString("N2") + " TL Vadeli hesabınıza yatırıldı.\n" +
                    "Yeni Bakiye: " + hedefVadeli.Bakiye.ToString("N2") + " TL",
                    "Para Yatırma Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnFaizBilgisi_Click(object sender, EventArgs e)
        {
            try
            {
                MevduatHesabi seciliHesap = SeciliHesabiGetir();
                if (seciliHesap == null)
                {
                    MessageBox.Show("Lütfen tablodan bir hesap seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string mesaj;

                if (seciliHesap is VadeliHesap)
                {
                    VadeliHesap vadeli = (VadeliHesap)seciliHesap;
                    decimal vadeKazanci = faizMotoru.Hesapla(vadeli);
                    decimal aylikKazanc = faizMotoru.AylikKazancHesapla(vadeli.Bakiye, vadeli.FaizOrani);
                    decimal yillikKazanc = faizMotoru.YillikKazancHesapla(vadeli.Bakiye, vadeli.FaizOrani);

                    mesaj = "Hesap No: " + vadeli.HesapNo + "\n" +
                            "Hesap Türü: Vadeli (%7 Sabit Faiz)\n" +
                            "Hesap Bakiyesi: " + vadeli.Bakiye.ToString("N2") + " TL\n" +
                            "Vade Günü: " + vadeli.VadeGun + " Gün\n\n" +
                            "--- Kazanç Özeti (360 Gün Esası) ---\n" +
                            "Seçilen Vade Kazancı: " + vadeKazanci.ToString("N2") + " TL\n" +
                            "Aylık Kazanç (30 Gün): " + aylikKazanc.ToString("N2") + " TL\n" +
                            "Yıllık Kazanç (360 Gün): " + yillikKazanc.ToString("N2") + " TL\n" +
                            "Vade Sonu Toplam: " + (vadeli.Bakiye + vadeKazanci).ToString("N2") + " TL\n\n" +
                            "Oluşturulan Hesap Nesnesi Sayısı (Static): " + MevduatHesabi.HesapSayaci;
                }
                else
                {
                    mesaj = seciliHesap.BakiyeBilgisi() + "\n\n" +
                            "Faiz Kazancı: 0,00 TL (" + seciliHesap.HesapTuru + " hesabında sabit %0 faiz uygulanır)\n" +
                            "Oluşturulan Hesap Nesnesi Sayısı (Static): " + MevduatHesabi.HesapSayaci;
                }

                MessageBox.Show(mesaj, "YBS Bank - Faiz / Hesap Bilgisi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hesap bilgisi alınırken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSat_Click(object sender, EventArgs e)
        {
            try
            {
                MevduatHesabi seciliHesap = SeciliHesabiGetir();
                if (seciliHesap == null)
                {
                    MessageBox.Show("Lütfen tablodan bir hesap seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (seciliHesap.HesapTuru != "Dolar" && seciliHesap.HesapTuru != "Euro" && seciliHesap.HesapTuru != "Altin")
                {
                    MessageBox.Show("Sat (Bozdur) işlemi sadece Dolar, Euro ve Altın hesaplarında yapılabilir.",
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string birim = HesapBirimiGetir(seciliHesap);

                if (!SayiCevirici.DecimalCevir(txtTutar.Text, out decimal satilacakMiktar) || satilacakMiktar <= 0)
                {
                    MessageBox.Show("Lütfen sıfırdan büyük geçerli bir satış miktarı giriniz (" + birim + ").",
                        "Geçersiz Miktar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (satilacakMiktar > seciliHesap.Bakiye)
                {
                    MessageBox.Show(
                        "Hesabınızdaki bakiye yetersiz!\n\n" +
                        "Mevcut Bakiye: " + seciliHesap.Bakiye.ToString("N2") + " " + birim + "\n" +
                        "Satılmak İstenen Miktar: " + satilacakMiktar.ToString("N2") + " " + birim,
                        "Yetersiz Bakiye", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal tlKarsiligi = 0m;
                string kurBilgisi = "";

                if (seciliHesap is DolarHesabi)
                {
                    tlKarsiligi = DolarHesabi.SatisTlKarsiligiHesapla(satilacakMiktar);
                    kurBilgisi = "1 USD = " + DolarHesabi.DovizSatisKuru.ToString("N4") + " TL";
                }
                else if (seciliHesap is EuroHesabi)
                {
                    tlKarsiligi = EuroHesabi.SatisTlKarsiligiHesapla(satilacakMiktar);
                    kurBilgisi = "1 EUR = " + EuroHesabi.DovizSatisKuru.ToString("N4") + " TL";
                }
                else if (seciliHesap is AltinHesabi)
                {
                    tlKarsiligi = AltinHesabi.SatisTlKarsiligiHesapla(satilacakMiktar);
                    kurBilgisi = "1 gr Altın = " + AltinHesabi.AltinSatisKuru.ToString("N2") + " TL";
                }

                MevduatHesabi anaHesap = veritabani.AnaHesapGetir(aktifMusteri.Id);
                if (anaHesap == null || anaHesap.HesapTuru != "Vadesiz")
                {
                    MessageBox.Show("TL karşılığının aktarılacağı ana Vadesiz hesap bulunamadı.",
                        "Ana Hesap Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                seciliHesap.Bakiye = seciliHesap.Bakiye - satilacakMiktar;
                anaHesap.Bakiye = anaHesap.Bakiye + tlKarsiligi;

                veritabani.BakiyeGuncelle(seciliHesap.Id, seciliHesap.Bakiye);
                veritabani.BakiyeGuncelle(anaHesap.Id, anaHesap.Bakiye);

                txtTutar.Clear();
                HesaplariYenile(seciliHesap.Id);

                MessageBox.Show(
                    "Satış (bozdurma) işlemi başarıyla tamamlandı!\n\n" +
                    "Satılan Miktar: " + satilacakMiktar.ToString("N2") + " " + birim + "\n" +
                    "Uygulanan Satış Kuru: " + kurBilgisi + "\n" +
                    "Ana Vadesiz Hesaba Geçen Tutar: " + tlKarsiligi.ToString("N2") + " TL\n\n" +
                    seciliHesap.HesapTuru + " Hesabı Kalan Bakiye: " + seciliHesap.Bakiye.ToString("N2") + " " + birim + "\n" +
                    "Ana Vadesiz Hesap Yeni Bakiye: " + anaHesap.Bakiye.ToString("N2") + " TL",
                    "Satış (Bozdurma) Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış işlemi sırasında hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHesapOlustur_Click(object sender, EventArgs e)
        {
            try
            {
                using (HesapOlusturForm hesapForm = new HesapOlusturForm(aktifMusteri))
                {
                    if (hesapForm.ShowDialog() == DialogResult.OK)
                    {
                        HesaplariYenile();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hesap Oluştur ekranı açılırken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
