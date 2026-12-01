using System;
using System.Collections.Generic;

namespace EvdekiCihazlariYonetme
{
    // 7. Ayarlanabilir cihazlar için interface
    interface IAyarlanabilir
    {
        void Ayarla(int yeniDeger);
    }

    // 2. Ortak özellikleri taşıyan soyut (abstract) Cihaz sınıfı
    abstract class Cihaz
    {
        public int Kimlik { get; private set; }
        public string Ad { get; private set; }
        public bool AcikMi { get; private set; }

        // 4. Yeni oluşturulan bütün cihazlar kapalı başlar
        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public void Ac()
        {
            if (AcikMi)
                Console.WriteLine($"'{Ad}' zaten açık durumda.");
            else
            {
                AcikMi = true;
                Console.WriteLine($"'{Ad}' açıldı.");
            }
        }

        public void Kapat()
        {
            if (!AcikMi)
                Console.WriteLine($"'{Ad}' zaten kapalı durumda.");
            else
            {
                AcikMi = false;
                Console.WriteLine($"'{Ad}' kapatıldı.");
            }
        }

        // Her alt sınıf kendi bilgilerini kendi formatında gösterecek
        public abstract void BilgileriGoster();
    }

    // 3 & 5. Lamba sınıfı (Cihaz'dan türer ve IAyarlanabilir uygular)
    class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50; // Başlangıç değeri %50
        }

        public void Ayarla(int yeniDeger)
        {
            // 10. Geçersiz değerde mevcut değer değiştirilmez
            if (yeniDeger < 1 || yeniDeger > 100)
            {
                Console.WriteLine("Hata: Parlaklık değeri 1 ile 100 arasında olmalıdır. Mevcut değer korundu.");
                return;
            }

            Parlaklik = yeniDeger;
            Console.WriteLine($"'{Ad}' parlaklığı %{Parlaklik} olarak ayarlandı.");
        }

        // 11. Lamba için parlaklık gösterilir
        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }

    // 3 & 6. Klima sınıfı (Cihaz'dan türer ve IAyarlanabilir uygular)
    class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            HedefSicaklik = 24; // Başlangıç değeri 24 °C
        }

        public void Ayarla(int yeniDeger)
        {
            // 10. Geçersiz değerde mevcut değer değiştirilmez
            if (yeniDeger < 16 || yeniDeger > 30)
            {
                Console.WriteLine("Hata: Hedef sıcaklık 16 ile 30 °C arasında olmalıdır. Mevcut değer korundu.");
                return;
            }

            HedefSicaklik = yeniDeger;
            Console.WriteLine($"'{Ad}' hedef sıcaklığı {HedefSicaklik} °C olarak ayarlandı.");
        }

        // 11. Klima için hedef sıcaklık gösterilir
        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} °C");
        }
    }

    // 3 & 7. GuvenlikSistemi sınıfı (IAyarlanabilir kullanmaz)
    class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        // 11. Güvenlik sistemi için açık/kapalı durumu gösterilir
        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Güvenlik Sistemi | Durum: {durum}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Oturma Odası Kliması"),
                new GuvenlikSistemi(3, "Giriş Kapısı Alarmı")
            };

            bool devamEt = true;

            while (devamEt)
            {
                Console.WriteLine("\n--- AKILLI EV CİHAZ YÖNETİMİ ---");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("5. Cihaz Ayarla"); // 8. Yeni menü seçeneği
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        CihazlariListele(cihazlar);
                        break;
                    case "2":
                        YeniCihazEkle(cihazlar);
                        break;
                    case "3":
                        CihazDurumDegistir(cihazlar, true);
                        break;
                    case "4":
                        CihazDurumDegistir(cihazlar, false);
                        break;
                    case "5":
                        CihazAyarla(cihazlar);
                        break;
                    case "0":
                        devamEt = false;
                        Console.WriteLine("Programdan çıkılıyor...");
                        break;
                    default:
                        Console.WriteLine("Hata: Geçersiz bir seçim yaptınız. Lütfen tekrar deneyin.");
                        break;
                }
            }
        }

        static void CihazlariListele(List<Cihaz> cihazlar)
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- KAYITLI CİHAZLAR ---");
            foreach (Cihaz cihaz in cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        static void YeniCihazEkle(List<Cihaz> cihazlar)
        {
            Console.Write("Cihaz Kimliği (Sayı): ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Kimlik geçerli bir tam sayı olmalıdır.");
                return;
            }

            foreach (Cihaz mevcutCihaz in cihazlar)
            {
                if (mevcutCihaz.Kimlik == kimlik)
                {
                    Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz zaten mevcut!");
                    return;
                }
            }

            Console.Write("Cihaz Adı: ");
            string ad = Console.ReadLine();

            Console.WriteLine("Cihaz Türünü Seçiniz: 1-Lamba, 2-Klima, 3-Güvenlik Sistemi");
            Console.Write("Tür Seçimi: ");
            string turSecimi = Console.ReadLine();

            Cihaz yeniCihaz = null;
            switch (turSecimi)
            {
                case "1":
                    yeniCihaz = new Lamba(kimlik, ad);
                    break;
                case "2":
                    yeniCihaz = new Klima(kimlik, ad);
                    break;
                case "3":
                    yeniCihaz = new GuvenlikSistemi(kimlik, ad);
                    break;
                default:
                    Console.WriteLine("Hata: Geçersiz cihaz türü seçimi.");
                    return;
            }

            cihazlar.Add(yeniCihaz);
            Console.WriteLine($"'{ad}' sisteme başarıyla eklendi (Başlangıç durumu: Kapalı).");
        }

        static void CihazDurumDegistir(List<Cihaz> cihazlar, bool acilacakMi)
        {
            Console.Write("İşlem yapılacak cihazın kimliğini giriniz: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir kimlik numarası giriniz.");
                return;
            }

            Cihaz bulunanCihaz = CihazBul(cihazlar, kimlik);
            if (bulunanCihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz bulunamadı!");
                return;
            }

            if (acilacakMi)
                bulunanCihaz.Ac();
            else
                bulunanCihaz.Kapat();
        }

        // 9. Cihaz ayarlama işlemi
        static void CihazAyarla(List<Cihaz> cihazlar)
        {
            Console.Write("Ayarlanacak cihazın kimliğini giriniz: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir kimlik numarası giriniz.");
                return;
            }

            Cihaz bulunanCihaz = CihazBul(cihazlar, kimlik);
            if (bulunanCihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz bulunamadı!");
                return;
            }

            // Güvenlik sistemi kontrolü (IAyarlanabilir değilse)
            if (bulunanCihaz is not IAyarlanabilir ayarlanabilirCihaz)
            {
                Console.WriteLine($"Hata: '{bulunanCihaz.Ad}' ayarlanabilir bir cihaz değildir!");
                return;
            }

            // Kapalı cihaz kontrolü
            if (!bulunanCihaz.AcikMi)
            {
                Console.WriteLine($"Hata: '{bulunanCihaz.Ad}' kapalı durumda. Ayarlama yapabilmek için önce cihazı açmalısınız!");
                return;
            }

            if (bulunanCihaz is Lamba)
                Console.Write("Yeni parlaklık değerini giriniz (1-100): ");
            else if (bulunanCihaz is Klima)
                Console.Write("Yeni hedef sıcaklık değerini giriniz (16-30 °C): ");

            if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
            {
                Console.WriteLine("Hata: Geçerli bir tam sayı girmelisiniz. Mevcut değer korundu.");
                return;
            }

            ayarlanabilirCihaz.Ayarla(yeniDeger);
        }

        static Cihaz CihazBul(List<Cihaz> cihazlar, int kimlik)
        {
            foreach (Cihaz cihaz in cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                    return cihaz;
            }
            return null;
        }
    }
}
