using System;
using System.Collections.Generic;

namespace EvdekiCihazlariYonetme
{
    // 1. Cihaz türlerini temsil eden enum
    enum CihazTuru
    {
        Lamba = 1,
        Klima = 2,
        GuvenlikSistemi = 3
    }

    // 2. Cihaz sınıfı
    class Cihaz
    {
        // 3. Özellikler (Properties)
        public int Kimlik { get; private set; }
        public string Ad { get; private set; }
        public CihazTuru Tur { get; private set; }
        public bool AcikMi { get; private set; }

        // 4. Constructor: Bilgiler buradan verilir, cihaz başlangıçta kapalıdır
        public Cihaz(int kimlik, string ad, CihazTuru tur)
        {
            Kimlik = kimlik;
            Ad = ad;
            Tur = tur;
            AcikMi = false;
        }

        // 5. Cihazı açma ve kapatma metotları
        public void Ac()
        {
            if (AcikMi)
            {
                Console.WriteLine($"'{Ad}' zaten açık durumda.");
            }
            else
            {
                AcikMi = true;
                Console.WriteLine($"'{Ad}' açıldı.");
            }
        }

        public void Kapat()
        {
            if (!AcikMi)
            {
                Console.WriteLine($"'{Ad}' zaten kapalı durumda.");
            }
            else
            {
                AcikMi = false;
                Console.WriteLine($"'{Ad}' kapatıldı.");
            }
        }

        // 6. Cihaz bilgilerini ekrana yazdıran metot
        public void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {Tur} | Durum: {durum}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 7. Cihazları List<Cihaz> içerisinde saklama ve başlangıç cihazlarını ekleme
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Cihaz(1, "Salon Lambası", CihazTuru.Lamba),
                new Cihaz(2, "Oturma Odası Kliması", CihazTuru.Klima),
                new Cihaz(3, "Giriş Kapısı Alarmı", CihazTuru.GuvenlikSistemi)
            };

            bool devamEt = true;

            // 8. Kullanıcı menüsü
            while (devamEt)
            {
                Console.WriteLine("\n--- AKILLI EV CİHAZ YÖNETİMİ ---");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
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

            // 9. Aynı kimliğe sahip iki cihazın eklenmesini engelleme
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

            Console.WriteLine("Cihaz Türünü Seçiniz: 1-Lamba, 2-Klima, 3-GuvenlikSistemi");
            Console.Write("Tür Seçimi: ");
            if (!int.TryParse(Console.ReadLine(), out int turSecimi) || !Enum.IsDefined(typeof(CihazTuru), turSecimi))
            {
                Console.WriteLine("Hata: Geçersiz cihaz türü seçimi.");
                return;
            }

            CihazTuru secilenTur = (CihazTuru)turSecimi;
            Cihaz yeniCihaz = new Cihaz(kimlik, ad, secilenTur);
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

            Cihaz bulunanCihaz = null;
            foreach (Cihaz cihaz in cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                {
                    bulunanCihaz = cihaz;
                    break;
                }
            }

            // 10. Olmayan bir cihaz üzerinde işlem yapılmaya çalışıldığında hata mesajı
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
    }
}
