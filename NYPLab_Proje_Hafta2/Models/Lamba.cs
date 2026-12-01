using NYPLab_Proje.Interfaces;

namespace NYPLab_Proje.Models;

public class Lamba:Cihaz,IAyarlanabilir
{
    public int Parlaklik { get; private set; }
    public Lamba(string kimlik, string ad):base(kimlik,ad)
    {
        Parlaklik = 50;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Parlaklık: %{Parlaklik}");
    }

    public void Ayarla(int yeniDeger)
    {
        if (!AcikMi)
        {
            throw new ArgumentException("Cihaz kapalı");
        }
        if (yeniDeger < 1 || yeniDeger > 100)
            throw new ArgumentException("Parlaklık 0-100 aralığında değer alabilir");
        
        Parlaklik = yeniDeger;
    }

    public override void Ac()
    {
        base.Ac();
        
    }
}