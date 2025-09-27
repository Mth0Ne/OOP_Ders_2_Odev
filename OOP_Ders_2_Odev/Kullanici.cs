namespace OOP_Ders_2_Odev;

public class Kullanici
{
    private int _id;
    private string _adSoyad;
    private int _maksimumOduncSayisi;//3 Numaralı özgün olma özelliği: Üyelik Seviyesine göre Max Ödünç Sayısı Belirleme
    private List<string> _sahipOlunanEgitimler;
    public Kullanici(int id, string adSoyad, int uyelikSeviyesi)
    {
        _id = id;
        _adSoyad = adSoyad;
        _maksimumOduncSayisi = uyelikSeviyesi switch
        {
            1 => 2, //Temel
            2 => 5, //Standart 
            _ => 1 //Varsayılan
        };
        _sahipOlunanEgitimler = new List<string>();
    }
    public int Id => _id;
    public string AdSoyad => _adSoyad;
    public int MaksimumOduncSayisi => _maksimumOduncSayisi;
    public List<string> SahipOlunanEgitimler => _sahipOlunanEgitimler;
    //4 Numaralı özgün olma özelliği: Eğitim Ekleme Metodu
    public void EgitimEkle(string egitimAdi)
    {
        if (!_sahipOlunanEgitimler.Contains(egitimAdi))
        {
            _sahipOlunanEgitimler.Add(egitimAdi);
        }
    }
}