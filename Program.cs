using System;
using System.Collections.Generic;
using System.Linq;

namespace AkilliEvSistemi
{
    public enum CihazTuru
    {
        Lamba = 1,
        Klima = 2,
        GuvenlikSistemi = 3
    }

    public class Cihaz
    {
        public int Kimlik { get; private set; }
        public string Ad { get; private set; }
        public CihazTuru Tur { get; private set; }
        public bool AcikMi { get; private set; }

        public Cihaz(int kimlik, string ad, CihazTuru tur)
        {
            Kimlik = kimlik;
            Ad = ad;
            Tur = tur;
            AcikMi = false; // Yeni oluşturulan cihaz başlangıçta kapalı olur.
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

        public void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"[ID: {Kimlik}] {Ad} | Tür: {Tur} | Durum: {durum}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Cihaz(1, "Salon Lambası", CihazTuru.Lamba),
                new Cihaz(2, "Oturma Odası Kliması", CihazTuru.Klima),
                new Cihaz(3, "Giriş Kapısı Alarmı", CihazTuru.GuvenlikSistemi)
            };

            bool devam = true;
            while (devam)
            {
                Console.WriteLine("\n=== AKILLI EV YÖNETİM SİSTEMİ (HAFTA 1) ===");
                Console.WriteLine("1 - Cihazları Listele");
                Console.WriteLine("2 - Yeni Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Aç");
                Console.WriteLine("4 - Cihaz Kapat");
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
            if (!int.TryParse(Console.ReadLine(), out int turSecim) || !Enum.IsDefined(typeof(CihazTuru), turSecim))
            {
                Console.WriteLine("Hata: Geçersiz cihaz türü seçtiniz.");
                return;
            }

            cihazlar.Add(new Cihaz(kimlik, ad.Trim(), (CihazTuru)turSecim));
            Console.WriteLine("Yeni cihaz başarıyla eklendi (Başlangıç durumu: Kapalı).");
        }

        static void CihazAc(List<Cihaz> cihazlar)
        {
            Console.Write("Açılacak cihazın kimliği: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                return;
            }

            Cihaz cihaz = cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
            if (cihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip cihaz bulunamadı.");
                return;
            }

            cihaz.Ac();
        }

        static void CihazKapat(List<Cihaz> cihazlar)
        {
            Console.Write("Kapatılacak cihazın kimliği: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                return;
            }

            Cihaz cihaz = cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
            if (cihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip cihaz bulunamadı.");
                return;
            }

            cihaz.Kapat();
        }
    }
}
