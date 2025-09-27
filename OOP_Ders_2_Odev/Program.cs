namespace OOP_Ders_2_Odev;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var yonetici = new EkipmanYoneticisi();
        //Başlangıç Verilerini Ekleme
        yonetici.EkipmanEkle(new Ekipman("E001", "3D Yazıcı", egitimGerekli: true));
        yonetici.EkipmanEkle(new Ekipman("E002", "Lehim Seti", egitimGerekli: false));
        yonetici.EkipmanEkle(new Ekipman("E003", "CNC Makinesi", egitimGerekli: true));
        //Kullanıcılar: K001 (Standart Üye), K002 (Temel Üye)
        var k001 = new Kullanici(101, "Ali Yılmaz", 2);//Maks. 5 ödünç
        k001.EgitimEkle("3D Yazıcı"); 
        yonetici.KullaniciEkle(k001);

        var k002 = new Kullanici(102, "Ayşe Demir", 1);//Maks. 2 ödünç
        yonetici.KullaniciEkle(k002);

        Console.WriteLine("\n--- İŞLEM 1: Ali (Eğitimli) 3D Yazıcıyı Ödünç Alıyor ---\n");
        yonetici.EkipmanOduncAl("E001", 101); 

        Console.WriteLine("\n--- İŞLEM 2: Ayşe (Eğitimsiz) 3D Yazıcıyı Almaya Çalışıyor ---\n");
        yonetici.EkipmanOduncAl("E001", 102); 

        yonetici.EkipmaniBakimaAl("E003");
        
        Console.WriteLine("\n--- İŞLEM 4: Ali CNC Makinesini Almaya Çalışıyor (Bakım Kontrolü) ---\n");
        yonetici.EkipmanOduncAl("E003", 101); 
        
        Console.WriteLine("\n--- İŞLEM 5: Ayşe Lehim Setini Ödünç Alıyor ---\n");
        yonetici.EkipmanOduncAl("E002", 102); 
        
        Console.WriteLine("\n--- İŞLEM 6: Ayşe Lehim Setini İade Ediyor ---\n");
        yonetici.EkipmanIadeEt("E002");

        yonetici.TumDurumlariGoster();
    }
}