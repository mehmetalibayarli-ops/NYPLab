using NYPLab_Proje.Interfaces;
using NYPLab_Proje.Models;
using NYPLab_Proje.Services;


namespace NYPLab_Proje;

class Program
{
    static void Main(string[] args)
    {
        IBildirimServisi konsolBildirimServisi = new KonsoBildirimServisi();
        DosyaKayitServisi dosyaKayitServisi = new DosyaKayitServisi();
        CihazYoneticisi cihazYoneticisi = new CihazYoneticisi(konsolBildirimServisi, dosyaKayitServisi);
        
        cihazYoneticisi.CihazEkle(new Lamba("1","Salon Lambası"));
        cihazYoneticisi.CihazEkle(new Klima("2","Oturma Odası Kliması"));
        cihazYoneticisi.CihazEkle(new GuvenlikSistemi("3", "Ev Güvenlik Sistemi"));
        
        List<ISenaryo> senaryolar = new List<ISenaryo>
        {
            new EvdenCikisSenaryosu(cihazYoneticisi),
            new GeceSenaryosu(cihazYoneticisi)
        };

        while (true)
        {
            try
            {
                MenuyuGetir();
                int secim = TamSayiAl("Lütfen yapmak istediğiniz işlemi giriniz: ");

                switch (secim)
                {
                    case 1:
                        CihazlariListele(cihazYoneticisi);
                        break;

                    case 2:
                        CihazEkleUI(cihazYoneticisi);
                        break;

                    case 3:
                        CihazAcmaUI(cihazYoneticisi);
                        break;

                    case 4:
                        CihazKapatmaUI(cihazYoneticisi);
                        break;

                    case 5:
                        CihazAyarlaUI(cihazYoneticisi);
                        break;
                    
                    case 6:
                        SenaryoCalistirUI(cihazYoneticisi, senaryolar);
                        break;

                    case 7:
                        IslemGecmisiniGosterUI(dosyaKayitServisi);
                        break;

                    case 0:
                        Console.WriteLine("Sistemden çıkılıyor...");
                        return;

                    default:
                        Console.WriteLine("HATA: Geçersiz işlem numarası!");
                        break;
                }
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Aralık Hatası: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"İşlem Hatası: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Bilinmeyen Hata: {ex.Message}");
            }
        }
        
    }

    static void CihazlariListele(CihazYoneticisi cihazYoneticisi)
    {
        var cihazlar = cihazYoneticisi.TumCihazlariGetir();
        Console.WriteLine("---====KAYITLI CİHAZLAR====---");
        foreach (var cihaz in cihazlar)
        {
            Console.WriteLine("------------------------------");
            cihaz.BilgileriGoster();
            Console.WriteLine("------------------------------");
        }
    }

    static void CihazEkleUI(CihazYoneticisi cihazYoneticisi)
    {
        Console.Write("Eklemek istediğiniz cihazın kimliğini giriniz: ");
        string? kimlik =  Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(kimlik))
            throw new ArgumentException("HATA: Cihaz kimliği boş olamaz");
        
        Console.Write("Eklemek istediğiniz cihazın adını giriniz: ");
        string ? ad = Console.ReadLine()?.Trim();
        
        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("HATA: Cihaz adı boş olamaz");
            
        Console.WriteLine("Eklemek istediğiniz cihaz türünü seçiniz:\n1- Lamba\n2- Klima\n3- Güvenlik Sistemi");
        int turSecim = TamSayiAl("Seçiminiz (1-3): ");

        while (turSecim < 1 || turSecim > 3)
        {
            Console.WriteLine("HATA: Geçersiz tür seçimi.");
            turSecim = TamSayiAl("Seçiminiz (1-3): ");
        }
        
        Cihaz yeniCihaz = turSecim switch
        {
            1 => new Lamba(kimlik, ad),
            2 => new Klima(kimlik, ad),
            3 => new GuvenlikSistemi(kimlik, ad),
            _ => throw new ArgumentException("HATA: Geçersiz cihaz türü.")
        };
        cihazYoneticisi.CihazEkle(yeniCihaz);
    }

    static void KisaListeGoster(CihazYoneticisi cihazYoneticisi)
    {
        var cihazlar = cihazYoneticisi.TumCihazlariGetir();
        Console.WriteLine();
        foreach (var cihaz in cihazlar)
        {
            Console.WriteLine($"Ad: {cihaz.Ad} - Kimlik: {cihaz.Kimlik}");
        }
    }

    static void CihazAcmaUI(CihazYoneticisi cihazYoneticisi)
    {
        KisaListeGoster(cihazYoneticisi);
        Console.WriteLine($"Açmak istediğiniz cihazın kimliğini giriniz: ");
        cihazYoneticisi.CihazAc(Console.ReadLine()?.Trim());
    }
    
    static void CihazKapatmaUI(CihazYoneticisi cihazYoneticisi)
    {
        KisaListeGoster(cihazYoneticisi);
        Console.WriteLine($"Kapatmak istediğiniz cihazın kimliğini giriniz: ");
        cihazYoneticisi.CihazKapat(Console.ReadLine()?.Trim());
    }

    static void CihazAyarlaUI(CihazYoneticisi  cihazYoneticisi)
    {
        KisaListeGoster(cihazYoneticisi);
        Console.Write("\nAyarlamak istediğiniz cihazın kimliğini giriniz: ");
        string? kimlik = Console.ReadLine()?.Trim();
        
        Cihaz cihaz = cihazYoneticisi.CihazBul(kimlik);

        if (cihaz is not IAyarlanabilir ayarlanabilirCihaz)
            throw new ArgumentException("HATA: Cihaz ayarlanabilir cihaz değil");

        if (!cihaz.AcikMi)
            throw new ArgumentException("HATA: Kapalı bir cihazda ayarlama yapılamaz.");

        int yeniDeger = TamSayiAl($"Yeni {ayarlanabilirCihaz.AyarBilgisi} değerini giriniz: ");
        cihazYoneticisi.CihazAyarla(kimlik, yeniDeger);
    }
    
    static void SenaryoCalistirUI(CihazYoneticisi cihazYoneticisi, List<ISenaryo> senaryolar)
    {
        Console.WriteLine("\n---====MEVCUT SENARYOLAR====---");
        for (int i = 0; i < senaryolar.Count; i++)
        {
            Console.WriteLine($"{i + 1}- {senaryolar[i].SenaryoAdi}");
        }

        int senaryoSecim = TamSayiAl("Çalıştırmak istediğiniz senaryo numarasını giriniz: ");

        if (senaryoSecim < 1 || senaryoSecim > senaryolar.Count)
            throw new ArgumentException("Geçersiz senaryo seçimi!");

        ISenaryo secilenSenaryo = senaryolar[senaryoSecim - 1];
        cihazYoneticisi.SenaryoCalistir(secilenSenaryo);
    }

    static void IslemGecmisiniGosterUI(DosyaKayitServisi dosyaKayitServisi)
    {
        Console.WriteLine("\n---====İŞLEM GEÇMİŞİ====---");
        Console.WriteLine(dosyaKayitServisi.GecmisiOku());
        Console.WriteLine("---------------------------");
    }

    static int TamSayiAl(string mesaj)
    {
        Console.Write(mesaj);
        int geciciSayi;
        while (!int.TryParse(Console.ReadLine(), out geciciSayi))
        {
            Console.Write("HATA: Geçersiz giriş, lütfen sayısal bir değer giriniz: ");
            Console.Write(mesaj);
        }
        return geciciSayi;
    }
    
    static void MenuyuGetir()
    {
        Console.WriteLine("---====AKILLI EV SİSTEMİ====---");
        Console.WriteLine("1- Cihazları Listele");
        Console.WriteLine("2- Cihaz Ekle");
        Console.WriteLine("3- Cihaz Aç");
        Console.WriteLine("4- Cihaz Kapat");
        Console.WriteLine("5- Cihaz Ayarla");
        Console.WriteLine("6- Senaryo Çalıştır");
        Console.WriteLine("7- İşlem Geçmişini Göster");
        Console.WriteLine("0- Çıkış Yap");
    }
}