namespace OOP_Ders_2_Odev;

public class EkipmanYoneticisi
{
    private readonly Dictionary<string, Ekipman> _ekipmanlar = new Dictionary<string, Ekipman>();
    private readonly Dictionary<int, Kullanici> _kullanicilar = new Dictionary<int, Kullanici>();
    private readonly List<Rezervasyon> _rezervasyonlar = new List<Rezervasyon>();
    private readonly List<IslemKaydi> _islemKayitlari = new List<IslemKaydi>();
    public void EkipmanEkle(Ekipman ekipman) => _ekipmanlar.Add(ekipman.Kod, ekipman);
    public void KullaniciEkle(Kullanici kullanici) => _kullanicilar.Add(kullanici.Id, kullanici);
    private bool RezervasyonKontrol(Ekipman ekipman, Kullanici kullanici)
    {
        //Zorunlu Müsaitlik/Bakım Kontrolü
        if (ekipman.Durum == Durum.Bakımda)
        {
            throw new Exception($"\nHata: {ekipman.Ad} ({ekipman.Kod}) şu anda **bakımda** olduğu için ödünç verilemez.\n");
        }

        if (ekipman.Durum == Durum.Ödünçte)
        {
            throw new Exception($"\nHata: {ekipman.Ad} ({ekipman.Kod}) şu anda **ödünçte**.\n");
        }
        //3 Numaralı özgün olma özelliği:  Maksimum Ödünç Sayısı Kontrolü
        var aktifOduncSayisi = _rezervasyonlar.Count(r => r.KullaniciId == kullanici.Id && !r.IadeEdildiMi);
        if (aktifOduncSayisi >= kullanici.MaksimumOduncSayisi)
        {
            throw new Exception($"\nHata: Kullanıcı ({kullanici.AdSoyad}), üyelik seviyesi nedeniyle maksimum ödünç limitine ({kullanici.MaksimumOduncSayisi}) ulaştı.\n");
        }
        //1 ve 4 Numaralı özgün olma özelliği:  Eğitim Şartı Kontrolü
        if (ekipman.EgitimGereksinimi && !kullanici.SahipOlunanEgitimler.Contains(ekipman.Ad))
        {
            throw new Exception($"\nHata: {ekipman.Ad} ekipmanı için **eğitim şartı** vardır ve kullanıcı bu eğitime sahip değil.\n");
        }
        return true;
    }
    public void EkipmanOduncAl(string ekipmanKod, int kullaniciId)
    {
        if (!_ekipmanlar.TryGetValue(ekipmanKod, out var ekipman) || !_kullanicilar.TryGetValue(kullaniciId, out var kullanici))
        {
            throw new Exception("\nHata: Ekipman Kodu veya Kullanıcı ID'si geçersiz.\n");
        }
        try
        {
            if (RezervasyonKontrol(ekipman, kullanici))
            {
                var yeniRezervasyon = new Rezervasyon(ekipmanKod, kullaniciId, DateTime.Now);
                _rezervasyonlar.Add(yeniRezervasyon);
                ekipman.Durum = Durum.Ödünçte;
                Console.WriteLine($"\n--> BAŞARILI: {ekipman.Ad} ({ekipman.Kod}) {kullanici.AdSoyad} tarafından ödünç alındı.\n");
                Console.WriteLine($"    İade Tarihi: {yeniRezervasyon.BitisTarihi:dd.MM.yyyy} (5 Numaralı özgün olma kuralı : Maks. 3 gün)");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    public void EkipmanIadeEt(string ekipmanKod)
    {
        if (!_ekipmanlar.TryGetValue(ekipmanKod, out var ekipman))
        {
            throw new Exception("\nHata: Ekipman Kodu geçersiz.\n");
        }
        var aktifRezervasyon = _rezervasyonlar
            .LastOrDefault(r => r.EkipmanKod == ekipmanKod && !r.IadeEdildiMi);
        if (aktifRezervasyon == null)
        {
            Console.WriteLine($"\nHata: {ekipman.Ad} ({ekipmanKod}) için aktif bir ödünç kaydı bulunamadı.\n");
            return;
        }
        aktifRezervasyon.IadeEdildiMi = true;
        ekipman.Durum = Durum.Müsait;
        var iadeTarihi = DateTime.Now;
        var kayit = new IslemKaydi(ekipmanKod, aktifRezervasyon.KullaniciId, aktifRezervasyon.BaslangicTarihi, iadeTarihi);
        _islemKayitlari.Add(kayit);
        Console.WriteLine($"\n--> BAŞARILI: {ekipman.Ad} ({ekipmanKod}) iade edildi.\n");
        Console.WriteLine($"    Önceki Kullanıcı ID: {kayit.OncekiKullaniciId}, İade Tarihi: {kayit.IadeTarihi:dd.MM.yyyy HH:mm}");
        //2 Numaralı özgün olma özelliği: Gecikme Cezası Kontrolü
        if (iadeTarihi > aktifRezervasyon.BitisTarihi)
        {
            var gecikenGun = (iadeTarihi - aktifRezervasyon.BitisTarihi).Days;
            Console.WriteLine($"**2 Numaralı özgün olma özelliği UYARISI:** İade geçikti! {gecikenGun} gün gecikme cezası uygulanacaktır.");
        }
    }
    //6 Numaralı özgün olma özelliği: Ekipmanı Bakıma Alma
    public void EkipmaniBakimaAl(string ekipmanKod)
    {
        if (_ekipmanlar.TryGetValue(ekipmanKod, out var ekipman))
        {
            if (ekipman.Durum == Durum.Ödünçte)
            {
                Console.WriteLine($"Hata: {ekipman.Ad} ({ekipmanKod}) ödünçteyken bakıma alınamaz.\n");
                return;
            }
            ekipman.Durum = Durum.Bakımda;
            Console.WriteLine($"\n--> BAŞARILI: {ekipman.Ad} ({ekipmanKod}) **Bakım** durumuna alındı.\n");
        }
        else
        {
            Console.WriteLine("\nHata: Ekipman Kodu geçersiz.\n");
        }
    }
    public void TumDurumlariGoster()
    {
        Console.WriteLine("\n--- EKİPMAN DURUMLARI VE SON İŞLEMLER ---\n");
        foreach (var ekipman in _ekipmanlar.Values)
        {
            string oncekiBilgi = "Yok";
            var sonKayit = _islemKayitlari
                .Where(k => k.EkipmanKod == ekipman.Kod)
                .OrderByDescending(k => k.IadeTarihi)
                .FirstOrDefault();
            if (sonKayit != null)
            {
                var oncekiKullanici = _kullanicilar.GetValueOrDefault(sonKayit.OncekiKullaniciId)?.AdSoyad ??
                                      "Bilinmiyor";
                oncekiBilgi = $"{oncekiKullanici} (ID:{sonKayit.OncekiKullaniciId})";
            }
            //PDF'deki Çıktı (örnek): “Ekipman: . . . , Kodu: . . . , Ödünç: . . . , İade: . . . , Önceki: . . . ”
            Console.WriteLine(
                $"Ekipman: {ekipman.Ad,-15}, Kodu: {ekipman.Kod,-5}, Durum: {ekipman.Durum,-10}, Önceki: {oncekiBilgi}");
        }
    }
}

