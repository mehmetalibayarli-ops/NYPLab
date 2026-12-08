using NYPLab_Proje.Interfaces;

namespace NYPLab_Proje.Services;

public class KonsoBildirimServisi:IBildirimServisi
{
    public void BildirimGonder(string text)
    {
        Console.WriteLine($"[KONSOL BİLDİRİMİ]: {text}");
    }
}