namespace OOP_Ders_2_Odev;

public class Rezervasyon
{
    private string _ekipmanKod;
    private int _kullaniciId;
    private DateTime _baslangicTarihi;
    private DateTime _bitisTarihi;
    private bool _iadeEdildiMi;

    public Rezervasyon(string ekipmanKod, int kullaniciId, DateTime baslangicTarihi)//5 Numaralı özgün olma özelliği: Maksimum Kullanım Süresi (3 gün)
    {
        _ekipmanKod = ekipmanKod;
        _kullaniciId = kullaniciId;
        _baslangicTarihi = baslangicTarihi;
        _bitisTarihi = baslangicTarihi.AddDays(3); 
        _iadeEdildiMi = false;
    }
    
    public string EkipmanKod => _ekipmanKod;
    public int KullaniciId => _kullaniciId;
    public DateTime BaslangicTarihi => _baslangicTarihi;
    public DateTime BitisTarihi => _bitisTarihi;
    public bool IadeEdildiMi { get => _iadeEdildiMi; set => _iadeEdildiMi = value; }

}