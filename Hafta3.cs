using System;
using System.Collections.Generic;
using System.Linq;

namespace AkilliEvSistemi.Hafta3
{
    // 1. Bildirim Arayüzü ve Konsol Implementasyonu
    public interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
    }

    // 2. Ayarlanabilir Cihazlar Arayüzü
    public interface IAyarlanabilir
    {
        string AyarAraligi { get; }
        string MevcutAyarBilgisi { get; }
        bool Ayarla(int deger);
        string AyarOzetiGetir();
    }

    // 3. Temel Soyut Cihaz Sınıfı (Yalnızca kendi durumunu yönetir)
    public abstract class Cihaz
    {
        public int Kimlik { get; private set; }
        public string Ad { get; private set; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false; // Tüm yeni cihazlar kapalı başlar.
        }

        public bool Ac()
        {
            if (AcikMi)
                return false;

            AcikMi = true;
            return true;
        }

        public bool Kapat()
        {
            if (!AcikMi)
                return false;

            AcikMi = false;
            return true;
        }

        public abstract void BilgileriGoster();
    }

    // 4. Alt Cihaz Sınıfları (Bildirim servisinden tamamen bağımsız)
    public class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }
        public string AyarAraligi => "parlaklık (1-100)";
        public string MevcutAyarBilgisi => $"%{Parlaklik}";

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50; // Varsayılan %50
        }

        public bool Ayarla(int deger)
        {
            if (deger < 1 || deger > 100)
                return false;

            Parlaklik = deger;
            return true;
        }

        public string AyarOzetiGetir() => $"%{Parlaklik} parlaklığa";

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"[ID: {Kimlik}] {Ad} | Tür: Lamba | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }
        public string AyarAraligi => "hedef sıcaklık (16-30 °C)";
        public string MevcutAyarBilgisi => $"{HedefSicaklik}°C";

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            HedefSicaklik = 24; // Varsayılan 24°C
        }

        public bool Ayarla(int deger)
        {
            if (deger < 16 || deger > 30)
                return false;

            HedefSicaklik = deger;
            return true;
        }

        public string AyarOzetiGetir() => $"{HedefSicaklik} dereceye";

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"[ID: {Kimlik}] {Ad} | Tür: Klima | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik}°C");
        }
    }

    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"[ID: {Kimlik}] {Ad} | Tür: Güvenlik Sistemi | Durum: {durum}");
        }
    }

    // 5. Cihaz Yöneticisi (İş kuralları + Constructor Injection ile Bildirim)
    public class CihazYoneticisi
    {
        private readonly List<Cihaz> _cihazlar;
        private readonly IBildirimServisi _bildirimServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            _bildirimServisi = bildirimServisi ?? throw new ArgumentNullException(nameof(bildirimServisi));
            _cihazlar = new List<Cihaz>();
        }

        public bool CihazEkle(Cihaz cihaz, bool bildirimGonder = true)
        {
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Geçersiz cihaz.");
                return false;
            }

            if (_cihazlar.Any(c => c.Kimlik == cihaz.Kimlik))
            {
                Console.WriteLine($"Hata: {cihaz.Kimlik} kimliğine sahip bir cihaz zaten mevcut.");
                return false;
            }

            _cihazlar.Add(cihaz);

            if (bildirimGonder)
            {
                _bildirimServisi.BildirimGonder($"{cihaz.Ad} sisteme eklendi.");
            }

            return true;
        }

        public Cihaz CihazBul(int kimlik)
        {
            return _cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
        }

        public void CihazlariListele()
        {
            if (_cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            foreach (var cihaz in _cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        public void CihazAc(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip cihaz bulunamadı.");
                return;
            }

            if (!cihaz.Ac())
            {
                Console.WriteLine($"{cihaz.Ad} zaten açık.");
                return;
            }

            _bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
        }

        public void CihazKapat(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip cihaz bulunamadı.");
                return;
            }

            if (!cihaz.Kapat())
            {
                Console.WriteLine($"{cihaz.Ad} zaten kapalı.");
                return;
            }

            _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
        }

        public void CihazAyarla(int kimlik, int yeniDeger)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip cihaz bulunamadı.");
                return;
            }

            if (cihaz is not IAyarlanabilir ayarlanabilir)
            {
                Console.WriteLine($"{cihaz.Ad} ayarlanabilir bir cihaz değildir.");
                return;
            }

            if (!cihaz.AcikMi)
            {
                Console.WriteLine($"Hata: {cihaz.Ad} şu anda kapalı. Ayar yapabilmek için önce cihazı açmalısınız.");
                return;
            }

            if (!ayarlanabilir.Ayarla(yeniDeger))
            {
                Console.WriteLine($"Hata: Geçersiz değer ({ayarlanabilir.AyarAraligi}). Mevcut ayar korundu: {ayarlanabilir.MevcutAyarBilgisi}");
                return;
            }

            _bildirimServisi.BildirimGonder($"{cihaz.Ad} {ayarlanabilir.AyarOzetiGetir()} ayarlandı.");
        }
    }

    // 6. Program (Yalnızca menü ve kullanıcı giriş/çıkış akışı)
    internal class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

            // Başlangıç cihazları
            yonetici.CihazEkle(new Lamba(1, "Salon Lambası"), bildirimGonder: false);
            yonetici.CihazEkle(new Klima(2, "Oturma Odası Kliması"), bildirimGonder: false);
            yonetici.CihazEkle(new GuvenlikSistemi(3, "Giriş Kapısı Alarmı"), bildirimGonder: false);

            bool devam = true;
            while (devam)
            {
                Console.WriteLine("\n=== AKILLI EV YÖNETİM SİSTEMİ (HAFTA 3) ===");
                Console.WriteLine("1 - Cihazları Listele");
                Console.WriteLine("2 - Yeni Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Aç");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        yonetici.CihazlariListele();
                        break;
                    case "2":
                        YeniCihazEkleEkrani(yonetici);
                        break;
                    case "3":
                        CihazAcEkrani(yonetici);
                        break;
                    case "4":
                        CihazKapatEkrani(yonetici);
                        break;
                    case "5":
                        CihazAyarlaEkrani(yonetici);
                        break;
                    case "0":
                        devam = false;
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim. Lütfen tekrar deneyiniz.");
                        break;
                }
            }
        }

        static void YeniCihazEkleEkrani(CihazYoneticisi yonetici)
        {
            Console.Write("Cihaz Kimliği (Sayı): ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir sayısal kimlik giriniz.");
                return;
            }

            if (yonetici.CihazBul(kimlik) != null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz zaten mevcut.");
                return;
            }

            Console.Write("Cihaz Adı: ");
            string ad = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("Hata: Cihaz adı boş bırakılamaz.");
                return;
            }

            Console.WriteLine("Cihaz Türü Seçiniz: 1 - Lamba | 2 - Klima | 3 - Güvenlik Sistemi");
            Console.Write("Tür: ");
            string turSecim = Console.ReadLine();

            Cihaz yeniCihaz = turSecim switch
            {
                "1" => new Lamba(kimlik, ad.Trim()),
                "2" => new Klima(kimlik, ad.Trim()),
                "3" => new GuvenlikSistemi(kimlik, ad.Trim()),
                _ => null
            };

            if (yeniCihaz == null)
            {
                Console.WriteLine("Hata: Geçersiz cihaz türü seçtiniz.");
                return;
            }

            yonetici.CihazEkle(yeniCihaz);
        }

        static void CihazAcEkrani(CihazYoneticisi yonetici)
        {
            Console.Write("Açılacak cihazın kimliği: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                return;
            }

            yonetici.CihazAc(kimlik);
        }

        static void CihazKapatEkrani(CihazYoneticisi yonetici)
        {
            Console.Write("Kapatılacak cihazın kimliği: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                return;
            }

            yonetici.CihazKapat(kimlik);
        }

        static void CihazAyarlaEkrani(CihazYoneticisi yonetici)
        {
            Console.Write("Ayarlanacak cihazın kimliği: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                return;
            }

            Cihaz cihaz = yonetici.CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip cihaz bulunamadı.");
                return;
            }

            if (cihaz is not IAyarlanabilir ayarlanabilir)
            {
                Console.WriteLine($"{cihaz.Ad} ayarlanabilir bir cihaz değildir.");
                return;
            }

            if (!cihaz.AcikMi)
            {
                Console.WriteLine($"Hata: {cihaz.Ad} şu anda kapalı. Ayar yapabilmek için önce cihazı açmalısınız.");
                return;
            }

            Console.Write($"Yeni {ayarlanabilir.AyarAraligi} değerini giriniz: ");
            if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
            {
                Console.WriteLine("Hata: Geçersiz değer girdiniz. Mevcut ayar değiştirilmedi.");
                return;
            }

            yonetici.CihazAyarla(kimlik, yeniDeger);
        }
    }
}
