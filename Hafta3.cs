using System;
using System.Collections.Generic;

namespace EvdekiCihazlariYonetme
{
    // 2. Bildirim gönderme davranışını temsil eden interface
    interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    // 3. Bildirimleri konsola yazdıran somut servis sınıfı
    class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM]: {mesaj}");
        }
    }

    // Ayarlanabilir cihazlar için interface
    interface IAyarlanabilir
    {
        bool Ayarla(int yeniDeger);
    }

    // Ortak özellikleri taşıyan soyut Cihaz sınıfı (Bildirimle ilgilenmez)
    abstract class Cihaz
    {
        public int Kimlik { get; private set; }
        public string Ad { get; private set; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        // İşlem başarılıysa true, zaten açıksa false döner
        public bool Ac()
        {
            if (AcikMi)
                return false;

            AcikMi = true;
            return true;
        }

        // İşlem başarılıysa true, zaten kapalıysa false döner
        public bool Kapat()
        {
            if (!AcikMi)
                return false;

            AcikMi = false;
            return true;
        }

        public abstract void BilgileriGoster();
    }

    // 8. Lamba sadece kendi durum ve davranışını yönetir
    class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50;
        }

        public bool Ayarla(int yeniDeger)
        {
            if (yeniDeger < 1 || yeniDeger > 100)
                return false;

            Parlaklik = yeniDeger;
            return true;
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }

    // 8. Klima sadece kendi durum ve davranışını yönetir
    class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            HedefSicaklik = 24;
        }

        public bool Ayarla(int yeniDeger)
        {
            if (yeniDeger < 16 || yeniDeger > 30)
                return false;

            HedefSicaklik = yeniDeger;
            return true;
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} °C");
        }
    }

    // 8. GuvenlikSistemi sadece kendi durum ve davranışını yönetir
    class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Güvenlik Sistemi | Durum: {durum}");
        }
    }

    // 4 & 5. Cihaz listesini ve tüm cihaz işlemlerini yöneten sınıf
    class CihazYoneticisi
    {
        private readonly List<Cihaz> _cihazlar;
        private readonly IBildirimServisi _bildirimServisi;

        // 6 & 10. Bağımlılık (Dependency Injection) constructor üzerinden dışarıdan verilir
        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            _bildirimServisi = bildirimServisi;
            _cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Oturma Odası Kliması"),
                new GuvenlikSistemi(3, "Giriş Kapısı Alarmı")
            };
        }

        public Cihaz CihazBul(int kimlik)
        {
            foreach (Cihaz cihaz in _cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                    return cihaz;
            }
            return null;
        }

        public void CihazlariListele()
        {
            if (_cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- KAYITLI CİHAZLAR ---");
            foreach (Cihaz cihaz in _cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        public void CihazEkle(Cihaz yeniCihaz)
        {
            if (CihazBul(yeniCihaz.Kimlik) != null)
            {
                Console.WriteLine($"Hata: {yeniCihaz.Kimlik} kimliğine sahip bir cihaz zaten mevcut!");
                return;
            }

            _cihazlar.Add(yeniCihaz);
            // 7. Başarılı ekleme sonrası bildirim
            _bildirimServisi.BildirimGonder($"'{yeniCihaz.Ad}' sisteme eklendi (Başlangıç durumu: Kapalı).");
        }

        public void CihazAc(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz bulunamadı!");
                return;
            }

            if (cihaz.Ac())
                _bildirimServisi.BildirimGonder($"'{cihaz.Ad}' açıldı.");
            else
                Console.WriteLine($"'{cihaz.Ad}' zaten açık durumda.");
        }

        public void CihazKapat(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz bulunamadı!");
                return;
            }

            if (cihaz.Kapat())
                _bildirimServisi.BildirimGonder($"'{cihaz.Ad}' kapatıldı.");
            else
                Console.WriteLine($"'{cihaz.Ad}' zaten kapalı durumda.");
        }

        public void CihazAyarla(int kimlik, int yeniDeger)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz bulunamadı!");
                return;
            }

            if (cihaz is not IAyarlanabilir ayarlanabilirCihaz)
            {
                Console.WriteLine($"Hata: '{cihaz.Ad}' ayarlanabilir bir cihaz değildir!");
                return;
            }

            if (!cihaz.AcikMi)
            {
                Console.WriteLine($"Hata: '{cihaz.Ad}' kapalı durumda. Ayarlama yapabilmek için önce cihazı açmalısınız!");
                return;
            }

            if (ayarlanabilirCihaz.Ayarla(yeniDeger))
            {
                if (cihaz is Lamba)
                    _bildirimServisi.BildirimGonder($"'{cihaz.Ad}' parlaklığı %{yeniDeger} olarak ayarlandı.");
                else if (cihaz is Klima)
                    _bildirimServisi.BildirimGonder($"'{cihaz.Ad}' {yeniDeger} °C dereceye ayarlandı.");
            }
            else
            {
                if (cihaz is Lamba)
                    Console.WriteLine("Hata: Parlaklık değeri 1 ile 100 arasında olmalıdır. Mevcut değer korundu.");
                else if (cihaz is Klima)
                    Console.WriteLine("Hata: Hedef sıcaklık 16 ile 30 °C arasında olmalıdır. Mevcut değer korundu.");
            }
        }
    }

    // Program sınıfı artık sadece menü ve kullanıcı etkileşiminden sorumludur
    class Program
    {
        static void Main(string[] args)
        {
            // Bildirim servisi dışarıda oluşturulup CihazYoneticisi'ne verilir
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

            bool devamEt = true;

            while (devamEt)
            {
                Console.WriteLine("\n--- AKILLI EV CİHAZ YÖNETİMİ ---");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("5. Cihaz Ayarla");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        yonetici.CihazlariListele();
                        break;
                    case "2":
                        YeniCihazEkleMenusu(yonetici);
                        break;
                    case "3":
                        CihazDurumMenusu(yonetici, true);
                        break;
                    case "4":
                        CihazDurumMenusu(yonetici, false);
                        break;
                    case "5":
                        CihazAyarlaMenusu(yonetici);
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

        static void YeniCihazEkleMenusu(CihazYoneticisi yonetici)
        {
            Console.Write("Cihaz Kimliği (Sayı): ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Kimlik geçerli bir tam sayı olmalıdır.");
                return;
            }

            if (yonetici.CihazBul(kimlik) != null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz zaten mevcut!");
                return;
            }

            Console.Write("Cihaz Adı: ");
            string ad = Console.ReadLine();

            Console.WriteLine("Cihaz Türünü Seçiniz: 1-Lamba, 2-Klima, 3-Güvenlik Sistemi");
            Console.Write("Tür Seçimi: ");
            string turSecimi = Console.ReadLine();

            Cihaz yeniCihaz = turSecimi switch
            {
                "1" => new Lamba(kimlik, ad),
                "2" => new Klima(kimlik, ad),
                "3" => new GuvenlikSistemi(kimlik, ad),
                _ => null
            };

            if (yeniCihaz == null)
            {
                Console.WriteLine("Hata: Geçersiz cihaz türü seçimi.");
                return;
            }

            yonetici.CihazEkle(yeniCihaz);
        }

        static void CihazDurumMenusu(CihazYoneticisi yonetici, bool acilacakMi)
        {
            Console.Write("İşlem yapılacak cihazın kimliğini giriniz: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir kimlik numarası giriniz.");
                return;
            }

            if (acilacakMi)
                yonetici.CihazAc(kimlik);
            else
                yonetici.CihazKapat(kimlik);
        }

        static void CihazAyarlaMenusu(CihazYoneticisi yonetici)
        {
            Console.Write("Ayarlanacak cihazın kimliğini giriniz: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir kimlik numarası giriniz.");
                return;
            }

            Cihaz bulunanCihaz = yonetici.CihazBul(kimlik);
            if (bulunanCihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz bulunamadı!");
                return;
            }

            if (bulunanCihaz is not IAyarlanabilir)
            {
                Console.WriteLine($"Hata: '{bulunanCihaz.Ad}' ayarlanabilir bir cihaz değildir!");
                return;
            }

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

            yonetici.CihazAyarla(kimlik, yeniDeger);
        }
    }
}
