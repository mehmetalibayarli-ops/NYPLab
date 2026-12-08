using NYPLab_Proje.Interfaces;
using NYPLab_Proje.Models;

namespace NYPLab_Proje.Services;

public class CihazYoneticisi
{
    private readonly List<Cihaz> _cihazlar;
    private readonly IBildirimServisi _bildirimServisi;
    
    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        _bildirimServisi = bildirimServisi;
        _cihazlar = new List<Cihaz>();
    }

    public void CihazEkle(Cihaz yeniCihaz)
    {
        foreach (var mevcutCihaz in _cihazlar)
        {
            if (mevcutCihaz.Kimlik == yeniCihaz.Kimlik)
                throw new ArgumentException("Aynı kimlikte başka bir cihaz mevcut.");
        }

        _cihazlar.Add(yeniCihaz);
        _bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} sisteme eklendi.");
    }

    public Cihaz CihazBul(string? kimlik)
    {
        if (string.IsNullOrWhiteSpace(kimlik))
            throw new ArgumentException("Cihaz kimliği boş olamaz.");

        foreach (var cihaz in _cihazlar)
        {
            if (cihaz.Kimlik == kimlik)
                return cihaz;
        }

        throw new ArgumentException($"{kimlik} kimliğine sahip cihaz bulunamadı.");
    }

    public IReadOnlyList<Cihaz> TumCihazlariGetir()
    {
        if (_cihazlar.Count == 0)
            throw new ArgumentException("Listede cihaz bulunmamaktadır.");

        return _cihazlar.AsReadOnly();
    }

    public void CihazAc(string? kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);
        cihaz.Ac();
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} acildi.");
    }

    public void CihazKapat(string? kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);
        cihaz.Kapat();
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatildi.");
    }

    public void CihazAyarla(string? kimlik, int yeniDeger)
    {
        Cihaz cihaz = CihazBul(kimlik);

        if (cihaz is not IAyarlanabilir ayarlanabilirCihaz)
            throw new ArgumentException("Cihaz ayarlanabilir değil.");

        if (!cihaz.AcikMi)
            throw new ArgumentException("Kapalı bir cihaz ayarlanamaz, önce cihazı açınız.");

        ayarlanabilirCihaz.Ayarla(yeniDeger);
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} {yeniDeger} olarak ayarlandi.");
    }
}