using NYPLab_Proje.Interfaces;
using NYPLab_Proje.Models;

namespace NYPLab_Proje.Services;

public class CihazYoneticisi
{
    private readonly List<Cihaz> _cihazlar;
    private readonly IBildirimServisi _bildirimServisi;
    private readonly DosyaKayitServisi _dosyaKayitServisi;
    
    public CihazYoneticisi(IBildirimServisi bildirimServisi,DosyaKayitServisi dosyaKayitServisi)
    {
        _bildirimServisi = bildirimServisi;
        _dosyaKayitServisi =  dosyaKayitServisi;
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
        string mesaj = $"{yeniCihaz.Ad} ({yeniCihaz.Kimlik}) sisteme eklendi.";
        _bildirimServisi.BildirimGonder(mesaj);
        _dosyaKayitServisi.KayitEkle($"Cihaz Ekleme: {mesaj}");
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
        if (cihaz.AcikMi)
        {
            Console.WriteLine($"[{cihaz.Kimlik}] {cihaz.Ad} cihazı halihazırda açık.");
            return;
        }
        cihaz.Ac();
        string mesaj = $"{cihaz.Ad} ({cihaz.Kimlik}) açıldı.";
        _bildirimServisi.BildirimGonder(mesaj);
        _dosyaKayitServisi.KayitEkle($"Cihaz Açma: {mesaj}");
    }

    public void CihazKapat(string? kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);
        if (!cihaz.AcikMi)
        {
            Console.WriteLine($"[{cihaz.Kimlik}] {cihaz.Ad} cihazı halihazırda kapalı.");
            return;
        }
        cihaz.Kapat();
        string mesaj = $"{cihaz.Ad} ({cihaz.Kimlik}) kapatıldı.";
        _bildirimServisi.BildirimGonder(mesaj);
        _dosyaKayitServisi.KayitEkle($"Cihaz Kapatma: {mesaj}");
    }

    public void CihazAyarla(string? kimlik, int yeniDeger)
    {
        Cihaz cihaz = CihazBul(kimlik);

        if (cihaz is not IAyarlanabilir ayarlanabilirCihaz)
            throw new ArgumentException("Cihaz ayarlanabilir değil.");

        if (!cihaz.AcikMi)
            throw new ArgumentException("Kapalı bir cihaz ayarlanamaz, önce cihazı açınız.");

        ayarlanabilirCihaz.Ayarla(yeniDeger);
        string mesaj = $"{cihaz.Ad} ({cihaz.Kimlik}) {yeniDeger} olarak ayarlandı.";
        _bildirimServisi.BildirimGonder(mesaj);
        _dosyaKayitServisi.KayitEkle($"Cihaz Ayarlama: {mesaj}");
    }
    public void SenaryoCalistir(ISenaryo senaryo)
    {
        _bildirimServisi.BildirimGonder($"{senaryo.SenaryoAdi} başlatılıyor...");
        _dosyaKayitServisi.KayitEkle($"Senaryo Çalıştırma: {senaryo.SenaryoAdi} çalıştırıldı."); // 3. Dosyaya kaydedildi
        senaryo.Calistir();
    }
}
