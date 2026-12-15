# Akıllı Ev Simülatörü (NYP Lab Projesi — Final Sürüm v1.0)

C# (.NET) ve Nesne Yönelimli Programlama (OOP) prensipleri kullanılarak geliştirilen, konsol tabanlı akıllı ev cihazı yönetim ve otomasyon simülatörüdür.

## Projenin Amacı
Ev ortamındaki farklı akıllı cihazların (`Lamba`, `Klima`, `GuvenlikSistemi`) merkezi bir yapı üzerinden kontrol edilmesini, hazır otomasyon senaryolarıyla toplu olarak yönetilmesini ve yapılan tüm kritik işlemlerin kalıcı olarak dosyaya kaydedilerek takip edilmesini sağlamaktır.

## Temel Özellikler
- **Cihaz Yönetimi:** Yeni cihaz ekleme (`Lamba`, `Klima`, `GuvenlikSistemi`), cihazları listeleme, açma ve kapatma işlemleri.
- **Cihaza Özel Ayarlar:** `IAyarlanabilir` arayüzüne sahip cihazlarda parlaklık (%1–100) ve hedef sıcaklık (16–30 °C) ayarlaması.
- **Otomasyon Senaryoları:** `ISenaryo` arayüzü üzerinden polimorfik olarak çalıştırılabilen hazır senaryolar (`Evden Çıkış Senaryosu` ve `Gece Senaryosu`).
- **Kalıcı İşlem Geçmişi:** Cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemlerinin `DosyaKayitServisi` aracılığıyla `islem_gecmisi.txt` dosyasına eklenmesi ve menü üzerinden görüntülenmesi.
- **Bildirim Sistemi:** Gerçekleşen her işlem sonrası `IBildirimServisi` üzerinden kullanıcıya anlık konsol bildirimi verilmesi.
- **Hata Yönetimi:** Geçersiz girişler, aralık dışı değerler, kapalı veya ayarlanamayan cihazı ayarlama, geçersiz senaryo seçimi ve bulunmayan dosya gibi durumlarda programın çökmeden çalışmaya devam etmesi.

## Kullanılan OOP Kavramları
- **Abstraction (Soyutlama):** `Cihaz` sınıfı `abstract` tanımlanarak doğrudan genel cihaz nesnesi üretilmesi engellenmiş, ortak özellik ve davranışlar tek çatı altında toplanmıştır. Ayrıca `IAyarlanabilir`, `IBildirimServisi` ve `ISenaryo` arayüzleri ile davranış sözleşmeleri soyutlanmıştır.
- **Inheritance (Kalıtım):** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları `Cihaz` temel sınıfından türetilerek kod tekrarı önlenmiştir.
- **Polymorphism (Çok Biçimlilik):** `BilgileriGoster()` metodu alt sınıflarda `override` edilerek her cihazın kendi durum bilgisini yazdırması sağlanmıştır. Ayrıca farklı otomasyon senaryoları `ISenaryo` referansı üzerinden tek tip `Calistir()` çağrısıyla çalıştırılmıştır.
- **Encapsulation (Kapsülleme):** Cihaz kimliği, adı, açık/kapalı durumu, parlaklık ve sıcaklık alanları `private set` ile korunmuş; durum değişiklikleri yalnızca kontrollü metotlar üzerinden erişime açılmıştır.

## Kullanılan SOLID Prensipleri
- **Single Responsibility Principle (SRP):** Kullanıcı arayüzü akışı `Program`, cihaz iş mantığı `CihazYoneticisi`, konsol bildirimleri `KonsoBildirimServisi`, dosya okuma/yazma işlemleri ise `DosyaKayitServisi` sınıflarına ayrılarak her sınıfın tek bir sorumluluğa sahip olması sağlanmıştır.
- **Open/Closed Principle (OCP):** Sisteme yeni bir otomasyon senaryosu (`ISenaryo`), yeni bir bildirim kanalı (`IBildirimServisi`) veya yeni bir ayarlanabilir cihaz (`IAyarlanabilir`) eklendiğinde mevcut `CihazYoneticisi` kodunu değiştirmeden genişletme yapılabilir.
- **Liskov Substitution Principle (LSP):** `Cihaz` tipinden türeyen tüm alt sınıflar, üst sınıfın kullanıldığı listelerde ve yönetim metotlarında sorunsuz şekilde birbirinin yerine kullanılabilmektedir.
- **Interface Segregation Principle (ISP):** Ayarlama yeteneği `Cihaz` temel sınıfına zorunlu tutulmak yerine `IAyarlanabilir` arayüzüne ayrılmış; böylece `GuvenlikSistemi` gibi ayar gerektirmeyen sınıfların gereksiz metotları implemente etmesi önlenmiştir.
- **Dependency Inversion Principle (DIP):** `CihazYoneticisi`, somut `KonsoBildirimServisi` sınıfına değil `IBildirimServisi` soyutlamasına bağlıdır ve bağımlılıklar constructor injection ile dışarıdan sağlanmaktadır.



## Haftalık Gelişim Süreci

## HAFTA 1
- Gerekli base class ve alt sınıflar oluşturuldu.
- Inheritance ve Polymorphism uygulandı.

## HAFTA 2
- Ayarlanabilir cihazlar için `IAyarlanabilir` arayüzü eklendi.
- Konsol menüsü üzerinden cihaz ekleme, listeleme, açma/kapatma ve ayarlama işlemleri tamamlandı.
- Cihaz sınıfını tek başına 'genel cihaz' nesnesi üretilmesini engellemek, ancak tüm cihazlarda ortak olan özellikleri tek bir noktada toplamak ve kod tekrarını önlemek amacıyla Abstract sınıf haline getirilmiştir.
- Yetenekleri ana kalıtım ağacından ayırarak sadece ilgili cihazlara kazandırmak amacıyla IAyarlanabilir arayüzü üretilmiştir. Bu arayüz sayesinde proje ISP'e uygun hale gelmiştir.

## HAFTA 3
- İş mantığı `Program` sınıfından ayrılarak `CihazYoneticisi` sınıfına taşındı.
- `IBildirimServisi` ve `KonsolBildirimServisi` ile bildirim altyapısı kuruldu.

### Mimari Değerlendirme ve SOLID Prensipleri

**1. CihazYoneticisi neden oluşturuldu?**
- Konsol menüsü (kullanıcı arayüzü) ile cihaz yönetimi iş mantığını birbirinden ayırmak için oluşturuldu.

**2. CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?**
- İleride farklı bildirim servisleri eklemek istediğimizde yönetici sınıfını değiştirmek zorunda kalmamak için doğrudan bağlı değildir.

**3. Bildirim servisi neden constructor üzerinden verilmektedir?**
- Bağımlılığı sınıf içinde `new` ile sabitlememek ve kullanılacak bildirim servisini dışarıdan esnekçe enjekte edebilmek için constructor üzerinden verilir.

**4. Kullanılan SOLID prensipleri ve kullanım amaçları nelerdir?**
- **Single Responsibility Principle (SRP):** `Program` sadece menüyü, `CihazYoneticisi` cihaz işlemlerini, `KonsolBildirimServisi` ise sadece bildirim yazdırmayı üstlenir.
- **Open/Closed Principle (OCP):** Sisteme yeni bildirim sınıfları eklendiğinde mevcut `CihazYoneticisi` koduna dokunmadan genişletme yapılabilir.

## HAFTA 4 (Final Sürüm)
- Otomasyon senaryoları için `ISenaryo` arayüzü ile `EvdenCikisSenaryosu` ve `GeceSenaryosu` sınıfları oluşturuldu.
- İşlem kayıtlarının `islem_gecmisi.txt` dosyasına eklenmesi (append) ve okunması için `DosyaKayitServisi` eklendi.
- Menüye `Senaryo Çalıştır` ve `İşlem Geçmişini Göster` seçenekleri eklenerek tüm hatalı giriş senaryoları güvence altına alındı.