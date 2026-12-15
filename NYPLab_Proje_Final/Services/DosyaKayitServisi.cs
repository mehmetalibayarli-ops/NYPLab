namespace NYPLab_Proje.Services;

public class DosyaKayitServisi
{
    private readonly string _dosyaYolu;

    public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
    {
        _dosyaYolu = dosyaYolu;
    }

    public void KayitEkle(string islemMesaji)
    {
        File.AppendAllText(_dosyaYolu, islemMesaji + Environment.NewLine);
    }

    public string GecmisiOku()
    {
        if (!File.Exists(_dosyaYolu))
        {
            return "Henüz kayıt bulunmamaktadır.";
        }

        string icerik = File.ReadAllText(_dosyaYolu);
        if (string.IsNullOrWhiteSpace(icerik))
        {
            return "Henüz kayıt bulunmamaktadır.";
        }

        return icerik;
    }
}