using NYPLab_Proje.Interfaces;
using NYPLab_Proje.Models;


namespace NYPLab_Proje;

class Program
{
    static void Main(string[] args)
    {
        List<Cihaz> cihazlar = new List<Cihaz>();
        cihazlar.Add(new Lamba("1", "Salon Lambası"));
        cihazlar.Add(new Klima("2", "Oturma Odası Kliması"));

        while (true)
        {
            try
            {
                MenuyuGetir();
                int secim = TamSayiAl("Lütfen yapmak istediğiniz işlemi giriniz:");

                switch (secim)
                {
                    case 1:
                        CihazlariListele(cihazlar);
                        break;
                    case 2:
                        CihazEkle(cihazlar);
                        break;
                    case 3:
                        CihazAc(cihazlar);
                        break;
                    case 4:
                        CihazKapat(cihazlar);
                        break;
                    case 5:
                        CihazAyarla(cihazlar);
                        break;
                    case 0:
                        Console.WriteLine("Sistemden çıkılıyor...");
                        return;
                    default:
                        Console.WriteLine("HATA: Geçersiz işlem numarası.");
                        break;
                }
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Aralık hatası : {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"İşlem hatası : {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Beklenmeyen hata : {ex.Message}");
            }
        }
        
        
    }

    static void MenuyuGetir()
    {
        Console.WriteLine("---====AKILLI EV SİSTEMİ====---");
        Console.WriteLine("1- Cihazları Listele");
        Console.WriteLine("2- Cihaz Ekle");
        Console.WriteLine("3- Cihaz Aç");
        Console.WriteLine("4- Cihaz Kapat");
        Console.WriteLine("5- Cihaz Ayarla");
        Console.WriteLine("0- Çıkış Yap");
    }

    static int TamSayiAl(string mesaj)
    {
        Console.Write(mesaj);
        int sayi;
        while (!int.TryParse(Console.ReadLine(), out sayi))
        {
            Console.WriteLine("HATA: Geçersiz giriş, lütfen sayısal bir değer giriniz.");
            Console.Write(mesaj);
        }

        return sayi;
    }
    static void CihazlariListele(List<Cihaz> cihazlar)
    {
        if (cihazlar.Count == 0)
        {
            throw new ArgumentException("Listede cihaz bulunmamaktadır");
        }
        Console.WriteLine("---====KAYITLI CİHAZLAR====---");
        foreach (var cihaz in cihazlar)
        {
            Console.WriteLine("---------------------------------------");
            cihaz.BilgileriGoster();
            Console.WriteLine("---------------------------------------");
        }
    }

    static void CihazEkle(List<Cihaz> cihazlar)
    {
        Console.Write("Eklemek istediğiniz cihazın kimliğini giriniz");
        string? kimlik = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(kimlik))
            throw new ArgumentException("HATA: Cihaz kimliği boş olamaz.");

        foreach (var mevcutCihaz in cihazlar)
        {
            if (mevcutCihaz.Kimlik == kimlik)
                throw new ArgumentException("HATA: Aynı kimlikte başka bir cihaz mevcut.");
        }
        
        Console.Write("Eklemek istediğiniz cihazın adını giriniz: ");
        string? ad = Console.ReadLine();
        
        Console.WriteLine("Eklemek istediğiniz cihaz türünü seçiniz:");
        Console.WriteLine("1- Lamba");
        Console.WriteLine("2- Klima");
        Console.WriteLine("3- Güvenlik Sistemi");

        int turSecim = TamSayiAl("Seçiminiz (1-3):");

        while (turSecim < 1 || turSecim > 3)
        {
            Console.WriteLine("HATA: Geçersiz tür seçimi.");
            turSecim = TamSayiAl("Seçiminiz (1-3): ");
        }

        Cihaz yeniCihaz = turSecim switch
        {
            1 => new Lamba(kimlik, ad!),
            2 => new Klima(kimlik, ad!),
            3 => new GuvenlikSistemi(kimlik, ad!),
            _ => throw new ArgumentException("HATA: Geçersiz cihaz türü.")
        };
        cihazlar.Add(yeniCihaz);
        Console.WriteLine($"[{yeniCihaz.Kimlik}] {yeniCihaz.Ad} başarıyla eklendi.");
    }

    static Cihaz CihazBul(List<Cihaz> cihazlar, string? kimlik)
    {
        if (string.IsNullOrWhiteSpace(kimlik))
            throw new ArgumentException("Cihaz kimliği boş olamaz.");

        foreach (var cihaz in cihazlar)
        {
            if (cihaz.Kimlik == kimlik)
            {
                return cihaz;
            }
        }
        throw new ArgumentException($"HATA: {kimlik} kimliğine sahip cihaz bulunamadı.");
    }

    static void CihazAc(List<Cihaz> cihazlar)
    {
        Console.WriteLine("\nAçmak istediğiniz cihazın kimliğinini giriniz: ");
        Console.WriteLine();
        foreach (var a in cihazlar)
        {
            Console.WriteLine($"{a.Ad} - Kimlik: {a.Kimlik}");
        }


        Cihaz cihaz = CihazBul(cihazlar,Console.ReadLine());
        cihaz.Ac();
    }
    
    static void CihazKapat(List<Cihaz> cihazlar)
    {
        Console.WriteLine("\nKapatmak istediğiniz cihazın kimliğinini giriniz: ");
        Console.WriteLine();
        foreach (var a in cihazlar)
        {
            Console.WriteLine($"Ad: {a.Ad} - Kimlik: {a.Kimlik}");
        }


        Cihaz cihaz = CihazBul(cihazlar,Console.ReadLine());
        cihaz.Kapat();
    }

    static void CihazAyarla(List<Cihaz> cihazlar)
    {
        Console.WriteLine("\nAyarlamak istediğiniz cihazın kimliğini giriniz: ");
        Console.WriteLine();
        foreach (var a in cihazlar)
        {
            Console.WriteLine($"Ad: {a.Ad} - Kimlik: {a.Kimlik}");
        }
        Cihaz cihaz =  CihazBul(cihazlar,Console.ReadLine());

        if (cihaz is not IAyarlanabilir ayarlanabilirCihaz)
            throw new ArgumentException("HATA: Cihaz ayarlanabilir değil");

        if (!cihaz.AcikMi)
            throw new ArgumentException("HATA: Kapalı bir cihaz ayarlanamaz, önce cihazı açınız.");

        int yeniDeger = TamSayiAl($"Yeni {ayarlanabilirCihaz.AyarBilgisi} değerini giriniz: ");
        ayarlanabilirCihaz.Ayarla(yeniDeger);
        Console.WriteLine($"[{cihaz.Kimlik}] {cihaz.Ad} ayarı güncellendi.");
    }
}