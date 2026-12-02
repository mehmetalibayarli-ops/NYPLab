using NYPLab_Proje.Interfaces;

namespace NYPLab_Proje.Models;

public class Lamba:Cihaz,IAyarlanabilir
{
    public int Parlaklik { get; private set; }
    public string AyarBilgisi => "Parlaklık (1-100)";
    public Lamba(string kimlik, string ad):base(kimlik,ad)
    {
        Parlaklik = 50;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Parlaklık Seviyesi: %{Parlaklik}");
    }

    public void Ayarla(int yeniDeger)
    {
        if (!AcikMi)
        {
            throw new ArgumentException("HATA: Cihaz kapalı.");
        }
        if (yeniDeger < 1 || yeniDeger > 100)
            throw new ArgumentException("HATA: Parlaklık 0-100 aralığında değer alabilir");
        
        Parlaklik = yeniDeger;
    }
    
}