namespace MevduatProje
{
    public class HesapAcilisDogrulayici
    {
        public const decimal MinimumAcilisTutari = 5000m;
        public const decimal MinimumDovizAltinTutari = 1000m;

        public bool TcNoGecerliMi(string tcNo)
        {
            if (string.IsNullOrWhiteSpace(tcNo))
            {
                return false;
            }

            string temizTc = tcNo.Trim();
            if (temizTc.Length != 11)
            {
                return false;
            }

            for (int i = 0; i < temizTc.Length; i++)
            {
                if (!char.IsDigit(temizTc[i]))
                {
                    return false;
                }
            }

            return true;
        }

        public bool MusteriOlDogrula(string tcNo, string adSoyad, string sifre,
                                     decimal acilisBakiyesi, out string hataMesaji)
        {
            if (!TcNoGecerliMi(tcNo))
            {
                hataMesaji = "TC Kimlik No 11 haneli olmalı ve sadece rakamlardan oluşmalıdır.";
                return false;
            }
            else if (string.IsNullOrWhiteSpace(adSoyad))
            {
                hataMesaji = "Lütfen Ad Soyad alanını doldurunuz.";
                return false;
            }
            else if (string.IsNullOrWhiteSpace(sifre) || sifre.Trim().Length < 4)
            {
                hataMesaji = "Şifre en az 4 karakter olmalıdır.";
                return false;
            }
            else if (acilisBakiyesi < MinimumAcilisTutari)
            {
                hataMesaji = "Minimum para yatırma tutarı 5.000 TL'dir. 5.000 TL altında kayıt yapılamaz.";
                return false;
            }
            else
            {
                hataMesaji = "";
                return true;
            }
        }

        public bool YeniHesapDogrula(string hesapTuru, decimal acilisBakiyesi, int vadeGun, out string hataMesaji)
        {
            if (hesapTuru != "Vadesiz" && hesapTuru != "Vadeli" &&
                hesapTuru != "Dolar" && hesapTuru != "Euro" && hesapTuru != "Altin")
            {
                hataMesaji = "Lütfen geçerli bir Hesap Türü (Vadesiz, Vadeli, Dolar, Euro veya Altin) seçiniz.";
                return false;
            }
            else if (hesapTuru == "Dolar" || hesapTuru == "Euro" || hesapTuru == "Altin")
            {
                if (acilisBakiyesi < MinimumDovizAltinTutari)
                {
                    hataMesaji = "Dolar, Euro ve Altın hesapları için minimum açılış tutarı 1.000 TL'dir. 1.000 TL altında hesap açılamaz.";
                    return false;
                }
                else
                {
                    hataMesaji = "";
                    return true;
                }
            }
            else if (acilisBakiyesi < MinimumAcilisTutari)
            {
                hataMesaji = "Minimum para yatırma tutarı 5.000 TL'dir. 5.000 TL altında hesap açılamaz.";
                return false;
            }
            else if (hesapTuru == "Vadeli" && vadeGun < 1)
            {
                hataMesaji = "Vadeli hesap için vade süresi en az 1 gün olmalıdır.";
                return false;
            }
            else
            {
                hataMesaji = "";
                return true;
            }
        }
    }
}
