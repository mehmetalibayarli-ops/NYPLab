using NYPLab_Proje.Interfaces;
using NYPLab_Proje.Models;

namespace NYPLab_Proje.Services;

public class EvdenCikisSenaryosu:ISenaryo
{
    private readonly CihazYoneticisi _cihazYoneticisi;
    public string SenaryoAdi => "Evden Çıkış Senaryosu";

    public EvdenCikisSenaryosu(CihazYoneticisi cihazYoneticisi)
    {
        _cihazYoneticisi = cihazYoneticisi;
    }

    public void Calistir()
    {
        IReadOnlyList<Cihaz> cihazlar;

        try
        {
            cihazlar = _cihazYoneticisi.TumCihazlariGetir();
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Sistemde senaryonun uygulanacağı kayıtlı cihaz bulunmuyor.");
            return;
        }

        foreach (var cihaz in cihazlar)
        {
            if (cihaz is Lamba || cihaz is Klima)
            {
                if(cihaz.AcikMi)
                    _cihazYoneticisi.CihazKapat(cihaz.Kimlik);
            }
            else if (cihaz is GuvenlikSistemi)
            {
                if(!cihaz.AcikMi)
                    _cihazYoneticisi.CihazAc(cihaz.Kimlik);
                    
            }
            
        }
    }
}