namespace MevduatProje
{
    public interface IHesapIslemleri
    {
        void ParaYatir(decimal tutar);
        void ParaCek(decimal tutar);
        string BakiyeBilgisi();
    }
}
