namespace MevduatProje
{
    public static class SayiCevirici
    {
        public static bool DecimalCevir(string metin, out decimal sonuc)
        {
            sonuc = 0m;

            if (string.IsNullOrWhiteSpace(metin))
            {
                return false;
            }

            string temiz = metin.Trim();

            if (decimal.TryParse(temiz, out sonuc))
            {
                return true;
            }

            string virgullu = temiz.Replace(".", ",");
            return decimal.TryParse(virgullu, out sonuc);
        }

        public static bool TamSayiCevir(string metin, out int sonuc)
        {
            sonuc = 0;

            if (string.IsNullOrWhiteSpace(metin))
            {
                return false;
            }

            return int.TryParse(metin.Trim(), out sonuc);
        }
    }
}
