namespace OOP_Ders_2_Odev;

public class IslemKaydi
{
    public string EkipmanKod { get; set; }
    public int OncekiKullaniciId { get; set; }
    public DateTime OduncTarihi { get; set; }
    public DateTime IadeTarihi { get; set; }
    
    public IslemKaydi(string ekipmanKod, int oncekiKullaniciId, DateTime oduncTarihi, DateTime iadeTarihi)
    {
        EkipmanKod = ekipmanKod;
        OncekiKullaniciId = oncekiKullaniciId;
        OduncTarihi = oduncTarihi;
        IadeTarihi = iadeTarihi;
    }
}