using NYPLab_Proje.Interfaces;

namespace NYPLab_Proje.Models;

public class Klima:Cihaz,IAyarlanabilir
{
    public int HedefSicaklik { get; private set; }
    public string AyarBilgisi => "Hedef Sıcaklık (16-30 °C)";

    public Klima(string kimlik, string ad):base(kimlik,ad)
    {
        HedefSicaklik = 24;
    }

    public void Ayarla(int yeniDeger)
    {
        if (!AcikMi)
        {
            throw new ArgumentException("Cihaz kapalı");
        }

        if (yeniDeger < 16 || yeniDeger > 30)
        {
            throw new ArgumentOutOfRangeException(nameof(yeniDeger), "Hedef sıcaklık 16-30 aralığında olmalıdır");
        }
        HedefSicaklik = yeniDeger;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Hedef Sicaklik: {HedefSicaklik}");
    }

    
}
    
