using NYPLab_Proje.Models;


namespace NYPLab_Proje;

class Program
{
    static void Main(string[] args)
    {
        List<Cihaz> cihazlar = new List<Cihaz>();
        cihazlar.Add(new Lamba("1", "Salon Lambası"));
        cihazlar.Add(new Klima("2", "Oturma Odası Kliması"));

        try
        {
            while (true)
            {
                Console.WriteLine("---====AKILLI EV SİSTEMİ====---");
                Console.WriteLine("1- Cihazları Listele");
                Console.WriteLine("2- Cihaz Ekle");
                Console.WriteLine("3- Cihaz Aç");
                Console.WriteLine("4- Cihaz Kapat");
                Console.WriteLine("0- Çıkış Yap");
                Console.Write("\nLütfen yapmak istediğiniz işlemi giriniz: ");

                int secim;
                while (!int.TryParse(Console.ReadLine(), out secim))
                {
                    Console.WriteLine("HATA: Geçersiz Giriş");
                    Console.Write("Lütfen geçerli bir işlem giriniz: ");
                }

                switch (secim)
                {
                    case 1:
                        
                        CihazlarıListele(cihazlar);
                        break;
                    
                    case 2:
                        Console.Write("Eklemek istediğiniz cihazın kimliğini giriniz: ");
                        string kimlik = Console.ReadLine();

                        bool kimlikVar = false;
                        foreach (var cihaz in cihazlar)
                        {
                            if (cihaz.Kimlik == kimlik)
                            {
                                kimlikVar = true;
                                break;
                            }
                        }

                        if (kimlikVar)
                        {
                            Console.WriteLine("HATA: Aynı kimlikte cihaz mevcut.");
                            break;
                        }

                        Console.Write("Eklemek istediğiniz cihazın adını giriniz: ");
                        string ad = Console.ReadLine();

                        Console.WriteLine("Eklemek istediğiniz cihaz türünü seçiniz:");
                        Console.WriteLine("1- Lamba");
                        Console.WriteLine("2- Klima");
                        Console.WriteLine("3- Güvenlik Sistemi");
                        int turSecim;
                        while (!int.TryParse(Console.ReadLine(), out turSecim))
                            
                        break;

                    case 3:
                    {
                        Console.WriteLine("Açmak istediğiniz cihazın kimliğini giriniz: ");
                        string tempKimlik = Console.ReadLine();
                        bool bulundu = false;

                        foreach (var cihaz in cihazlar)
                        {
                            if (cihaz.Kimlik == tempKimlik)
                            {
                                cihaz.Ac();
                                bulundu = true;
                                break;
                            }
                        }

                        if (!bulundu)
                            Console.WriteLine("HATA: Mevcut olmayan cihaz !");
                        break;
                    }

                    case 4:
                    {
                        Console.WriteLine("Kapatmak istediğiniz cihazın kimliğini giriniz: ");
                        string tempKimlik = Console.ReadLine();
                        bool bulundu = false;

                        foreach (var cihaz in cihazlar)
                        {
                            if (cihaz.Kimlik == tempKimlik)
                            {
                                cihaz.Kapat();
                                bulundu = true;
                                break;
                            }
                        }

                        if (!bulundu)
                            Console.WriteLine("HATA: Mevcut olmayan cihaz !");
                        break;
                    }

                    case 0:
                    {
                        Console.WriteLine("Çıkış yapılıyor...");
                        return;
                    }
                    default:
                        Console.WriteLine("HATA: Geçersiz işlem numarası.");
                        break;
                }


            }
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine(exception.Message);
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception.Message);
        }
        
    }

    static void CihazlarıListele(List<Cihaz> cihazlar)
    {
        if (cihazlar.Count == 0)
        {
            throw new ArgumentException("Listede cihaz bulunmamaktadır");
        }
        Console.WriteLine("---====KAYITLI CİHAZLAR====---");
        foreach (var cihaz in cihazlar)
        {
            cihaz.BilgileriGoster();
        }
    }

    static void CihazEkle(List<Cihaz> cihazlar)
    {
        Console.Write("Eklemek istediğiniz cihazın kimliğini giriniz: ");
        string kimlik = Console.ReadLine();

        bool kimlikVar = false;
        
        foreach (var cihaz in cihazlar)
        {
            if (cihaz.Kimlik == kimlik)
            {
                kimlikVar = true;
                break;
            }
        }

        if (kimlikVar)
        {
            Console.WriteLine("HATA: Aynı kimlikte cihaz mevcut.");
            return;
        }

        Console.Write("Eklemek istediğiniz cihazın adını giriniz: ");
        string ad = Console.ReadLine();

        Console.WriteLine("Eklemek istediğiniz cihaz türünü seçiniz:");
        Console.WriteLine("1- Lamba");
        Console.WriteLine("2- Klima");
        Console.WriteLine("3- Güvenlik Sistemi");
        int turSecim;
        while (!int.TryParse(Console.ReadLine(), out turSecim) ||  turSecim < 1 || turSecim > 3)
        {
            Console.Write("Geçersiz tür seçimi. Lütfen geçerli bir tür giriniz:");
        }
    }
}