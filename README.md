# Akıllı Ev Cihaz Yönetimi (Hafta 2)

### 1. Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?
Hafta 1'de tek ve somut bir sınıf olan `Cihaz`, Hafta 2'de tüm cihazların ortak özelliklerini (`Kimlik`, `Ad`, `AcikMi`) ve ortak metotlarını (`Ac()`, `Kapat()`) barındıran soyut (`abstract`) bir temel sınıfa dönüştürüldü. `BilgileriGoster()` metodu soyut yapılarak her cihaz türünün kendi bilgilerini kendi formatında yazdırması sağlandı.

### 2. Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?
Her cihazın kendine özgü özellikleri ve davranışları vardır (örneğin lambanın `Parlaklik`, klimanın `HedefSicaklik` değeri bulunur; güvenlik sisteminde ise bunlar yoktur). Ayrı sınıflara ayırarak kalıtım (inheritance) kullanıldı, kod tekrarı önlendi ve her cihazın sorumluluğu kendi sınıfında toplandı.

### 3. IAyarlanabilir neden yalnızca Lamba ve Klima'da kullanıldı?
Çünkü sistemde yalnızca lamba (parlaklık) ve klima (sıcaklık) sayısal bir değere göre ayarlanabilen cihazlardır. Güvenlik sistemi sadece açılıp kapatılabilen bir cihaz olduğu için bu arayüzü uygulamamalıdır; böylece ayarlama işlemi sırasında güvenlik sistemine geçersiz bir ayar yeteneği zorlanmamış olur.
