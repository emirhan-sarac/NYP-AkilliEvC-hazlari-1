# Akıllı Ev Cihaz Yönetimi (Hafta 2)

### 1. Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?
Hafta 1'de tek ve somut bir sınıf olan `Cihaz`, Hafta 2'de tüm cihazların ortak özelliklerini (`Kimlik`, `Ad`, `AcikMi`) ve ortak metotlarını (`Ac()`, `Kapat()`) barındıran soyut (`abstract`) bir temel sınıfa dönüştürüldü. `BilgileriGoster()` metodu soyut yapılarak her cihaz türünün kendi bilgilerini kendi formatında yazdırması sağlandı.

### 2. Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?
Her cihazın kendine özgü özellikleri ve davranışları vardır (örneğin lambanın `Parlaklik`, klimanın `HedefSicaklik` değeri bulunur; güvenlik sisteminde ise bunlar yoktur). Ayrı sınıflara ayırarak kalıtım (inheritance) kullanıldı, kod tekrarı önlendi ve her cihazın sorumluluğu kendi sınıfında toplandı.

### 3. IAyarlanabilir neden yalnızca Lamba ve Klima'da kullanıldı?
Çünkü sistemde yalnızca lamba (parlaklık) ve klima (sıcaklık) sayısal bir değere göre ayarlanabilen cihazlardır. Güvenlik sistemi sadece açılıp kapatılabilen bir cihaz olduğu için bu arayüzü uygulamamalıdır; böylece ayarlama işlemi sırasında güvenlik sistemine geçersiz bir ayar yeteneği zorlanmamış olur.
## Hafta 3 - Bildirim Sistemi ve Mimari Sorular

### 1. `CihazYoneticisi` neden oluşturuldu?
`Program` sınıfının yalnızca kullanıcı etkileşimi ve menü yönetiminden sorumlu olması, cihaz listesinin tutulması ve cihazlar üzerindeki iş mantığının (ekleme, bulma, açma, kapatma, ayarlama ve bildirim tetikleme) ayrı bir sınıfta toplanması için oluşturuldu.

### 2. `CihazYoneticisi` neden doğrudan `KonsolBildirimServisi`'ne bağlı değildir?
Sisteme ileride SMS, e-posta veya mobil bildirim gibi yeni yöntemler eklendiğinde `CihazYoneticisi` sınıfında herhangi bir kod değişikliği yapmamak için doğrudan somut sınıfa değil, `IBildirimServisi` arayüzüne (soyutlamaya) bağlıdır.

### 3. Bildirim servisi neden constructor üzerinden verilmektedir?
Bağımlılık Enjeksiyonu (Dependency Injection) uygulamak için. `CihazYoneticisi` kendi içinde `new KonsolBildirimServisi()` oluşturmak yerine kullanacağı servisi dışarıdan alarak gevşek bağlı (loosely coupled), esnek ve kolay test edilebilir bir yapı kazanır.

### 4. Kullanılan SOLID Prensipleri ve Kullanım Amaçları
* **Single Responsibility Principle (SRP - Tek Sorumluluk):** `Program` menüyü, `CihazYoneticisi` cihaz operasyonlarını, `Cihaz` alt sınıfları sadece kendi durumlarını, `KonsolBildirimServisi` ise yalnızca bildirim çıktısını yönetir.
* **Open/Closed Principle (OCP - Açık/Kapalı):** Yeni bir cihaz türü veya yeni bir bildirim kanalı (ör. `SmsBildirimServisi`) eklendiğinde mevcut sınıfları değiştirmeden sistem genişletilebilir.
* **Liskov Substitution Principle (LSP - Liskov Yerine Geçme):** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları, `Cihaz` soyut sınıfının yerine sorunsuz şekilde kullanılabilir.
* **Interface Segregation Principle (ISP - Arayüz Ayrımı):** `IAyarlanabilir` arayüzü yalnızca ayarlanabilen cihazlara (`Lamba`, `Klima`) uygulanmıştır; ayarlanamayan `GuvenlikSistemi` gereksiz metotları uygulamaya zorlanmaz.
* **Dependency Inversion Principle (DIP - Bağımlılığın Tersine Çevrilmesi):** Üst seviye `CihazYoneticisi` sınıfı, alt seviye `KonsolBildirimServisi` sınıfına değil, `IBildirimServisi` soyutlamasına bağımlıdır.
