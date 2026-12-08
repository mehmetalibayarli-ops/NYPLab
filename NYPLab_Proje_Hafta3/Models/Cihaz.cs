namespace NYPLab_Proje.Models;

public abstract class Cihaz
{
    public string Kimlik { get; private set; }
    public string Ad { get; private set; }
    public bool AcikMi { get; private set; }
   

    public Cihaz(string kimlik, string ad)
    {
        
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public void Ac()
    {
        if(AcikMi)
        {
            Console.WriteLine($"[{Kimlik}] {Ad} cihazı halihazırda açık..");
            return;
        }
        AcikMi = true;
    }
    
    public void Kapat()
    {
        if(!AcikMi)
        {
            Console.WriteLine($"[{Kimlik}] {Ad} cihazı halihazırda kapalı.");
            return;
        }
        AcikMi = false;
    }

    public virtual void BilgileriGoster()
    {
        Console.WriteLine($"Cihaz Kimliği: {Kimlik}");
        Console.WriteLine($"Cihaz Adı: {Ad}");
        Console.WriteLine($"Cihaz Açık mı:  {AcikMi}");
        
    }
}


