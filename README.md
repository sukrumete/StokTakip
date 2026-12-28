# Stok Takip 📦
 
Bu depoda projenin iki sürümü var:

- **Web sürümü** (`StokTakipWeb` klasörü, ASP.NET Core MVC): hemen aşağıda anlatılıyor
- **Konsol sürümü** (`StokTakip` klasörü): ilk yazdığım sürüm, [Konsol sürümü](#konsol-sürümü) başlığından itibaren anlatılıyor

İkisi aynı veritabanını (`StokTakipDb`) kullanıyor. **Yapay zekânın katkısı iki sürümde çok farklı:** konsol sürümünde kod satırlarını ben yazdım, web sürümünde kodun büyük kısmını yapay zekâ verdi.

# Web sürümü (StokTakipWeb)

## Ne yapıyor?

- Ürünleri ada göre sıralı bir tabloda listeler (ad, marka, fiyat, stok)
- Formdan yeni ürün ekler, kategori açılır listeden seçilir
- Her satırdan stok adedi güncellenir
- Ürün silinir, silmeden önce "Emin misin?" diye sorulur
- İşlemden sonra köşede kısa bir mesaj gösterir
- Boş ad veya marka, sıfır ya da negatif fiyat ve negatif stokla ürün eklenmez
- Fiyat kutusu nokta kabul etmez, virgül ister (`12,50`). Test ederken `12.50` yazınca fiyatın `1250` olarak kaydedildiğini gördüm, kutuya kalıp (`pattern`) eklendi

## Kullanılanlar

- ASP.NET Core MVC (.NET 10), Razor
- Entity Framework Core (SQL Server)
- Dependency Injection: `StokDbContext` ve `UrunServisi` constructor ile isteniyor
- HTML, Bootstrap

## Dosyalar

- `Controllers/HomeController.cs`: isteği alır, girdiyi kontrol eder, mesajı hazırlar
- `Services/UrunServisi.cs`: listeleme, ekleme, stok güncelleme ve silme
- `Models`: `Urun`, `Kategori`, `BaseEntity`, `StokDbContext` (konsol projesinden kopyalandı)
- `Views/Home/Index.cshtml`: tablo ve formlar
- `Program.cs`: servislerin tanıtıldığı yer (`AddDbContext`, `AddScoped`)

## Nasıl çalıştırılır?

1. Veritabanı migration dosyaları konsol projesinde. Önce aşağıdaki konsol adımlarıyla `Update-Database` çalıştırın.
2. En az bir kategori gerekli. Web'den kategori eklenemiyor, konsol menüsündeki `8 - Kategori Ekle` ile ekleyin.
3. `StokTakipWeb/StokTakipWeb.csproj` dosyasını Visual Studio'da açın ve çalıştırın (Ctrl+F5).

## Yapay zekâ yardımı (web sürümü)

**Yapay zekânın (Claude) yaptığı:**

- Web sürümündeki kodun büyük kısmını (controller, sayfa, formlar, Bootstrap görünümü, girdi kontrolleri, `confirm`, DI satırları, `UrunServisi` iskeleti) hazır olarak verdi, ne işe yaradığını açıkladı. Ben çoğunu kopyalayıp yapıştırdım
- Servis sınıfı fikrini önerdi, hata mesajlarının nedenini açıkladı
- Bu README bölümünün taslağını yazdı

**Benim yaptığım:**

- Kodu projeye yerleştirdim, çalıştırıp test ettim. Ekleme, güncelleme ve silmeyi programı kapatıp açarak kontrol ettim
- Silme butonunu ben istedim. Eksik marka sütununu ve silince mesaj çıkmadığını ben fark ettim
- Boşluk doldurma ve ipuçlarıyla bazı parçaları yazdım: ada göre sıralama satırı, constructor ataması, `UrunServisi`'ndeki `Sil`, `StokGuncelle` ve `Ekle` metotlarının içleri ve controller'daki `servis.` çağrıları

Kodun tamamını kendi başıma yazabilecek durumda değilim, bazı kalıplar bende henüz oturmadı.

## Bilinen sınırlamalar (web sürümü)

- Aynı isimde ürün eklenebiliyor (konsol sürümündeki kontrol web'de yok)
- Stok güncellemede negatif sayı sadece tarayıcıda engelleniyor, sunucuda kontrol yok
- Fiyattaki nokta kontrolü de sadece tarayıcıda
- Veritabanı hataları için `try-catch` yok
- Formlarda CSRF koruması (anti-forgery token) yok, giriş sistemi de yok
- Arama yok, ürünün adı ve fiyatı değiştirilemiyor, kategori eklenemiyor, tabloda kategori görünmüyor
- `Urun`, `Kategori` ve `StokDbContext` iki projede ayrı kopya, biri değişirse diğeri de değiştirilmeli

---

# Konsol sürümü

C# ile yazılmış basit bir konsol stok takip uygulaması. C# öğrenme sürecimdeki beşinci projem. Ürünleri bir SQL Server veritabanında tutuyor (Entity Framework Core ile), listeliyor, ada göre arıyor (büyük / küçük harf ve boşluk fark etmiyor, ürün adının bir parçası yazılsa da buluyor), stok adedini güncelliyor, yeni ürün ekliyor, ürün siliyor, bir ürün özeti ve bir kategori özeti gösteriyor, menüden yeni kategori ekleyebiliyor. Her ürün bir kategoriye bağlı (`Kategoriler` tablosu) ve liste kategori adını da gösteriyor. Yapılan her değişiklik veritabanına kaydedildiği için program kapanıp açılınca da duruyor. Veritabanına ulaşılamazsa program çökmek yerine hata mesajı veriyor (`try-catch`). Menü seçenekleri ayrı metotlara bölünmüş durumda ve bu metotlar ayrı bir sınıfta (`UrunServisi`) duruyor. Proje iki aşamada ilerledi: Aşama 1'de veritabanı olmadan listeyle çalıştım, Aşama 2'de aynı projeyi EF Core ve SQL Server ile kalıcı hâle getirdim. Sonradan LINQ'nun `Count`, `Any` ve `Select` konularını öğrenip aynı isimde ürün eklenmesini engelleyen bir kontrol ve bir "Ürün özeti" menüsü ekledim. Daha sonra `string` işlemlerini (`ToLower`, `Trim`, `Contains`) ve iki tablo arasındaki ilişkiyi (Kategori, `Include`) öğrenip projeye ekledim. Sonra ürün eklerken kontrolleri her sorunun hemen altına aldım ve `Dictionary` ile bir "Kategori özeti" menüsü ekledim. En son `Urun` ve `Kategori` için ortak bir temel sınıf yazarak mirası (`BaseEntity`) öğrendim ve menüden kategori eklemeyi (Kategori ekle) yaptım. Sonra kategori eklemeyi `UrunServisi`'ne taşıdım, `Program.cs`'teki kullanılmayan satırları temizledim, veritabanı kesintisini SQL Server servisini durdurarak gerçekten deneyip başarısız bir kaydın sonradan kendiliğinden kaydedilmesi hatasını düzelttim ve boş kategori ile ürün adı kontrolü ekledim.
 
## Ne yapıyor?
 
Program açılınca ürünleri ve kategorileri veritabanından okur ve bir menü gösterir. Veritabanına bağlanamazsa "Veritabanı bağlantısı kurulamadı. Lütfen bağlantınızı kontrol edin." yazıp kapanır. Çıkış seçilene kadar menü tekrar eder:
 
- **Ürünleri listele:** Ad, fiyat, stok adedi ve kategori adı gösterilir (örneğin `Süt - 40,50 - 150 - Süt Ürünleri`)
- **Ürün ara:** Ürün adı (ya da bir parçası) yazılır, bulunursa ad ve fiyatı gösterilir, bulunamazsa "Bulunamadı" der. Büyük / küçük harf ve baştaki / sondaki boşluklar fark etmez (`peynir`, `PEYNİR`, ` Peynir ` ve `pey` Peynir'i bulur). Birden fazla ürün eşleşirse sadece ilk bulunan gösterilir
- **Stok güncelle:** Ürün adı yazılır (büyük / küçük harf ve boşluk fark etmez, tam ad gerekir), mevcut stok gösterilir, yeni stok adedi sorulur ve güncellenir, değişiklik veritabanına kaydedilir. Ürün bulunamazsa uyarır. Yeni stok sayı değilse (örneğin `abc`) program çökmez, "Geçersiz stok adedi" der. Veritabanına kaydederken hata olursa "Stok güncellenirken veritabanı hatası oluştu" der ve listedeki stok eski değerine geri döner
- **Ürün ekle:** Ad, marka, fiyat, stok adedi ve kategori sırayla sorulur. Her cevap sorusunun hemen altında kontrol edilir, geçersizse program uyarı yazıp doğrudan menüye döner (kalan soruları sormaz). Aynı isimde bir ürün zaten varsa (büyük / küçük harf ve boşluk fark etmeden: `süt`, `SÜT` ya da ` Süt `) "Bu isimde bir ürün zaten mevcut." der. Fiyat sayı değilse "Geçersiz fiyat", stok sayı değilse "Geçersiz stok adedi" der. Kategoriler numarasıyla listelenir: hiç kategori yoksa "Kategori bulunamadı. Lütfen önce kategori ekleyin." der, kategori numarası sayı değilse ya da listede yoksa "Geçersiz Kategori Id" der. Hepsi geçerliyse yeni ürün veritabanına kaydedilir ve listede de görünür. Veritabanı hatası olursa "Ürün eklenirken veritabanı hatası oluştu" der ve ürün sonradan kendiliğinden kaydedilmez. Ürün adı boşsa ya da sadece boşluksa "Ürün Adı Boş Olamaz" der (bu kontrol `UrunEkle` içinde yapıldığı için program bunu en sonda, bütün sorular sorulduktan sonra söyler)
- **Ürün sil:** Silinecek ürünün adı yazılır (büyük / küçük harf ve boşluk fark etmez, tam ad gerekir), bulunursa veritabanından ve listeden silinir. Bulunamazsa "Bulunamadı" der. Veritabanı hatası olursa "Ürün silinirken veritabanı hatası oluştu" der ve ürün sonraki kayıtlarda da silinmez
- **Ürün özeti:** Toplam ürün sayısını, stoğu 100 ve altında olan ürünlerin sayısını ve bu ürünlerin adlarını stok adetleriyle birlikte gösterir
- **Kategori özeti:** Her kategoride kaç ürün olduğunu gösterir (`Kategori: Meyve - Ürün Sayısı: 4` biçiminde). Sadece ürünü olan kategoriler görünür
- **Kategori ekle:** Yeni kategorinin adı sorulur. Ad boşsa ya da sadece boşluksa "Kategori adı boş olamaz" der. Aynı isimde bir kategori varsa (büyük / küçük harf ve boşluk fark etmeden: `İçecek` varken `içecek` yazılsa da) "Bu İsimde Kategori Mevcut" der ve menüye döner. Yoksa kategori veritabanına kaydedilir, kategori listesine de eklenir ve "Yeni Kategori Eklendi: ..." der. Veritabanı hatası olursa "Kategori eklenirken veritabanı hatası oluştu" der ve kategori sonradan kendiliğinden kaydedilmez
- **Çıkış:** "Çıkış yapılıyor..." yazıp programı bitirir
 
Menüde olmayan bir seçim yazılırsa "Geçersiz seçim" der ve menüye döner.
 
İlk dört ürünü (Süt, Ekmek, Peynir, Yoğurt: ad, marka, fiyat ve stok adedi) ilk seferde koddan ekleyip veritabanına kaydettim. Üç kategoriyi (Süt Ürünleri, Meyve, Unlu Mamülleri) de koddan ekledim ve ürünleri kategorilere koddan bağladım, bu satırları sonra sildim. Sonrasında ürünleri menüden ekledim ve sildim. `İçecek` kategorisini ise menüden (Kategori ekle) ekledim.
 
Not: Aşağıdaki örnek çıktıların bir kısmı özellikler eklenmeden önce alındı, bu yüzden bugünkü programdan farklılar: ilk örneklerde menüde 6 numara çıkıştı (şimdi 6 Ürün özeti, 7 Kategori özeti, 8 Kategori ekle, 9 Çıkış), listede kategori adı yoktu, ürün eklemede kategori sorulmuyordu ve hatalı girişte tek bir mesaj ("Geçersiz fiyat veya stok adedi") çıkıyordu (şimdi her soru için ayrı mesaj çıkıyor ve program hemen menüye dönüyor). "Aynı isim" örneği 7 seçenekli menüyle ve kontroller sorulardan hemen sonraya alınmadan önce alındı, mesajı ve sırası artık farklı. "Ürün özeti" ve "kategorili liste" örnekleri yeni menüyle alındı. "Kategori özeti" örneği 8 seçenekli menüyle alındı (çıkış 8'di, Kategori ekle henüz yoktu). "Kategori ekle" örneği güncel menüyle alındı.
 
```
Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Ürün Ekle 5-) Ürün Silme 6-) Çıkış
3
Stok Güncellenecek Ürün Adı:
Peynir
Mevcut Stok Adedi: 50
Yeni Stok Adedi:
80
Stok Güncellendi: Peynir - 80
Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Ürün Ekle 5-) Ürün Silme 6-) Çıkış
1
Süt - 40,50 - 100
Ekmek - 15,50 - 200
Peynir - 50,50 - 80
Yoğurt - 30,50 - 150
Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Ürün Ekle 5-) Ürün Silme 6-) Çıkış
2
Aranacak Ürün Adı:
Muz
Bulunamadı
```
 
Ürün ekleme ve silme örneği (kategori eklenmeden önceki hâli):
 
```
Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Ürün Ekle 5-) Ürün Silme 6-) Çıkış
4
Yeni Ürün Adı:
Muz
Yeni Ürün Markası
Muzko
Yeni Ürün Fiyat
100
Yeni Ürün Stok
300
Yeni Ürün Eklendi: Muz - 100 - 300
Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Ürün Ekle 5-) Ürün Silme 6-) Çıkış
5
Silenecek Ürün Adı:
Muz
Ürün Silindi: Muz
```
 
Programı kapatıp tekrar açınca Peynir hâlâ 80 olarak geliyor, eklenen ürün duruyor, silinen ürün geri gelmiyor, çünkü değişiklikler veritabanına yazıldı.
 
Hatalı girişte örnek çıktı (kategori eklenmeden önceki hâli, tek mesajlı eski kontrolle):
 
```
Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Ürün Ekle 5-) Ürün Silme 6-) Çıkış
4
Yeni Ürün Adı:
Selam
Yeni Ürün Markası
naber
Yeni Ürün Fiyat
abc
Yeni Ürün Stok
abc
Geçersiz fiyat veya stok adedi
```
 
Veritabanına ulaşılamayınca örnek çıktı (bağlantı adresindeki `localhost` yazısını test için bilerek `localhostt` yaptım, sonra geri aldım):
 
```
Veritabanı bağlantısı kurulamadı. Lütfen bağlantınızı kontrol edin.
```
 
Aynı isimde ürün eklemeye çalışınca örnek çıktı (7 seçenekli menü, kontroller sorulardan hemen sonraya alınmadan önceki hâli, sadece ilk dört soru gösterildi):
 
```
Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Ürün Ekle 5-) Ürün Silme 6-) Ürün Özeti 7-) Çıkış
4
Yeni Ürün Adı:
Süt
Yeni Ürün Markası
Sütko
Yeni Ürün Fiyat
130
Yeni Ürün Stok
230
Bu İsimde Ürün Var.
```
 
Bu örnek kategori sorusundan önce ve kontrol en sonda yapılırken alındı. Bugün aynı kontrol ad sorusundan hemen sonra yapılıyor ve `süt`, `SÜT` ve boşluklu yazılarda da çalışıyor (denedim, ürün eklenmedi).
 
Ürün özeti örnek çıktısı (7 seçenekli menü):
 
```
Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Ürün Ekle 5-) Ürün Silme 6-) Ürün Özeti 7-) Çıkış
6
Ürün Özeti:
Toplam Ürün Sayısı: 6
Stoğu 100 ve Altında Olan Ürün Sayısı: 1
Az Stoklu Ürünler:
Süt - 100
```
 
Kategorili liste örnek çıktısı (güncel hâl, yeni menü):
 
```
Süt - 40,50 - 150 - Süt Ürünleri
Ekmek - 15,50 - 1000 - Unlu Mamülleri
Peynir - 50,50 - 120 - Süt Ürünleri
Muz - 100,00 - 300 - Meyve
```
 
Kategori özeti örnek çıktısı (8 seçenekli menü, 7 ürün):
 
```
Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Ürün Ekle 5-) Ürün Silme 6-) Ürün Özeti 7-) Kategori Özeti 8-) Çıkış
7
Kategori: Süt Ürünleri - Ürün Sayısı: 2
Kategori: Unlu Mamülleri - Ürün Sayısı: 1
Kategori: Meyve - Ürün Sayısı: 4
```
 
Kategori ekleme örnek çıktısı (güncel hâl, 9 seçenekli menü). İkinci denemede `içecek` küçük harfle yazıldı, ama `İçecek` zaten olduğu için eklenmedi:
 
```
Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Ürün Ekle 5-) Ürün Silme 6-) Ürün Özeti 7-) Kategori Özeti 8-) Kategori Ekle 9-) Çıkış
8
Yeni Kategori Adı:
İçecek
Yeni Kategori Eklendi: İçecek
Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Ürün Ekle 5-) Ürün Silme 6-) Ürün Özeti 7-) Kategori Özeti 8-) Kategori Ekle 9-) Çıkış
8
Yeni Kategori Adı:
içecek
Bu İsimde Kategori Mevcut
```
 
Programı kapatıp açınca `İçecek` kategorisi menü 4'teki kategori listesinde duruyor ve bu kategoriyle eklediğim `Su` ürünü listede (`Su - 10,00 - 1000 - İçecek`) yerinde kalıyor, çünkü kategori de veritabanına yazılıyor.
 
## LINQ denemeleri
 
Projenin ilk yarısında listeyi LINQ ile sorguladım: `Where` (süzme), `OrderBy` / `OrderByDescending` (sıralama), `Sum` (toplama), `FirstOrDefault` (tek ürün bulma, boş gelirse kontrol) ve `GroupBy` (markaya göre gruplama). Bu denemeler çalıştı ama menüye bağlı değildi, sonradan `Program.cs`'ten sildim (örnekleri C# notlarımda tutuyorum).
 
Sonradan üç konu daha öğrendim: `Count` (şarta uyanları saymak), `Any` (şarta uyan en az bir ürün var mı) ve `Select` (her üründen sadece bir parçayı almak). Bunları önce `Program.cs`'in altındaki deneme alanında denedim, sonra bir kısmını projeye bağladım. Şu an menüde ve `UrunServisi` içinde şunlar kullanılıyor: `FirstOrDefault` (arama, stok güncelleme ve silme), `Any` (ürün eklerken aynı isim kontrolü, kategori numarasının listede olup olmadığı ve kategori eklerken aynı isim kontrolü), `Count` ve `Where` (ürün özeti). `Select`'i projeye bağlamadım: özette hem adı hem stoğu göstermek istediğim için tam ürünü gezmek yetti, sadece ad gerekmedi. `Select` denemesi ve diğer eski LINQ denemeleri sonradan `Program.cs`'ten silindi (`Select` denemesi önceden menüden çıkınca çalışıp ürün adlarını yazdırıyordu, önce yorum satırı yaptım, sonra sildim).
 
`Dictionary` (etiket ve değer ikilisi) "Kategori özeti" menüsünde kullanılıyor: kategori adı etiket, o kategorideki ürün sayısı değer. `ContainsKey` ile kategorinin sözlükte olup olmadığına bakıp yoksa 1 yazıyor, varsa `++` ile artırıyor, sonra `foreach` ile `.Key` ve `.Value` yazdırıyor.
 
## Kullanılanlar
 
- C#
- .NET 10
- LINQ
- `string` işlemleri: `ToLower()`, `Trim()`, `Contains()`
- `Dictionary<string, int>` (kategori özeti)
- Miras (inheritance): `Urun` ve `Kategori`, ortak `Id` ve `Ad` taşıyan `BaseEntity` sınıfından türüyor
- Entity Framework Core 10.0.15 (`Microsoft.EntityFrameworkCore.SqlServer` ve `Microsoft.EntityFrameworkCore.Tools`), iki tablo arası ilişki ve `Include`
- SQL Server (veritabanını SSMS ile kontrol ettim)
 
## Dosyalar
 
- `Program.cs`: veritabanından ürünleri (kategorileriyle birlikte, `Include` ile) ve kategorileri okumak (açılıştaki `try-catch` ile), `UrunServisi`'ni oluşturmak ve menü döngüsü. Menüde sorular sorulur, her cevap sorusunun hemen altında kontrol edilir (`TryParse`, `Any`, `Count == 0` ve `continue;` ile menüye dönmek), kategori listesi gösterilir, işi `UrunServisi`'ne yaptırılır. Kategori ekleme (menü 8) için sadece adı sorar ve `urunServisi.KategoriEkle(...)` çağrılır
- `UrunServisi.cs`: menü seçeneklerinin sekiz metodu (`UrunleriListele`, `UrunleriAra`, `StokGuncelle`, `UrunEkle`, `UrunSil`, `UrunOzeti`, `KategoriOzeti`, `KategoriEkle`) ve içlerindeki veritabanı `try-catch` blokları. Sınıf `db`, `urunler` ve `kategoriler` kutularını dışarıdan alıp kendi içinde (`_db`, `_urunler`, `_kategoriler`) saklıyor
- `BaseEntity.cs`: `Urun` ve `Kategori`'nin ortak özelliklerini (Id, Ad) tutan temel sınıf
- `Urun.cs`: bir ürünün bilgileri. `BaseEntity`'den miras alıyor (Id ve Ad oradan geliyor), kendi özellikleri Marka, Fiyat, StokAdedi, KategoriId ve ürünün kategorisine ulaşan `Kategori` özelliği
- `Kategori.cs`: bir kategori. `BaseEntity`'den miras alıyor, kendi içinde ek özellik yok (Id ve Ad `BaseEntity`'den geliyor)
- `StokDbContext.cs`: programla veritabanı arasındaki bağlantı (hangi tabloları yöneteceği, `Urunler` ve `Kategoriler`, ve veritabanının adresi)
- `Migrations` klasörü: EF Core'un veritabanı tablolarını oluşturan ve değiştiren plan dosyaları
 
## Nasıl çalıştırılır?
 
Gereksinimler: .NET 10 ve bilgisayarda çalışan bir SQL Server (`localhost`).
 
1. Projeyi Visual Studio'da açın.
2. Package Manager Console'da `Update-Database` komutunu çalıştırın. `StokTakipDb` veritabanı ve `Urunler` ile `Kategoriler` tabloları oluşur.
3. F5 ile çalıştırın.
 
Dikkat: Bağlantı adresi `StokDbContext.cs` içine yazılı (`Server=localhost;Database=StokTakipDb;Trusted_Connection=True;...`, Windows hesabıyla giriş). SQL Server'ınız farklıysa orayı değiştirmeniz gerekir. Adres yanlışsa program açılışta "Veritabanı bağlantısı kurulamadı" der ve kapanır.
 
Projeyi yeni kurarsanız tablolar **boş** gelir. Kategori listesi boşken ürün eklenemez (program "Kategori bulunamadı. Lütfen önce kategori ekleyin." der). Önce menüden `8 - Kategori Ekle` ile en az bir kategori ekleyin, sonra `4 - Ürün Ekle` ile ürünleri ekleyin. İlk dört ürünü koddan ekleyen satırları `Program.cs`'ten sildim, ürünleri menüden ekleyin.
 
## Nasıl çalıştım?
 
Bu projeyi yapay zekâ ile soru-cevap şeklinde ilerleyerek yaptım. Yapay zekâ bana sorular sordu, ipuçları verdi ve kavramları benzetmelerle (kurabiye kalıbı, tepsi, koli, zarf, sepet ve kasa, kapı görevlisi, depo, oda, tarif kartı, garson ve mutfak, market rafı, öğrenci kartı, kütüphane rafı, kargo takip numarası, iki dükkânın kapısındaki aynı numara tabelası) açıkladı.
 
Kod satırlarını kendim yazdım. Takıldığım yerde ipucu istedim, hatalarımın nedenini sordum. Bazı yerlerde çözümü, bazı yerlerde de cevabı neredeyse veren ipuçlarını yapay zekâ verdi (örneğin `OrderByDescending` ve `Remove` adlarını bir ipucunda doğrudan söyledi, menü 4'ün metodunun içini de kod bloğu olarak verdi, `Include` satırını da neredeyse hazır bir kalıp olarak verdi, ben tek boşluğu doldurdum, `Dictionary`'de `ContainsKey` komutunu ve `++` satırını ipucuyla gösterdi, `BaseEntity` sınıfının adını verdi).
 
Aşama 1'de anlamadığım kodu yapıştırmadım. Aşama 2'de ise bazı kalıpları (`OnConfiguring`, bağlantı adresi, migration komutları, `try-catch` iskeleti, `UrunServisi`'nin constructor satırı) yapay zekâ hazır olarak verdi, ben yazıp çalıştırdım ve bunların mantığı bende hâlâ tam oturmadı. Her değişiklikten sonra programı kendim çalıştırıp test ettim.
 
Kodu bloklara bölüp yapay zekâ yardımıyla satır satır okuyarak gözden geçirdim. Ayrıntısı GELISIM.md'de.
 
Her adımdan sonra commit attım (bir yerde kategori ekleme kodu `Select` denemesini kaldıran commit'in içine girdi, ayrı commit atmayı unuttum). Nerede kendim bulduğumu, nerede yardım aldığımı sürüm sürüm `GELISIM.md` dosyasında yazdım.
 
## Yapay zekâ yardımı
 
Bu projede Claude (yapay zekâ) ile birlikte çalıştım. Dökümü şöyle:
 
**Yapay zekânın yaptığı:**
 
- Projenin planını çıkardı: önce veritabanı olmadan konsol uygulaması (Aşama 1), sonra EF Core ve SQL Server (Aşama 2).
- Konuları benzetmelerle, adım adım anlattı.
- Kalıpları gösterdi: `{ get; set; }` ile özellik yazmak, `List<Urun>` ile `.Add` ve `foreach`, LINQ'nun `Where` ve `=>` yapısı, `OrderBy` yapısı, `Sum` yapısı.
- `OrderByDescending`, `FirstOrDefault` ve `GroupBy` adlarını söyledi. `FirstOrDefault`'ta bulunamazsa `null` döndüğünü ve programın çökebileceğini (NullReferenceException) anlattı. `GroupBy`'ı koli benzetmesiyle ve iç içe `foreach` yerleşimini gösterdi.
- Menü için `while` döngüsünü, `Console.ReadLine()` kullanımını, seçim kutusunun döngüden önce açılması gerektiğini ve `else if` zincirini (iki ayrı `if` ile `else` kullanmanın tuzağını) gösterdi.
- Stok güncelleme için `int.Parse` ve `int.TryParse(..., out int ...)` kalıbını gösterdi. `abc` yazınca programın çökeceğini denememi önerdi, çözüm olarak `TryParse`'ı gösterdi.
- EF Core için gerekli paketleri ve doğru sürümü (10.0.15) söyledi, `DbSet<Urun>` tipini, `OnConfiguring` kalıbını ve bağlantı adresini hazır olarak verdi. `Add-Migration` ve `Update-Database` komutlarını verdi. Hata çıkınca `-Verbose` ile asıl mesajı görmemi söyledi ve hatayı (primary key eksik) açıkladı. `db.SaveChanges()` ve `ToList()` kalıplarını gösterdi.
- "Ürün ekle" menü seçeneğini önerdi (önerisini kabul ettim). Menü 4'te ipuçları verdi: `TryParse` satırlarındaki üç kutuyu (metin kutusu, bool kutusu, sayı kutusu) bir tabloyla açıkladı, `&` yerine `&&` kullanmam gerektiğini ve `if`'in `TryParse` satırlarından sonra gelmesi gerektiğini söyledi, kartın özelliklerine değer atamak için bir örnek satır (`yeniUrun.Ad = yeniUrunAd;`) gösterdi. Eklenen ürünün menü 1'de görünmemesinin nedenini (liste açılışta bir kere okunuyor) açıkladı ve çözüm seçenekleri sundu, `urunler.Add(...)` satırı için boşluk doldurma ipucu verdi.
- Silme menüsünde yapıyı adım adım yönlendirdi: ürünü bulma satırının menü 3'teki gibi yazılabileceğini söyledi, `Remove` adını ipucuyla verdi, hem veritabanından hem listeden çıkarıp `SaveChanges` yapmam gerektiğini söyledi.
- `try-catch` konusunu önerdi ve kalıbın iskeletini gösterdi (`try { } catch { }`). Hangi satırların veritabanına gittiğini (`SaveChanges` ve açılıştaki `ToList()`) söyledi. Menü 5'te `else`'in `try`'ın içinde olması gerektiğini ve boş `catch` yazılmayacağını fark ettirdi. Açılıştaki `try-catch` için `try`'ın dışında kutu açmam gerektiğini (kapsam, "oda" benzetmesi) anlattı ve boşluk doldurma iskeletini verdi. `return;` fikrini söyledi. Bağlantıyı bilerek bozup deneme önerisini (`localhostt`) yaptı.
- "Önce veritabanı (`SaveChanges`), sonra liste" sırasını söyledi (hata olursa liste ile veritabanı ayrışmasın diye). Menü 3'te aynı sorunun sırayla çözülemediğini, çözüm fikrinin `catch` içinde eski stoğu geri koymak olduğunu söyledi. Geri koyma satırı için atamada sol ve sağ tarafın ne olduğunu açıkladı ve boşluk doldurma ipucu verdi.
- Kodu metotlara bölmeyi önerdi. Metodu tarif kartı benzetmesiyle anlattı, metotların dosyanın altına yazıldığını, `public` yazmanın burada hata verdiğini (sınıf yok) söyledi. İlk metoda (`UrunleriListele`) adını verdi, `foreach`'in içinin eksik kopyalandığını fark ettirdi. Menü 4'te neyin menüde (soru, `TryParse`, `if / else`), neyin metotta (kaydetme, `try-catch`) kalacağını ayırdı ve metodun içini kod bloğu olarak verdi (benim kendi satırlarımdı, kutu adları parametre adlarıyla değişti). Çağrıyı yazarken `if / else`'i silmemin riskini (hatalı fiyatla `0` kaydedilmesi) söyledi.
- Metotları ayrı bir sınıfa taşımayı sorduğumda saçma olmadığını söyledi, taşımayı daha sonraya bırakmamı önerdi, ben hemen taşımayı seçtim. Fikri mutfak (`UrunServisi`) ve garson (menü) benzetmesiyle anlattı. Sınıftaki iki alanın türünü (`private StokDbContext`, `private List<Urun>`) söyledi, `private`'in nedenini (malzemeye sadece mutfak dokunsun) açıkladı. Constructor kavramını ve satırın şeklini (`public UrunServisi(StokDbContext db, List<Urun> urunler)`) gösterdi, ilk satırı (`_db = db;`) yazdı ve parametre ile alan farkını anlattı. Constructor'ı sınıfın dışına yazdığımı (fazladan `}`) ve ilk taşıdığım metotta `public` ile `_urunler`'i unuttuğumu, sonra `StokGuncelle`'de `public`'i unuttuğumu fark ettirdi. Nesneyi `Program.cs`'te oluşturan satırın yerini gösterdi ve boşluk doldurma ipucu verdi (`___ ___ = new ___(___, ___);`).
- Hatalarımı bulmam için ipucu verdi (örneğin `=` ile `==` karışıklığı, `Fiyat` yerine `StokAdedi` yazmam, `urun` adını lambda dışında kullanmam, `else`'i yanlış yere yazmam, sınıfa `DbContext` adını vermem, `DbSet` yerine `string` yazmam, listenin adını değiştirmem, Visual Studio'nun gri önerisini kabul edip koda `Trim()` ve `new List<Urun>(db.Urunler)` girmesi, menüde çıkış numarasını iki yerde de değiştirmeyi unutmam, açılışta eski `ToList()` satırını silmemem, metotta eski kutu adlarını bırakmam, `new UrunServisi UrunServisi = ...` yazmam).
- `Count`, `Any` ve `Select` konularını anlattı. `Count`'ta parantezsiz `Count` (listenin kendi sayacı) ile parantezli LINQ `Count()` farkını ve `>` ile `>=` farkını gösterdi, şartlı `Count` için boşluk doldurma ipucu verdi (`urunler.Count(urun => urun.______ > ____)`). `Any`'de yazı alanıyla (`Ad`) karşılaştırmam gerektiğini, sayı alanıyla (`StokAdedi`) yazının karşılaştırılamayacağını söyledi ve "yok" cevabını da test etmemi önerdi. `Select` için yazılışı (`urun => urun.______`) ve `foreach`'te türün `string` olması gerektiğini, `var adlar` satırının `foreach`'ten önce gelmesi gerektiğini söyledi. `=`, `==` ve `=>` farkını açıkladı, istediğimde `Count` satırını parça parça anlattı.
- Aynı isimde ürün eklenmesini `Any` ile engelleme fikrini ve "ürün özeti" menüsü fikrini (toplam sayı ve az stoklu ürün sayısı) yapay zekâ önerdi, özetin altına az stoklu ürünlerin adlarını yazma fikrini de o söyledi. Aynı isim kontrolü için boşluk doldurma ipucu verdi (`bool varMi = _urunler.Any(urun => urun.Ad == ______);`), `if / else` kalıbını hatırlattı ve kontrolün ekleme kodundan önce yapılması gerektiğini söyledi. `UrunOzeti`'nin parantezinin boş olması gerektiğini (liste zaten sınıfın kendi rafında) anlattı, `Where` satırı için eski `azStokluUrunler` denememe bakmamı söyledi. `<` ile `<=` farkını ve ekrandaki yazının şartla uyuşması gerektiğini (100 dahil mi) fark ettirdi, başlık satırının ayrı olması gerektiğini ve yazıları sadeleştirmemi söyledi. Menüde çıkış numarasının 7'ye kayacağını hatırlattı.
- `string` işlemlerini gösterdi: `ToLower()`, `Trim()` ve `Contains()` komutlarını ve zincirleme kullanımı. `Contains`'in hangi yazının üzerinde çalıştığını (büyük yazı `urun.Ad`, aranan parça parantezin içinde) düzeltti. Aynı isim kontrolünde, güncellemede ve silmede `Contains` yerine `==` kalması gerektiğini söyledi ve `Süt Tozu` örneğiyle açıkladı. `ToLower()`'ı yanlış yere (`FirstOrDefault`'a, takma ada) eklememi, `aranacakUrun` tarafına `Trim()` ve `ToLower()` eklemeyi unutmamı, noktalama ve parantez hatalarımı adım adım ipuçlarıyla düzelttirdi.
- Tablolar arası ilişkiyi (Kategori) önerdi ve market rafı, öğrenci kartı ve kütüphane rafı benzetmeleriyle anlattı: ürünün üstünde raf numarası (`KategoriId`) durur, `Kategori` ayrı bir sınıf ve tablodur. `Kategori`'yi `Urun`'un içine yazdığımı, `KategoriId`'yi `string` yaptığımı ve `Kategori` sınıfına koyduğumu, ürünün kendi `Id`'si ile `KategoriId`'yi karıştırdığımı (Ekmek'e 2 yazmam) fark ettirdi. Migration komutlarını verdi, ilk `Add-Migration`'daki kırmızı hata için `-Verbose` önerdi, komutların tek tek yazılması gerektiğini söyledi. `Kategori Kategori` özelliğinin yabancı anahtar (foreign key) kuralı getirdiğini anlattı. `Include`'ı ve neden gerektiğini (kargo takip numarası benzetmesiyle) anlattı, satırın neredeyse hazır kalıbını verdi. Menü 4'te kategori seçtirmek için iki yol (numara ya da isim) sundu, kategori listesini okuma ve `foreach` ile gösterme kalıplarını boşluk doldurma olarak verdi. `kategoriVarMi` satırında yanlış listeyi (`urunler`) ve yanlış adı (`urunVarMi`) kullandığımı fark ettirdi.
- Ürün eklerken kontrolleri sorulardan hemen sonraya alma fikrini söyledi. Aynı isim kontrolü için `UrunServisi.cs`'teki satıra bakmamı söyledi. Menü döngüsünde `return;` yazarsam bütün programın biteceğini, menüye dönmek için `continue;` gerektiğini anlattı. `!` (değil) işaretini ve `||` kullanımını gösterdi, `!kategoriler` ve `!kategoriler.Count()` yazdığımda `!`'in sadece `bool` değerlere uygulanabildiğini söyledi ve `kategoriler.Count == 0` için boşluk doldurma ipucu verdi. Her kontrol öne alınınca büyük `if / else`'in gereksiz kaldığını fark ettirdi, `UrunEkle` çağrısını da silmiş olduğumu fark ettirip geri yazdırdı.
- `Dictionary`'yi anlattı: etiket ve değer mantığını, "her kategoride kaç ürün var" için hangi türlerin gerektiğini (`<string, int>`) sorularla buldurdu. `ContainsKey` komutunu ipucuyla gösterdi, "yoksa 1 yaz, varsa 1 artır" mantığını ve `else` kolunda `++` ipucunu verdi, `foreach`'te `.Value` için ipucu verdi.
- Mirası anlattı: ortak özellikleri (`Id` ve `Ad`) tek bir temel sınıfta tutma fikrini iki dükkânın kapısındaki aynı numara tabelası benzetmesiyle gösterdi. `Urun.cs` ve `Kategori.cs`'e bakıp ortak özellikleri bulmamı istedi. Temel sınıfın adını (`BaseEntity`) verdi ve anlamını açıkladı (Base temel, Entity EF Core'da tablosu olan sınıf, ad zorunlu değil). Yeni dosyayı Solution'a değil projeye eklemem gerektiğini söyledi. `:` işaretini `StokDbContext : DbContext` satırına bakarak hatırlattı. Özellik adının projedeki gibi `Ad` olması gerektiğini (ben `Name` yazmıştım), `StokDbContext.cs`'in sonunda fazladan ikinci bir `StokDbContext` sınıfı olduğunu ve `Kategori`'deki `Id` ve `Ad` satırlarının silinmesi gerektiğini fark ettirdi.
- Menüden kategori ekleme fikrini önerdi. Aynı isim kontrolü için `urunVarMi` satırına bakmamı söyledi. `yeniKategori.Ad = ...` satırı için kalıbın nerede olduğunu gösterdi. Tepsiye ekleme satırını (`kategoriler.Add(yeniKategori);`) unuttuğumu ve neden gerektiğini hatırlattı. `try`'ın içinde sadece veritabanına giden satırların olması gerektiğini söyledi (soruları, kontrolü ve `Ad` atamasını ilk yazışta `try`'ın içine almıştım). `try-catch`'i önce `UrunServisi.cs`'e yazılacakmış gibi yönlendirdi, menü 8'in kodu `Program.cs`'te olduğu için orada yazmam gerektiğini ben fark ettirdim, sonra yapay zekâ düzeltti. Menü yazısındaki çıkış numarasının kayacağını hatırlattı. Menüden çıkınca çalışan `Select` denemesinin hangi satırlar olduğunu gösterdi, yorum satırı yapmayı ben yaptım.
- Kategori eklemeyi `UrunServisi`'ne taşıma fikrini ve metodun adını (`KategoriEkle`) önerdi. Kategori rafının (alan, constructor parametresi, atama) eksik olduğunu söyledi ve boşluk doldurma ipuçları verdi. `_urunler` alanını ikinci kez yazdığımı ("Ambiguity" hatası), alanın sonuna fazladan `>` koyduğumu, metotta `continue;` yerine `return;` gerektiğini, kopyalarken metodun kapanış parantezinin eksik kaldığını ve gereksiz `using Microsoft.IdentityModel.Tokens;` satırını fark ettirdi. `Program.cs`'teki silinecek eski satırları (LINQ denemeleri, ürün kartı satırları, kategori denemeleri) onayladı ve gösterdi.
- Veritabanı kesintisi testini (SQL Server servisini durdurmak) önerdi ve nasıl yapılacağını anlattı. Başarısız `SaveChanges`'ten sonra nesnenin EF Core'un takibinde kaldığını (hata veren kategorinin sonradan kendiliğinden kaydedilmesi) bu testle ortaya çıkardı ve nedenini açıkladı. `catch` içinde `Remove` ve `EntityState.Unchanged` ile temizleme fikrini söyledi. `UrunEkle`'de `Remove`'un ürünü ada göre listede arayarak yazılamayacağını (`null` gelir, `catch` içinde program çökerdi), `yeniUrun`'un `try`'ın dışında açılması gerektiğini ve `Detached` yerine `Unchanged` gerektiğini fark ettirdi.
- Boş ad denemesini önerdi, `string.IsNullOrWhiteSpace` kalıbını gösterdi ve SSMS'te `SELECT` ile bakıp `DELETE ... WHERE Id IN (...)` ile silme komutunu verdi.
- Çalışma notlarının ve bu README'nin ilk taslağının yazılmasına yardım etti.
 
**Benim yaptığım:**
 
- `Urun` sınıfını ve özelliklerini, `Program.cs` ve `UrunServisi.cs` içindeki bütün kod satırlarını kendim yazdım (ürünleri eklemek, menü, listeleme, arama, stok güncelleme, ürün ekleme, ürün silme, kategori ekleme, `try-catch` blokları, metotlar).
- Ürün için hangi bilgileri tutacağımı (Ad, Marka, Fiyat, StokAdedi) kendim düşündüm.
- LINQ satırlarındaki şartları (`urun.Fiyat > 20`, `urun.StokAdedi < 100`, `urun.Ad == "Peynir"`), `foreach` döngülerini, `FirstOrDefault` sonrası `if (... != null)` / `else` kontrolünü kendim yazdım.
- Menüde hangi seçeneklerin olacağına karar verdim: listele, ara, stok güncelle, çıkış kendi seçimimdi, ürün eklemeyi yapay zekâ önerdi ve kabul ettim, ürün silmeyi ben istedim, kategori eklemeyi yapay zekâ önerdi ve kabul ettim. Çıkış yazınca kullanıcının bunu görmesi gerektiğini ve listede stoğun da görünmesi gerektiğini kendim fark ettim.
- `while` şartını (`secim != "9"`), `if / else if / else` zincirini, ürün arama, stok güncelleme, ürün ekleme ve ürün silme bloklarını yazdım. Ürün ekleme formundaki soruları, `TryParse` satırlarını, kartın özelliklerine değer atamayı ve `db.Urunler.Add` / `SaveChanges` satırlarını yazdım. Silmede `db.Urunler.Remove`, `urunler.Remove` ve `SaveChanges` satırlarını yazdım.
- `StokDbContext` sınıfını ve `using` satırını yazdım, `Urun`'a `Id` özelliğini ekledim. `db.Urunler.Add(...)` satırını `urunler.Add(...)` kalıbına bakarak ve `ToList()` ile okuma satırını yazdım (`ToList()` adını yapay zekâ söyledi). Stok güncellemedeki `db.SaveChanges();` satırını yapay zekânın boşluk doldurma ipucuyla yazdım ve doğru yere koydum. SSMS'te tabloyu ve ürünleri kontrol ettim. Ürün ekleme satırlarını çalıştırmadan yorum yapınca tabloya girmediklerini kendim fark ettim.
- Menü 4 ve menü 3'ün `try-catch`'ini ilk denemede doğru yazdım (menü 5'te öğrendiğim kalıbı uyguladım), menü 5'te ipuçlarıyla düzelttim. Açılıştaki `try-catch`'i iskelet ve boşluk doldurma ipuçlarıyla yazdım, `catch` mesajını ve `return;` satırını ben yazdım. Ekleme ve silmede sırayı (önce `SaveChanges`, sonra liste) kendim düzelttim. `localhostt` testini yapıp geri aldım. Menü 3'te `eskiStok` kutusunu ve doldurma satırını ipucuyla yazdım, `catch` içindeki geri koyma satırını (`bulunanUrun.StokAdedi = eskiStok;`) boşluk doldurma ipucuyla yazdım.
- Menü 1'in metodunu ve çağrısını ipuçlarıyla (`public` hatası ve `foreach` içinin eksik kopyalanması dahil) yazdım. Menü 2, 3 ve 5'in metotlarını parametreleriyle (`string aranacakUrun` gibi) ve menüdeki çağrılarıyla kendim yazdım. Menü 4'te metodu yazarken karıştım (neyin menüde neyin metotta kalacağı), yapay zekâ ayırmama yardım etti, parametre adlarını düzeltmeyi ve çağrıyı `if / else`'in içine geri koymayı ben yaptım.
- `UrunServisi.cs` dosyasını ekledim, iki alana `_db` ve `_urunler` adlarını verdim (alt çizgili adı ben seçtim). Constructor'ı sınıfın içine taşıdım (ilk denemede dışarıda kalmıştı) ve ikinci satırı (`_urunler = urunler;`) yazdım. `Program.cs`'te nesneyi oluşturan satırı (`UrunServisi urunServisi = new UrunServisi(db, urunler);`) ipuçlarıyla yazdım (`urunServisi` adını ben seçtim). Beş metodu kopyalayıp sınıfa taşıdım (`public` eklemek, `urunler` → `_urunler`, `db` → `_db`), menülerde çağrıları `urunServisi.` ile yazdım, eski metotları `Program.cs`'ten sildim. `UrunleriAra`, `UrunEkle` ve `UrunSil`'i ilk denemede doğru yaptım.
- `Count`, `Any` ve `Select` satırlarını `Program.cs`'in altındaki deneme alanında kendim yazdım (ipuçlarıyla: şartlı `Count`'ta önce fiyata göre, sonra stoğa göre yazdım, `Any`'de önce yanlış alanı (`StokAdedi`) yazıp sonra `Ad`'a düzelttim, `Select`'te önce parantez içini eksik yazdım). "Var" ve "yok" cevaplarını ikisini de test ettim.
- Aynı isim kontrolünü `UrunEkle`'ye ekledim: `bool urunVarMi = _urunler.Any(urun => urun.Ad == yeniUrunAd);` satırını boşluk doldurma ipucuyla yazdım (değişkenin adını ben seçtim), ürün varsa uyarı yazıp `return;` ile metodu bitirmeyi ve uyarı mesajını kendim yazdım (ilk mesajı soru gibi yazmıştım, düzelttim). Var olan ürünü (Süt) eklemeyi, yeni ürünü (Elma) eklemeyi ve programı kapatıp açıp Elma'nın durduğunu kontrol ettim.
- `UrunOzeti` metodunu yazdım: toplam sayı için `_urunler.Count`, az stoklu sayı için eski denememdeki `Count` satırını uyarlayarak `_urunler.Count(urun => urun.StokAdedi <= 100)`, az stoklu ürünleri listelemek için eski `azStokluUrunler` denememe bakarak `Where` ve `foreach` yazdım. Adı ve stoğu birlikte göstermek için `Select` yerine tam ürünü gezmeyi kendim seçtim. Yazıları (başlık, "100 ve altında" ifadesi, ` - ` biçimi) kendim yazdım ve sadeleştirdim. Menüye bağladım: çıkış numarasını 7'ye kaydırdım (menü yazısı, `while` şartı ve çıkış dalı), `"6"` dalında `urunServisi.UrunOzeti();` çağrısını yazdım. Menü 6'yı ve çıkışı test ettim.
- Aramayı, aynı isim kontrolünü, stok güncellemeyi ve silmeyi `Trim().ToLower()` ile büyük / küçük harf ve boşluğa duyarsız yaptım: arama satırını (`urun.Ad.Trim().ToLower().Contains(aranacakUrun.Trim().ToLower())`) ipuçlarıyla yazdım. Aynı isim kontrolünü ilk denemede doğru yazdım. Stok güncelleme ve silmede aynı değişikliği yapay zekâ söylemeden önce kendim yaptım. Arama için `Contains`, aynı mı kontrolü için `==` kalması gerektiğini örnekle öğrendim. Güncelleme ve silmeyi kapatıp açarak test ettim (silmeyi gerçek ürünlerle denememek için `DENEME` adlı bir ürünle).
- `Kategori` sınıfını ayrı dosyada yazdım (ilk denemelerimde yanlış yere ve yanlış türle yazmıştım, düzelttim). `Urun`'a `KategoriId` ve `Kategori` özelliklerini ve `StokDbContext`'e `Kategoriler` satırını yazdım. Migration komutlarını (yapay zekâ verdi) çalıştırdım, SSMS'te tabloları kontrol ettim. Üç kategoriyi ve altı ürünün `KategoriId` atamalarını koddan yazdım (yanlış özellik, yanlış tür ve yanlış numara hatalarımı düzelttim) ve SSMS'te doğruladım. `Include` satırındaki boşluğu doldurdum. Listede kategori adını gösterdim. Menü 4'te kategori listesini `foreach` ile gösterdim (iki boşluğu ben doldurdum), kategori numarasını `TryParse` ile çevirdim, `UrunEkle`'ye parametreyi ekledim, `Any` ile `kategoriVarMi` kontrolünü ve hata mesajını yazdım. Portakal'ı ekleyip kapatıp açarak test ettim, geçersiz kategori girişlerini (`99`, `abc`, `132dasdas`) denedim.
- Ürün eklerken ad, fiyat, stok ve kategori kontrollerini sorularının hemen altına yazdım (`continue;` ile menüye dönmek). Aynı isim kontrolünü `UrunServisi.cs`'teki satıra bakarak menüye uyarladım. Artık gereksiz kalan büyük `if / else`'i sildim, silerken `UrunEkle` çağrısını da silmiştim, boşluk doldurma ipucuyla geri yazdım. Geçersiz fiyat, stok ve kategori girişlerini ve geçerli kategoriyle ürün eklemeyi (kapatıp açarak) test ettim, menü 3'te `abc` testini de yaptım, yanlış yazdığım `Portakal` ürününü düzelttim.
- `KategoriOzeti` metodunu yazdım: `Dictionary<string, int>` türünü, `if (!kategoriSayilari.ContainsKey(...))` kalıbını (boşluk doldurma ve ipuçlarıyla), ilk ürünü `= 1` ile saymayı ve `foreach` ile `.Key` ve `.Value` yazdırmayı. `++` satırını ipucuyla tamamladım. Menüye bağladım (7 Kategori özeti) ve çıktıyı ürün listesiyle karşılaştırıp kontrol ettim.
- Mirası uyguladım: `BaseEntity.cs` dosyasını projeye ekledim (ilk denemede yanlış yere, Solution'a sağ tıklamıştım), `Id` satırını `Urun.cs`'e bakarak yazdım, `Ad` satırını ipucuyla düzelttim (ilk denemede türsüz ve adsız, sonra `Name` yazmıştım). `Kategori` ve `Urun` sınıf başlıklarını `: BaseEntity` yaptım, ikisindeki tekrarlanan `Id` ve `Ad` satırlarını sildim, `StokDbContext.cs`'teki fazladan sınıfı sildim. Menü 1, menü 7, ürün ekleme ve silme ile kapatıp açma testlerini yaptım (veritabanı tablolarında değişiklik olmadı, migration gerekmedi).
- Kategori ekleme menüsünü (menü 8) yazdım: soruyu, `kategoriVarMi` kontrolünü (`urunVarMi` satırına bakarak, `Trim().ToLower()` ile), `continue;` satırını, `new Kategori()` ve `Ad` atamasını, `db.Kategoriler.Add` ve `SaveChanges` satırlarını, tepsiye ekleme satırını (önce unutmuştum, hatırlatılınca yazdım), `try-catch`'i ve mesajları yazdım. Çıkışı 9'a kaydırdım (menü yazısı, `while` şartı ve çıkış dalı). Yeni kategori ekleme, aynı isimde (küçük harfle) ekleme, yeni kategoriyle ürün ekleme ve programı kapatıp açma testlerini yaptım. Menüden çıkınca çalışan `Select` denemesini yorum satırı yaptım.
- Kategori eklemeyi `UrunServisi`'ne taşıdım: `KategoriEkle` metodunun başlığını ve parametresini yazdım, `_kategoriler` alanını, constructor parametresini ve atamayı yazdım (ipuçlarıyla), `Program.cs`'te `new UrunServisi` satırına `kategoriler`'i ekledim, menü 8'in kodunu metoda taşıyıp isimleri uyarladım, menü 8'i sadeleştirdim. `Program.cs`'teki eski LINQ denemelerinin silinecek olduğunu söyledim, eski satırları sildim. SQL Server servisini durdurarak menü 3, 4, 5 ve 8'in hata yollarını denedim, `KategoriEkle`, `UrunEkle` ve `UrunSil`'in `catch`'lerine temizleme satırlarını yazdım (ipuçlarıyla), `new Urun()` satırını `try`'ın üstüne taşıdım. SSMS'te test verilerini `DELETE` ile sildim. `KategoriEkle` ve `UrunEkle`'ye boş ad kontrolünü yazdım ve denedim.
- Programı farklı girdilerle (olan ürün, olmayan ürün, geçersiz seçim, harf girişi, geçersiz fiyat ve stok, geçersiz kategori, ürün ekleme, ürün silme, kategori ekleme, bağlantıyı bozmak, SQL Server servisini durdurmak, boş ad girmek, çıkış, programı kapatıp açmak, aynı isimde ürün ve kategori eklemek, büyük / küçük harf ve boşluklu yazılar, kısmi arama, ürün özeti, kategori özeti) kendim test ettim. Her adımdan sonra commit attım.
 
Yani kavramları ve kalıpları yapay zekâ gösterdi, programı ben yazdım. Birçok yerde ipucu aldım.
 
## Bu projede öğrendiklerim
 
- **Sınıf ve özellik:** kendi `Urun` sınıfımı yazmak, `{ get; set; }`, kalıptan (`new Urun()`) ürün üretmek
- **Liste:** `List<Urun>` ile kendi sınıfımı listede tutmak, `Add`, `Remove`, `foreach`
- **LINQ:** `Where`, `OrderBy` / `OrderByDescending`, `Sum`, `FirstOrDefault`, `GroupBy` ve `=>` (lambda) yapısı
- **`Count`, `Any` ve `Select`:** `Count(şart)` şarta uyanları sayar (parantezsiz `Count` listenin kendi sayacıdır), `Any(şart)` şarta uyan var mı diye `true` / `false` verir, `Select` her üründen sadece bir parçayı alır. `>` ile `>=` arasındaki fark sınırdaki değeri (örneğin tam 100'ü) sayar ya da saymaz. `=` koymak, `==` karşılaştırmak, `=>` "her ürün için şunu yap" demek
- **`string` işlemleri:** `ToLower()` büyük harfleri küçültür, `Trim()` baştaki ve sondaki boşlukları siler, komutlar soldan sağa arka arkaya çalışır (`Trim().ToLower()`). `Contains()` büyük yazının üzerinde çağrılır, aranan parça parantezin içine yazılır (`"Peynir".Contains("pey")`). Karşılaştırırken iki tarafı da aynı hâle getirmek gerekir. Arama için `Contains` (kısmi eşleşme), aynı mı kontrolü, güncelleme ve silme için `==` kullanılır (yoksa `Süt Tozu` varken `Süt` eklenemezdi)
- **`Dictionary`:** etiket (key) ve değer (value) ikilisi tutar, bir şeyi etiketle bulmak ve saymak için kullanılır (`List` ise sırayla gezmek içindir). `Dictionary<string, int>`: etiket yazı (kategori adı), değer sayı (ürün sayısı). `ContainsKey(etiket)` etiketin sözlükte olup olmadığını söyler, `sozluk[etiket] = 1` ile yeni etiket eklenir, `sozluk[etiket]++` ile değer artırılır, `foreach` ile gezerken `.Key` etiketi, `.Value` değeri verir
- **Miras (inheritance):** birden fazla sınıfta tekrar eden özellikleri tek bir temel sınıfa (`BaseEntity`) koyup diğer sınıfların ondan türemesi (`public class Urun : BaseEntity`). `:` işareti "şundan miras al" demek (`StokDbContext : DbContext` satırındaki `:` ile aynı anlam). Türeyen sınıf temel sınıfın özelliklerini (`Id`, `Ad`) kendi içinde yazmadan kullanır, tekrar eden satırlar silinir. `Base` temel demek, `Entity` EF Core'da veritabanında tablosu olan sınıf demek, ad zorunlu değil, alışkanlık. Veritabanı tabloları değişmediği için migration gerekmedi
- **null kavramı:** `FirstOrDefault` bulamazsa `null` döner, kontrol etmezsem program çöker
- **Menü:** `while` ile çıkış seçilene kadar tekrarlamak, `else if` zinciri, `Console.ReadLine()`, yeni menü maddesi eklenince çıkış numarasını üç yerde (menü yazısı, `while` şartı, çıkış dalı) güncellemek
- **`int.TryParse` ve `decimal.TryParse`** ile güvenli sayı alma ve `Parse` ile farkı, iki şartı `&&` ile birleştirmek
- **Kontrolü sorunun hemen altında yapmak:** kod yukarıdan aşağı çalıştığı için `TryParse` kutusu `ReadLine`'ın hemen altında hesaplanır, hemen kontrol edilir. Geçersizse `continue;` menü döngüsünde menüye geri döndürür (`return;` ise bütün programı bitirirdi). `!` (değil) sadece `bool` kutularına uygulanır: `true` iyi haber olan kutuda (`fiyatGecerli`) `!` ile kötü durum yakalanır, `true` kötü haber olan kutuda (`urunVarMi`) `!` gerekmez. Listenin boş olup olmadığına `Count == 0` ile bakılır (`!kategoriler` olmaz). `||` iki şarttan biri doğruysa `true` verir
- Bulunan ürün listedeki aynı üründür: özelliğini değiştirince listedeki ürün de değişir
- **Entity Framework Core:** `DbContext` (kapı görevlisi), `DbSet<Urun>` (veritabanına bağlı tepsi), bağlantı adresi
- **Migration:** `Add-Migration` ile plan çizmek, `Update-Database` ile veritabanını ve tabloyu oluşturmak, primary key (`Id`) gerekliliği. Komutlar Package Manager Console'a tek tek yazılır (arka arkaya yapışınca hata verir)
- **Tablolar arası ilişki:** ürün tablosunda sadece kategori numarası (`KategoriId`) durur, kategorinin adı ayrı tabloda (`Kategori`) tutulur. Numara "çok" olan tarafta (`Urun`'da) durur. `Urun`'daki `Kategori Kategori` özelliği veritabanına yabancı anahtar (foreign key) kuralı getirir: `KategoriId` sadece var olan bir kategorinin numarası olabilir. Ürünün kendi `Id`'si ile `KategoriId` farklı şeylerdir
- **`Include`:** ürünler okunurken bağlı tablonun da yanında getirilmesini söyler. `Include` olmadan `urun.Kategori` boş (`null`) gelir ve `urun.Kategori.Ad` programı çökertir
- **`Add`, `Remove` ve `SaveChanges`:** ürün sepete eklenir ya da silinmek üzere işaretlenir, `SaveChanges` ile veritabanına kaydedilir. `ToList()` ile veritabanından okumak
- **Veritabanı ve liste ayrı yerlerdir:** `ToList()` listeyi açılışta bir kere doldurur, ekleme ve silmede hem veritabanını hem listeyi güncellemek gerekir (ürün için de kategori için de aynı). Sıra önemli: önce veritabanı (`SaveChanges`), sonra liste. `SaveChanges` hata verirse sonraki satırlar çalışmaz, böylece ikisi birbirinden ayrılmaz
- **`try-catch`:** hata olabilecek satırı `try { }` içine koymak, hata olursa `catch { }` içindeki mesajı yazdırmak, programın çökmemesi. Boş `catch` yazılmaz (hata sessizce kaybolur). `else`, kendi `if`'inin hemen arkasında ve `try`'ın içinde olmalı. `try`'ın içine sadece veritabanına giden satırlar ve ona bağlı başarı mesajı girer (soru sormak, kontrol etmek ve kartı hazırlamak dışarıda kalır, yoksa başka bir hata da "veritabanı hatası" diye görünür). `try-catch` kodun yazıldığı dosyada olur: menü 8'in kodu `Program.cs`'te olduğu için `try-catch`'i de orada
- **`try` ve kutuların görünürlüğü (kapsam):** `try { }` bir oda gibi, içinde açılan kutu dışarıdan görünmez. Bu yüzden `urunler` kutusu `try`'ın dışında açılıp içinde doldurulur. Aynı blokta aynı kutu adı iki kez açılamaz
- **`TryParse` ile `try-catch` farkı:** kullanıcının yanlış yazısı için `TryParse`, bozuk ya da kapalı veritabanı için `try-catch`
- **`return;`** ile programı bitirmek (açılışta bağlantı kurulamazsa) ya da metodu erken bitirmek (aynı isimde ürün varsa)
- **Hata olunca eski değeri geri koymak:** `SaveChanges`'ten önce eski stoğu bir kutuya saklamak, `catch` içinde etiketi o sayıya geri çevirmek
- **Başarısız kayıttan sonra EF Core takibini temizlemek:** `Add` nesneyi EF Core'un takip listesine koyar, `Remove` silinecek diye işaretler. `SaveChanges` hata verirse bunlar orada kalır ve sonraki başarılı `SaveChanges` onları da uygular (hata veren kategori sonradan kendiliğinden kaydedildi). `catch` içinde eklenen nesne için `Remove(nesne)` listeden çıkarır (veritabanına gitmez), silinmek üzere işaretlenen nesne için `Entry(nesne).State = EntityState.Unchanged` işareti geri alır. `Detached` nesneyi tamamen takipten çıkarır, liste içinde duran ürün için uygun değildir. `catch`'te kullanılacak nesne `try`'ın dışında açılmalı (kapsam). Hata yolunu gerçekten denemek için SQL Server servisini durdurdum
- **Boş girdi kontrolü:** `string.IsNullOrWhiteSpace(yazi)` yazı boşsa ya da sadece boşluksa `true` verir. Metodun başında kontrol edilip `return;` ile erken çıkılır
- **Metot:** `void MetotAdi(parametreler) { }` ile bir işi isimli bir tarif kartı gibi ayırmak, menüden `MetotAdi(...)` ile çağırmak. Metodun içinde menüdeki kutular görünmez, malzeme parametre olarak verilir. Dışarıdan malzeme gerekmiyorsa (liste zaten sınıfın kendi rafındaysa, `UrunOzeti` ve `KategoriOzeti` gibi) parantez boş kalır. Soran ve kontrol eden kısım (`TryParse`, `if / else`) menüde, kaydeden kısım (`try-catch`) metotta
- **Metotları ayrı sınıfa taşımak:** sınıfın içinde tutulan kutulara alan (field) denir, `private` olursa sadece sınıfın kendisi kullanır. Constructor, sınıf `new` ile oluşturulurken dışarıdan malzemeyi (`db`, `urunler`) alır ve alanlara koyar (`_db = db;`). Parametre geçici emanettir, alan sınıfın kendi rafıdır, ikisi aynı nesneyi gösterir. Sınıfın dışından çağrılacak metot `public` olmalı, `new` ile nesne oluşturulur (`UrunServisi urunServisi = new UrunServisi(db, urunler);`) ve metot `urunServisi.UrunSil(...)` diye çağrılır. Sınıfın içinde `urunler` yerine `_urunler`, `db` yerine `_db` yazılır
- SSMS ile veritabanını ve tabloları kontrol etmek, `SELECT` ile bakmak, `DELETE FROM ... WHERE Id IN (...)` ile silmek (`WHERE` olmadan bütün satırlar silinir, silmeden önce `SELECT` ile kontrol etmek)
- **Alışkanlıklar:** her değişiklikten sonra test etmek (hem "var" hem "yok" cevabını denemek, veritabanına yazan özellikte programı kapatıp açmak), küçük adımlarla commit atmak, dürüst README, bir şeyi bozup (bağlantı adresi) hata yolunu denemek
 
**En çok zorlandığım konular:** `GroupBy` (özellikle gruplarla çalışırken elimdeki şeyin ürün değil grup olması), `TryParse`'ın `out` mantığı (hâlâ unutuyorum, ürün eklerken de metin kutusu, bool kutusu ve sayı kutusunu karıştırdım), lambda'daki `urun` adının sadece ok işaretinin içinde geçerli olması, Aşama 2'de `DbContext` ile `OnConfiguring` satırı ile migration kavramı, `urunler.Add(...)` satırının neden gerektiği (veritabanı ile listenin ayrı olması, ilk başta anlamadım, sonra oturdu), `try`'ın içinde açılan kutunun dışarıdan görünmemesi (kapsam), menü 3'te eski stoğu geri koyma konusu (önce yarıda bıraktım, sonra bitirdim), menü 4'ü metoda bölmek (neyin menüde neyin metotta kalacağını oturtmak zor oldu) ve constructor (`_db = db;` satırında parametre ile alanın farkı, constructor'ı sınıfın içine yazmak, nesneyi oluşturan satırdaki `new`'ün yeri). `Count` satırını okumakta zorlandım (parçalarını anlattırmam gerekti), `=`, `==` ve `=>` işaretlerini, `Where` ile `Select` farkını (tam ürün mü, tek bilgi mi kalıyor) ve `UrunOzeti`'nin parantezinin neden boş olduğunu (parametre ile sınıfın kendi rafını) karıştırdım. `Contains`'in hangi yazının üzerinde çalışacağı (ilk tahminim ters çıktı), uzun satırlarda parantez saymak, arama (`Contains`) ile aynı mı kontrolü (`==`) farkı, ürünün kendi `Id`'si ile `KategoriId`'yi karıştırmak, `Include`'ın neden gerektiği (benzetmeyle oturdu) ve tablolar arası ilişkinin genel resmi (tekrar anlatım gerekti) zor geldi. `!` işaretinin ne zaman kullanılacağı, `!` ile `Count`'u karıştırmak, menüde `continue;` ile `return;` farkı, `Dictionary`'nin ne işe yaradığı, türlerinin (`<string, int>`) seçimi ve sözlükte sayma mantığı zor geldi. En son eklemelerde `BaseEntity` adının ne anlama geldiği, yeni dosyayı doğru yere (projeye) eklemek, menü 8'de `try-catch`'in hangi dosyaya ve hangi satırlara gireceği ve kategoriyi veritabanına ekledikten sonra listeye de eklemeyi unutmak zor geldi. Versiyon 28'de constructor'a parametre ve atama eklemek (tekrar), `catch`'te hangi nesneye ulaşabildiğim (kapsam), başarısız kayıttan sonra nesnenin EF Core takibinde kalması ve işareti geri almak ile SSMS'te `DELETE` komutunun yazılışı zor geldi. Ayrıca `;`, `=`, `)` gibi işaretleri sık atladım, tekrarla oturdu.
 
## Bilinen sınırlamalar
 
- `try-catch` açılışta ve menü 3, 4, 5, 8'de var. Mesajlar genel ("veritabanı hatası oluştu"), hatanın asıl nedenini göstermiyor. Menü 3, 4, 5 ve 8'in hata yollarını SQL Server servisini durdurarak denedim.
- Ürün adı ve kategori adı boş bırakılamıyor, marka ise boş bırakılabiliyor. Boş ad kontrolü `UrunEkle` ve `KategoriEkle`'nin içinde yapılıyor, bu yüzden ürün eklerken program önce bütün soruları soruyor, boş adı en sonda yakalıyor.
- Aynı isim kontrolü hem menüde (`Program.cs`) hem `UrunEkle`'nin içinde var, iki yerde aynı iş yapılıyor.
- Silme ve stok güncelleme ada göre çalışıyor (büyük / küçük harf ve boşluk fark etmez, ama tam ad gerekir). Aynı adda birden fazla ürün varsa sadece ilk bulunan silinir ya da güncellenir. Silmeden önce onay sorulmuyor.
- Aramada birden fazla ürün eşleşirse (örneğin `e` yazılırsa) sadece ilk bulunan ürün gösteriliyor, eşleşenlerin hepsi listelenmiyor.
- Bağlantı adresi (connection string) `StokDbContext.cs` içine yazılı, ayrı bir ayar dosyasında değil.
- Stok güncellerken ve ürün eklerken negatif sayı da kabul ediliyor (`-5` gibi).
- LINQ'nun `OrderBy`, `Sum`, `GroupBy` ve `Select` denemeleri menüye bağlı değildi ve `Program.cs`'ten silindi. Projede `Where`, `Count`, `Any`, `FirstOrDefault` ve `Dictionary` kullanılıyor.
- Ürün özetindeki "100 ve altı" sınırı kodun içine sabit yazılı, menüden değiştirilemiyor. Ürün özeti (menü 6) kategori bilgisini kullanmıyor. Kategori özeti (menü 7) sadece ürünü olan kategorileri gösteriyor, ürünü olmayan kategori listede çıkmıyor.
- Kategoriler menüden eklenebiliyor ama silinemiyor ve değiştirilemiyor (örneğin yanlış yazılan bir kategori adı menüden düzeltilemez).
- `UrunServisi` hem ekrana yazıyor (`Console.WriteLine`) hem de veritabanıyla konuşuyor, ikisini ayırmadım. Menü ve sorular `Program.cs`'te, `db`, `urunler` ve `kategoriler` orada oluşturulup sınıfa veriliyor.
 
## İleride yapmayı düşündüklerim
 
- [x] Aşama 2: EF Core ve SQL Server ile ürünleri kalıcı olarak veritabanına kaydetmek
- [x] Ürün ekleme ve silme seçenekleri (veritabanıyla)
- [x] Veritabanı hataları için `try-catch` (açılış, menü 3, 4, 5, 8)
- [x] Ekleme ve silmede "önce veritabanı, sonra liste" sırası
- [x] Menü 3'te hata olunca eski stoğu geri koymak
- [x] Kodu metotlara bölmek
- [x] Metotları ayrı bir sınıfa taşımak (`UrunServisi`)
- [x] Aynı isimde ürün eklenmesini engellemek (`Any` ile)
- [x] Ürün özeti menüsü (`Count` ve `Where` ile)
- [x] Aramayı büyük / küçük harf ve boşluğa duyarsız yapmak, kısmi arama (`ToLower`, `Trim`, `Contains`)
- [x] Kategori tablosu ve ürün–kategori ilişkisi (`Include`), ürün eklerken kategori seçtirmek
- [x] Her kategoride kaç ürün olduğunu gösteren özet (`Dictionary`)
- [x] Ürün eklerken kategori ve aynı isim kontrolünü sorulardan hemen sonra yapmak
- [x] Miras (inheritance): `Urun` ve `Kategori` için ortak `Id` ve `Ad` taşıyan temel sınıf (`BaseEntity`)
- [x] Kategorileri menüden eklemek
- [x] Kategori eklemeyi `UrunServisi`'ne taşımak, `Program.cs`'teki kullanılmayan satırları silmek
- [x] Veritabanı kesintisinde başarısız kaydı EF Core takibinden çıkarmak ve menü 3, 4, 5, 8'in hata yollarını gerçek kesintiyle denemek
- [x] Boş kategori adı ve boş ürün adı kontrolü
- [ ] Kategorileri menüden silmek ve değiştirmek
 
👉 Sürüm sürüm detaylı gelişim günlüğü: [GELISIM.md](https://github.com/sukrumete/StokTakip/blob/master/GELISIM.md)
