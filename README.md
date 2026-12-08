# Akıllı Ev Simülatörü (NYP Lab Projesi)

C# ve OOP prensipleri kullanılarak geliştirilen konsol tabanlı akıllı ev cihazı yönetim simülatörüdür.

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
- **Single Responsibility Principle (SRP):**  `Program` sadece menüyü, `CihazYoneticisi` cihaz işlemlerini, `KonsolBildirimServisi` ise sadece bildirim yazdırmayı üstlenir.
- **Open/Closed Principle (OCP):** Sisteme yeni bildirim sınıfları eklendiğinde mevcut `CihazYoneticisi` koduna dokunmadan genişletme yapılabilir.

