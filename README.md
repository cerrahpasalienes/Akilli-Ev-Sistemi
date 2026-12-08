# 1. Hafta commit'i
git add .
git commit -m "hafta-1: temel cihaz yonetimi eklendi"

# 2. Hafta kodları ve README güncellendikten sonra
git add .
git commit -m "hafta-2: cihaz siniflari ve ayar ozellikleri eklendi"
git push

# Akıllı Ev Cihaz Yönetim Sistemi

## Hafta 2 Tasarım Değişiklikleri

### 1. Hafta 1'deki `Cihaz` sınıfı Hafta 2'de nasıl değişti?
Hafta 1'de tüm cihazları doğrudan örnekleyebildiğimiz somut (concrete) bir `Cihaz` sınıfı ve tür ayrımı için `CihazTuru` enum'u kullanılmıştı. Hafta 2'de `Cihaz` sınıfı soyut (`abstract`) bir temel sınıfa dönüştürüldü. Tüm cihazlarda ortak olan `Kimlik`, `Ad`, `AcikMi` özellikleri ile `Ac()` ve `Kapat()` metotları bu sınıfta korundu; `BilgileriGoster()` metodu ise her alt sınıfın kendi özel bilgilerini yazdırabilmesi için `abstract` yapıldı.

### 2. Neden `Lamba`, `Klima` ve `GuvenlikSistemi` ayrı sınıflara ayrıldı?
Her cihaz türünün kendine özgü verileri ve doğrulama kuralları ortaya çıktı (lambada 1-100 arası parlaklık, klimada 16-30°C arası hedef sıcaklık; güvenlik sisteminde ise yalnızca açma/kapama). Tüm bu özellikleri tek bir `Cihaz` sınıfına yığmak yerine kalıtım kullanarak her sınıfın yalnızca kendi sorumluluğunu taşıması sağlandı.

### 3. `IAyarlanabilir` neden yalnızca lamba ve klimada kullanıldı?
Ayarlanabilirlik özelliği her akıllı cihaz için geçerli değildir. Güvenlik sistemi yalnızca açılıp kapatıldığı için bu davranışa zorlanmamıştır. `IAyarlanabilir` arayüzünün yalnızca `Lamba` ve `Klima` sınıflarına uygulanması sayesinde, sistem çalışma zamanında hangi cihazın ayarlanabilir olduğunu güvenli ve genişletilebilir bir biçimde ayırt edebilir.

---

## Hafta 3 Tasarım Değişiklikleri ve Bildirim Sistemi

### 1. `CihazYoneticisi` neden oluşturuldu?
Hafta 2'de `Program` sınıfı hem kullanıcı menüsünü yönetiyor hem de cihaz listesi, arama, açma, kapatma ve ayarlama gibi tüm iş kurallarını üstleniyordu. `CihazYoneticisi` oluşturularak iş mantığı ile kullanıcı arayüzü (menü) birbirinden ayrıldı; kodun okunabilirliği, bakımı ve test edilebilirliği artırıldı.

### 2. `CihazYoneticisi` neden doğrudan `KonsolBildirimServisi`'ne bağlı değildir?
Doğrudan `KonsolBildirimServisi`'ne bağlı olsaydı ileride SMS, e-posta veya mobil bildirim eklemek için `CihazYoneticisi` sınıfının değiştirilmesi gerekirdi. Bunun yerine `IBildirimServisi` arayüzüne bağlı tutularak gevşek bağlılık (loose coupling) sağlandı ve farklı bildirim servisleriyle sorunsuz çalışabilen bir yapı kuruldu.

### 3. Bildirim servisi neden constructor üzerinden verilmektedir?
Bağımlılığın constructor üzerinden dışarıdan verilmesi (**Constructor Injection**), `CihazYoneticisi` sınıfının hangi somut bildirim yönteminin kullanılacağını bilmesine gerek bırakmaz. Böylece çalışma zamanında veya test aşamasında yalnızca `Program` tarafındaki nesne değiştirilerek farklı bir bildirim servisi kolayca enjekte edilebilir.

### 4. Kullanılan SOLID prensipleri nelerdir ve kullanım amaçları nedir?
- **S – Tek Sorumluluk Prensibi (Single Responsibility Principle):** `Program` yalnızca menü/girdi yönetimini, `CihazYoneticisi` cihaz operasyonlarını, `Cihaz` alt sınıfları yalnızca kendi durumlarını ve `KonsolBildirimServisi` yalnızca bildirim çıktısını üstlenir.
- **O – Açık/Kapalı Prensibi (Open/Closed Principle):** Yeni bir bildirim kanalı (ör. `SmsBildirimServisi`) veya yeni bir ayarlanabilir cihaz türü eklendiğinde `CihazYoneticisi` değiştirilmeden sistem genişletilebilir.
- **L – Liskov Yerine Geçme Prensibi (Liskov Substitution Principle):** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları temel `Cihaz` sınıfı yerine sorunsuz biçimde `List<Cihaz>` içinde kullanılabilir.
- **I – Arayüz Ayrımı Prensibi (Interface Segregation Principle):** Ayarlama (`IAyarlanabilir`) ve bildirim (`IBildirimServisi`) davranışları ayrı arayüzlere bölünerek `GuvenlikSistemi` gibi sınıfların kullanmadığı metotları uygulamaya zorlanması önlendi.
- **D – Bağımlılıkların Tersine Çevrilmesi Prensibi (Dependency Inversion Principle):** Üst seviye `CihazYoneticisi` sınıfı somut `KonsolBildirimServisi` sınıfına değil, soyut `IBildirimServisi` arayüzüne bağımlıdır.
