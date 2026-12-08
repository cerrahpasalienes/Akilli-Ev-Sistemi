using System;
using System.Collections.Generic;
using System.Linq;

 namespace AkilliEvSistemi
{
    public interface IAyarlanabilir
    {
        void Ayarla(int deger);
    }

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

        public void Ac()
        {
            if (AcikMi)
            {
                Console.WriteLine($"{Ad} zaten açık.");
                return;
            }
            AcikMi = true;
            Console.WriteLine($"{Ad} açıldı.");
        }

        public void Kapat()
        {
            if (!AcikMi)
            {
                Console.WriteLine($"{Ad} zaten kapalı.");
                return;
            }
            AcikMi = false;
            Console.WriteLine($"{Ad} kapatıldı.");
        }

        public abstract void BilgileriGoster();
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50; // Başlangıç değeri %50
        }

        public void Ayarla(int deger)
        {
            if (deger < 1 || deger > 100)
            {
                Console.WriteLine($"Hata: Parlaklık 1 ile 100 arasında olmalıdır. Mevcut parlaklık korundu: %{Parlaklik}");
                return;
            }

            Parlaklik = deger;
            Console.WriteLine($"{Ad} parlaklığı %{Parlaklik} olarak ayarlandı.");
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"[ID: {Kimlik}] {Ad} | Tür: Lamba | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            HedefSicaklik = 24; // Başlangıç değeri 24°C
        }

        public void Ayarla(int deger)
        {
            if (deger < 16 || deger > 30)
            {
                Console.WriteLine($"Hata: Hedef sıcaklık 16°C ile 30°C arasında olmalıdır. Mevcut sıcaklık korundu: {HedefSicaklik}°C");
                return;
            }

            HedefSicaklik = deger;
            Console.WriteLine($"{Ad} hedef sıcaklığı {HedefSicaklik}°C olarak ayarlandı.");
        }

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

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Oturma Odası Kliması"),
                new GuvenlikSistemi(3, "Giriş Kapısı Alarmı")
            };

            bool devam = true;
            while (devam)
            {
                Console.WriteLine("\n=== AKILLI EV YÖNETİM SİSTEMİ (HAFTA 2) ===");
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
                        CihazlariListele(cihazlar);
                        break;
                    case "2":
                        YeniCihazEkle(cihazlar);
                        break;
                    case "3":
                        CihazAc(cihazlar);
                        break;
                    case "4":
                        CihazKapat(cihazlar);
                        break;
                    case "5":
                        CihazAyarla(cihazlar);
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

        static void CihazlariListele(List<Cihaz> cihazlar)
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            foreach (var cihaz in cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        static void YeniCihazEkle(List<Cihaz> cihazlar)
        {
            Console.Write("Cihaz Kimliği (Sayı): ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir sayısal kimlik giriniz.");
                return;
            }

            if (cihazlar.Any(c => c.Kimlik == kimlik))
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

            cihazlar.Add(yeniCihaz);
            Console.WriteLine("Yeni cihaz başarıyla eklendi (Başlangıç durumu: Kapalı).");
        }

        static void CihazAc(List<Cihaz> cihazlar)
        {
            Cihaz cihaz = KimlikIleCihazBul(cihazlar, "Açılacak cihazın kimliği: ");
            if (cihaz != null)
            {
                cihaz.Ac();
            }
        }

        static void CihazKapat(List<Cihaz> cihazlar)
        {
            Cihaz cihaz = KimlikIleCihazBul(cihazlar, "Kapatılacak cihazın kimliği: ");
            if (cihaz != null)
            {
                cihaz.Kapat();
            }
        }

        static void CihazAyarla(List<Cihaz> cihazlar)
        {
            Cihaz cihaz = KimlikIleCihazBul(cihazlar, "Ayarlanacak cihazın kimliği: ");
            if (cihaz == null)
            {
                return;
            }

            if (cihaz is not IAyarlanabilir ayarlanabilirCihaz)
            {
                Console.WriteLine($"{cihaz.Ad} ayarlanabilir bir cihaz değildir.");
                return;
            }

            if (!cihaz.AcikMi)
            {
                Console.WriteLine($"Hata: {cihaz.Ad} şu anda kapalı. Ayar yapabilmek için önce cihazı açmalısınız.");
                return;
            }

            if (cihaz is Lamba)
            {
                Console.Write("Yeni parlaklık değerini giriniz (1-100): ");
            }
            else if (cihaz is Klima)
            {
                Console.Write("Yeni hedef sıcaklık değerini giriniz (16-30 °C): ");
            }

            if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
            {
                Console.WriteLine("Hata: Geçersiz değer girdiniz. Mevcut ayar değiştirilmedi.");
                return;
            }

            ayarlanabilirCihaz.Ayarla(yeniDeger);
        }

        static Cihaz KimlikIleCihazBul(List<Cihaz> cihazlar, string mesaj)
        {
            Console.Write(mesaj);
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                return null;
            }

            Cihaz cihaz = cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
            if (cihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip cihaz bulunamadı.");
                return null;
            }

            return cihaz;
        }
    }
}
