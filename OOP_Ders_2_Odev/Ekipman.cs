namespace OOP_Ders_2_Odev;

public class Ekipman
{
    private string _kod;
    private string _ad;
    private Durum _durum;
    private bool _egitimGereksinimi; //1 Numaralı özgün olma özelliği:  Eğitim Şartı

    public Ekipman(string kod, string ad, bool egitimGerekli = false)
    {
        _kod = kod;
        _ad = ad;
        _durum = Durum.Müsait; // Varsayılan durum
        _egitimGereksinimi = egitimGerekli;
    }

    public string Kod => _kod;
    public string Ad => _ad;
    public Durum Durum { get => _durum; set => _durum = value; }
    public bool EgitimGereksinimi => _egitimGereksinimi;
}