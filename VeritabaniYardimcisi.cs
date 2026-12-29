using Microsoft.Data.SqlClient;

namespace MevduatProje
{
    public class VeritabaniYardimcisi
    {
        private string baglantiCumlesi =
            @"Server=(localdb)\MSSQLLocalDB;Database=MevduatDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public bool TcNoVarMi(string tcNo)
        {
            string sql = "SELECT COUNT(*) FROM Musteriler WHERE TcNo = @TcNo";

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                baglanti.Open();
                using (SqlCommand komut = new SqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@TcNo", tcNo.Trim());
                    int adet = Convert.ToInt32(komut.ExecuteScalar());
                    return adet > 0;
                }
            }
        }

        public Musteri MusteriEkle(string tcNo, string adSoyad, string sifre)
        {
            string geciciNo = "GECICI_" + DateTime.Now.ToString("HHmmssfff");

            string ekleSql = "INSERT INTO Musteriler (TcNo, MusteriNo, Sifre, AdSoyad) " +
                             "VALUES (@TcNo, @MusteriNo, @Sifre, @AdSoyad); " +
                             "SELECT SCOPE_IDENTITY();";

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                baglanti.Open();

                int yeniId;
                using (SqlCommand komut = new SqlCommand(ekleSql, baglanti))
                {
                    komut.Parameters.AddWithValue("@TcNo", tcNo.Trim());
                    komut.Parameters.AddWithValue("@MusteriNo", geciciNo);
                    komut.Parameters.AddWithValue("@Sifre", sifre.Trim());
                    komut.Parameters.AddWithValue("@AdSoyad", adSoyad.Trim());

                    yeniId = Convert.ToInt32(komut.ExecuteScalar());
                }

                string musteriNo = "M" + (1000 + yeniId);

                string guncelleSql = "UPDATE Musteriler SET MusteriNo = @MusteriNo WHERE Id = @Id";
                using (SqlCommand komut = new SqlCommand(guncelleSql, baglanti))
                {
                    komut.Parameters.AddWithValue("@MusteriNo", musteriNo);
                    komut.Parameters.AddWithValue("@Id", yeniId);
                    komut.ExecuteNonQuery();
                }

                return new Musteri(yeniId, tcNo.Trim(), musteriNo, sifre.Trim(), adSoyad.Trim());
            }
        }

        public Musteri MusteriGiris(string tcNo, string sifre)
        {
            string sql = "SELECT Id, TcNo, MusteriNo, Sifre, AdSoyad FROM Musteriler " +
                         "WHERE TcNo = @TcNo AND Sifre = @Sifre";

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                baglanti.Open();
                using (SqlCommand komut = new SqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@TcNo", tcNo.Trim());
                    komut.Parameters.AddWithValue("@Sifre", sifre.Trim());

                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            int id = Convert.ToInt32(okuyucu["Id"]);
                            string tc = okuyucu["TcNo"].ToString();
                            string musteriNo = okuyucu["MusteriNo"].ToString();
                            string kayitliSifre = okuyucu["Sifre"].ToString();
                            string adSoyad = okuyucu["AdSoyad"].ToString();

                            return new Musteri(id, tc, musteriNo, kayitliSifre, adSoyad);
                        }
                    }
                }
            }

            return null;
        }

        public int HesapEkle(MevduatHesabi hesap)
        {
            string sql = "INSERT INTO Hesaplar (MusteriId, HesapNo, HesapTuru, Bakiye, FaizOrani, VadeGun, GunlukCekimLimiti, AcilisTarihi) " +
                         "VALUES (@MusteriId, @HesapNo, @HesapTuru, @Bakiye, @FaizOrani, @VadeGun, @GunlukCekimLimiti, @AcilisTarihi); " +
                         "SELECT SCOPE_IDENTITY();";

            int vadeGun = 0;
            decimal gunlukCekimLimiti = 0m;

            if (hesap is VadeliHesap)
            {
                vadeGun = ((VadeliHesap)hesap).VadeGun;
                gunlukCekimLimiti = 0m;
            }
            else if (hesap is VadesizHesap)
            {
                vadeGun = 0;
                gunlukCekimLimiti = ((VadesizHesap)hesap).GunlukCekimLimiti;
            }

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                baglanti.Open();
                using (SqlCommand komut = new SqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@MusteriId", hesap.MusteriId);
                    komut.Parameters.AddWithValue("@HesapNo", hesap.HesapNo);
                    komut.Parameters.AddWithValue("@HesapTuru", hesap.HesapTuru);
                    komut.Parameters.AddWithValue("@Bakiye", hesap.Bakiye);
                    komut.Parameters.AddWithValue("@FaizOrani", hesap.FaizOrani);
                    komut.Parameters.AddWithValue("@VadeGun", vadeGun);
                    komut.Parameters.AddWithValue("@GunlukCekimLimiti", gunlukCekimLimiti);
                    komut.Parameters.AddWithValue("@AcilisTarihi", hesap.AcilisTarihi);

                    return Convert.ToInt32(komut.ExecuteScalar());
                }
            }
        }

        public List<MevduatHesabi> MusteriHesaplariniGetir(int musteriId)
        {
            List<MevduatHesabi> hesaplar = new List<MevduatHesabi>();

            string sql = "SELECT Id, MusteriId, HesapNo, HesapTuru, Bakiye, FaizOrani, VadeGun, GunlukCekimLimiti, AcilisTarihi " +
                         "FROM Hesaplar WHERE MusteriId = @MusteriId ORDER BY Id ASC";

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                baglanti.Open();
                using (SqlCommand komut = new SqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@MusteriId", musteriId);

                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            hesaplar.Add(SatirdanHesapOlustur(okuyucu));
                        }
                    }
                }
            }

            return hesaplar;
        }

        public MevduatHesabi HesapGetir(int hesapId)
        {
            string sql = "SELECT Id, MusteriId, HesapNo, HesapTuru, Bakiye, FaizOrani, VadeGun, GunlukCekimLimiti, AcilisTarihi " +
                         "FROM Hesaplar WHERE Id = @Id";

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                baglanti.Open();
                using (SqlCommand komut = new SqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@Id", hesapId);

                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            return SatirdanHesapOlustur(okuyucu);
                        }
                    }
                }
            }

            return null;
        }

        public MevduatHesabi AnaHesapGetir(int musteriId)
        {
            string vadesizSql = "SELECT TOP 1 Id, MusteriId, HesapNo, HesapTuru, Bakiye, FaizOrani, VadeGun, GunlukCekimLimiti, AcilisTarihi " +
                                "FROM Hesaplar WHERE MusteriId = @MusteriId AND HesapTuru = 'Vadesiz' ORDER BY Id ASC";

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                baglanti.Open();

                using (SqlCommand komut = new SqlCommand(vadesizSql, baglanti))
                {
                    komut.Parameters.AddWithValue("@MusteriId", musteriId);

                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            return SatirdanHesapOlustur(okuyucu);
                        }
                    }
                }

                string ilkHesapSql = "SELECT TOP 1 Id, MusteriId, HesapNo, HesapTuru, Bakiye, FaizOrani, VadeGun, GunlukCekimLimiti, AcilisTarihi " +
                                     "FROM Hesaplar WHERE MusteriId = @MusteriId ORDER BY Id ASC";

                using (SqlCommand komut = new SqlCommand(ilkHesapSql, baglanti))
                {
                    komut.Parameters.AddWithValue("@MusteriId", musteriId);

                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            return SatirdanHesapOlustur(okuyucu);
                        }
                    }
                }
            }

            return null;
        }

        public void BakiyeGuncelle(int hesapId, decimal yeniBakiye)
        {
            string sql = "UPDATE Hesaplar SET Bakiye = @Bakiye WHERE Id = @Id";

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                baglanti.Open();
                using (SqlCommand komut = new SqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@Bakiye", yeniBakiye);
                    komut.Parameters.AddWithValue("@Id", hesapId);
                    komut.ExecuteNonQuery();
                }
            }
        }

        private MevduatHesabi SatirdanHesapOlustur(SqlDataReader okuyucu)
        {
            int id = Convert.ToInt32(okuyucu["Id"]);
            int musteriId = Convert.ToInt32(okuyucu["MusteriId"]);
            string hesapNo = okuyucu["HesapNo"].ToString();
            string hesapTuru = okuyucu["HesapTuru"].ToString();
            decimal bakiye = Convert.ToDecimal(okuyucu["Bakiye"]);
            int vadeGun = Convert.ToInt32(okuyucu["VadeGun"]);
            decimal gunlukCekimLimiti = Convert.ToDecimal(okuyucu["GunlukCekimLimiti"]);
            DateTime acilisTarihi = Convert.ToDateTime(okuyucu["AcilisTarihi"]);

            if (hesapTuru == "Vadeli")
            {
                int gecerliVade = vadeGun < 1 ? 30 : vadeGun;
                return new VadeliHesap(id, musteriId, hesapNo, bakiye, gecerliVade, acilisTarihi);
            }
            else if (hesapTuru == "Dolar")
            {
                return new DolarHesabi(id, musteriId, hesapNo, bakiye, acilisTarihi);
            }
            else if (hesapTuru == "Euro")
            {
                return new EuroHesabi(id, musteriId, hesapNo, bakiye, acilisTarihi);
            }
            else if (hesapTuru == "Altin")
            {
                return new AltinHesabi(id, musteriId, hesapNo, bakiye, acilisTarihi);
            }
            else
            {
                return new VadesizHesap(id, musteriId, hesapNo, bakiye, gunlukCekimLimiti, acilisTarihi);
            }
        }
    }
}
