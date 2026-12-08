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
