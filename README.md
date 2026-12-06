# Stok Takip 📦

C# ile yazılmış basit bir konsol stok takip uygulaması. C# öğrenme sürecimdeki beşinci projem. Ürünleri bir SQL Server veritabanında tutuyor (Entity Framework Core ile), listeliyor, ada göre arıyor, stok adedini güncelliyor, yeni ürün ekliyor ve ürün siliyor. Yapılan her değişiklik veritabanına kaydedildiği için program kapanıp açılınca da duruyor. Proje iki aşamada ilerledi: Aşama 1'de veritabanı olmadan listeyle çalıştım, Aşama 2'de aynı projeyi EF Core ve SQL Server ile kalıcı hâle getirdim. Aşama 2'yi planda final sınavlarından sonraya bırakmıştım, finallerden önce başladım.

## Ne yapıyor?

Program açılınca ürünleri veritabanından okur ve bir menü gösterir. Çıkış seçilene kadar menü tekrar eder:

- **Ürünleri listele:** Ad, fiyat ve stok adedi gösterilir
- **Ürün ara:** Ürün adı yazılır, bulunursa ad ve fiyatı gösterilir, bulunamazsa "Bulunamadı" der
- **Stok güncelle:** Ürün adı yazılır, mevcut stok gösterilir, yeni stok adedi sorulur ve güncellenir, değişiklik veritabanına kaydedilir. Ürün bulunamazsa uyarır. Yeni stok sayı değilse (örneğin `abc`) program çökmez, "Geçersiz stok adedi" der
- **Ürün ekle:** Ad, marka, fiyat ve stok adedi sorulur, yeni ürün veritabanına kaydedilir ve listede de görünür. Fiyat veya stok sayı değilse ürün eklenmez, "Geçersiz fiyat veya stok adedi" der
- **Ürün sil:** Silinecek ürünün adı yazılır, bulunursa veritabanından ve listeden silinir. Bulunamazsa "Bulunamadı" der
- **Çıkış:** "Çıkış yapılıyor..." yazıp programı bitirir

Menüde olmayan bir seçim yazılırsa "Geçersiz seçim" der ve menüye döner.

İlk dört ürünü (Süt, Ekmek, Peynir, Yoğurt: ad, marka, fiyat ve stok adedi) ilk seferde koddan ekleyip veritabanına kaydettim. Sonrasında ürünleri menüden ekledim ve sildim.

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

Ürün ekleme ve silme örneği:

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

Hatalı girişte örnek çıktı:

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

## LINQ denemeleri

Projenin ilk yarısında listeyi LINQ ile sorguladım: `Where` (süzme), `OrderBy` / `OrderByDescending` (sıralama), `Sum` (toplama), `FirstOrDefault` (tek ürün bulma, boş gelirse kontrol) ve `GroupBy` (markaya göre gruplama). Bu denemeler çalıştı ama menüye bağlı değil: `Program.cs` içinde yorum satırı olarak duruyor. Menüde sadece `FirstOrDefault` (arama, stok güncelleme ve silme için) kullanılıyor.

## Kullanılanlar

- C#
- .NET 10
- LINQ
- Entity Framework Core 10.0.15 (`Microsoft.EntityFrameworkCore.SqlServer` ve `Microsoft.EntityFrameworkCore.Tools`)
- SQL Server (veritabanını SSMS ile kontrol ettim)

## Dosyalar

- `Program.cs`: veritabanından ürünleri okumak, menü ve menü seçeneklerinin kodu
- `Urun.cs`: bir ürünün bilgileri (Id, Ad, Marka, Fiyat, StokAdedi)
- `StokDbContext.cs`: programla veritabanı arasındaki bağlantı (hangi tabloyu yöneteceği ve veritabanının adresi)
- `Migrations` klasörü: EF Core'un veritabanı tablosunu oluşturan plan dosyası

## Nasıl çalıştırılır?

Gereksinimler: .NET 10 ve bilgisayarda çalışan bir SQL Server (`localhost`).

1. Projeyi Visual Studio'da açın.
2. Package Manager Console'da `Update-Database` komutunu çalıştırın. `StokTakipDb` veritabanı ve `Urunler` tablosu oluşur.
3. F5 ile çalıştırın.

Dikkat: Bağlantı adresi `StokDbContext.cs` içine yazılı (`Server=localhost;Database=StokTakipDb;Trusted_Connection=True;...`, Windows hesabıyla giriş). SQL Server'ınız farklıysa orayı değiştirmeniz gerekir. Projeyi yeni kurarsanız tablo **boş** gelir, ürünleri menüdeki "Ürün Ekle" seçeneğiyle ekleyebilirsiniz. `Program.cs`'te ilk dört ürünü koddan ekleyen satırlar (`db.Urunler.Add(...)` ve `db.SaveChanges()`) yorum satırı olarak duruyor, istenirse yorumları bir kere açıp çalıştırıp tekrar yorum yapmak gerekir (yoksa her çalıştırmada aynı ürünler tekrar eklenir).

## Nasıl çalıştım?

Bu projeyi yapay zekâ ile soru-cevap şeklinde ilerleyerek yaptım. Yapay zekâ bana sorular sordu, ipuçları verdi ve kavramları benzetmelerle (kurabiye kalıbı, tepsi, koli, zarf, sepet ve kasa, kapı görevlisi, depo) açıkladı.

Kod satırlarını kendim yazdım. Takıldığım yerde ipucu istedim, hatalarımın nedenini sordum. Bazı yerlerde çözümü, bazı yerlerde de cevabı neredeyse veren ipuçlarını yapay zekâ verdi (örneğin `OrderByDescending` ve `Remove` adlarını bir ipucunda doğrudan söyledi).

Aşama 1'de anlamadığım kodu yapıştırmadım. Aşama 2'de ise bazı kalıpları (`OnConfiguring`, bağlantı adresi, migration komutları) yapay zekâ hazır olarak verdi, ben yazıp çalıştırdım ve bunların mantığı bende hâlâ tam oturmadı. Her değişiklikten sonra programı kendim çalıştırıp test ettim.

Her adımdan sonra commit attım. Nerede kendim bulduğumu, nerede yardım aldığımı sürüm sürüm `GELISIM.md` dosyasında yazdım.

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
- Hatalarımı bulmam için ipucu verdi (örneğin `=` ile `==` karışıklığı, `Fiyat` yerine `StokAdedi` yazmam, `urun` adını lambda dışında kullanmam, `else`'i yanlış yere yazmam, sınıfa `DbContext` adını vermem, `DbSet` yerine `string` yazmam, listenin adını değiştirmem, Visual Studio'nun gri önerisini kabul edip koda `Trim()` girmesi, menüde çıkış numarasını iki yerde de değiştirmeyi unutmam).
- Notlarımın ve bu README'nin ilk taslağının yazılmasına yardım etti.

**Benim yaptığım:**

- `Urun` sınıfını ve özelliklerini, `Program.cs` içindeki bütün kod satırlarını kendim yazdım (ürünleri eklemek, menü, listeleme, arama, stok güncelleme, ürün ekleme, ürün silme).
- Ürün için hangi bilgileri tutacağımı (Ad, Marka, Fiyat, StokAdedi) kendim düşündüm.
- LINQ satırlarındaki şartları (`urun.Fiyat > 20`, `urun.StokAdedi < 100`, `urun.Ad == "Peynir"`), `foreach` döngülerini, `FirstOrDefault` sonrası `if (... != null)` / `else` kontrolünü kendim yazdım.
- Menüde hangi seçeneklerin olacağına karar verdim: listele, ara, stok güncelle, çıkış kendi seçimimdi, ürün eklemeyi yapay zekâ önerdi ve kabul ettim, ürün silmeyi "ekleyelim" diyerek ben istedim. Çıkış yazınca kullanıcının bunu görmesi gerektiğini ve listede stoğun da görünmesi gerektiğini kendim fark ettim.
- `while` şartını (`secim != "6"`), `if / else if / else` zincirini, ürün arama, stok güncelleme, ürün ekleme ve ürün silme bloklarını yazdım. Ürün ekleme formundaki soruları, `TryParse` satırlarını, kartın özelliklerine değer atamayı ve `db.Urunler.Add` / `SaveChanges` satırlarını yazdım. Silmede `db.Urunler.Remove`, `urunler.Remove` ve `SaveChanges` satırlarını yazdım.
- `StokDbContext` sınıfını ve `using` satırını yazdım, `Urun`'a `Id` özelliğini ekledim. `db.Urunler.Add(...)` satırını `urunler.Add(...)` kalıbına bakarak ve `ToList()` ile okuma satırını yazdım (`ToList()` adını yapay zekâ söyledi). Stok güncellemedeki `db.SaveChanges();` satırını yapay zekânın boşluk doldurma ipucuyla yazdım ve doğru yere koydum. SSMS'te tabloyu ve ürünleri kontrol ettim. Ürün ekleme satırlarını çalıştırmadan yorum yapınca tabloya girmediklerini kendim fark ettim.
- Programı farklı girdilerle (olan ürün, olmayan ürün, geçersiz seçim, harf girişi, geçersiz fiyat ve stok, ürün ekleme, ürün silme, çıkış, programı kapatıp açmak) kendim test ettim. Her adımdan sonra commit attım.

Yani kavramları ve kalıpları yapay zekâ gösterdi, programı ben yazdım. Birçok yerde ipucu aldım, bunu saklamıyorum.

## Bu projede öğrendiklerim

- **Sınıf ve özellik:** kendi `Urun` sınıfımı yazmak, `{ get; set; }`, kalıptan (`new Urun()`) ürün üretmek
- **Liste:** `List<Urun>` ile kendi sınıfımı listede tutmak, `Add`, `Remove`, `foreach`
- **LINQ:** `Where`, `OrderBy` / `OrderByDescending`, `Sum`, `FirstOrDefault`, `GroupBy` ve `=>` (lambda) yapısı
- **null kavramı:** `FirstOrDefault` bulamazsa `null` döner, kontrol etmezsem program çöker
- **Menü:** `while` ile çıkış seçilene kadar tekrarlamak, `else if` zinciri, `Console.ReadLine()`, çıkış numarasını iki yerde de güncellemek
- **`int.TryParse` ve `decimal.TryParse`** ile güvenli sayı alma ve `Parse` ile farkı, iki şartı `&&` ile birleştirmek
- Bulunan ürün listedeki aynı üründür: özelliğini değiştirince listedeki ürün de değişir
- **Entity Framework Core:** `DbContext` (kapı görevlisi), `DbSet<Urun>` (veritabanına bağlı tepsi), bağlantı adresi
- **Migration:** `Add-Migration` ile plan çizmek, `Update-Database` ile veritabanını ve tabloyu oluşturmak, primary key (`Id`) gerekliliği
- **`Add`, `Remove` ve `SaveChanges`:** ürün sepete eklenir ya da silinmek üzere işaretlenir, `SaveChanges` ile veritabanına kaydedilir. `ToList()` ile veritabanından okumak
- **Veritabanı ve liste ayrı yerlerdir:** `ToList()` listeyi açılışta bir kere doldurur, ekleme ve silmede hem veritabanını hem listeyi güncellemek gerekir
- SSMS ile veritabanını ve tabloyu kontrol etmek
- **Alışkanlıklar:** her değişiklikten sonra test etmek, küçük adımlarla commit atmak, dürüst README

**En çok zorlandığım konular:** `GroupBy` (özellikle gruplarla çalışırken elimdeki şeyin ürün değil grup olması), `TryParse`'ın `out` mantığı (hâlâ unutuyorum, ürün eklerken de metin kutusu, bool kutusu ve sayı kutusunu karıştırdım), lambda'daki `urun` adının sadece ok işaretinin içinde geçerli olması, Aşama 2'de `DbContext` ile `OnConfiguring` satırı ile migration kavramı, ve `urunler.Add(...)` satırının neden gerektiği (veritabanı ile listenin ayrı olması, ilk başta anlamadım, sonra oturdu). Ayrıca sürekli `;`, `=`, `)` gibi işaretleri unutuyorum. Tekrar ederek oturtmaya devam ediyorum.

## Bilinen sınırlamalar

- Aynı adda ürün eklenmesini engelleyen bir kontrol yok (test ederken iki "Muz" ekledim). Ürün adı ve marka boş bırakılabiliyor.
- Silme ada göre çalışıyor, aynı adda birden fazla ürün varsa sadece ilk bulunan silinir. Silmeden önce onay sorulmuyor.
- Bağlantı adresi (connection string) `StokDbContext.cs` içine yazılı, ayrı bir ayar dosyasında değil.
- `db.SaveChanges()` için hata yönetimi (`try-catch`) yok (ekleme, güncelleme ve silmede). Veritabanı kapalıysa program çöker.
- Arama ve silme büyük/küçük harfe duyarlı ve boşlukları temizlemiyor: `peynir` ya da `Peynir ` yazılırsa ürün bulunamıyor.
- Arama tam ada göre çalışıyor, kısmi arama (örneğin `Pey`) yok.
- Stok güncellerken ve ürün eklerken negatif sayı da kabul ediliyor (`-5` gibi).
- LINQ'nun `Where`, `OrderBy`, `Sum` ve `GroupBy` örnekleri menüye bağlı değil, yorum satırı olarak duruyor.
- Her şey tek dosyada (`Program.cs`) ve metotlara bölünmedi.

## İleride yapmayı düşündüklerim

- [x] Aşama 2: EF Core ve SQL Server ile ürünleri kalıcı olarak veritabanına kaydetmek
- [x] Ürün ekleme ve silme seçenekleri (veritabanıyla)
- [ ] Kodu metotlara bölmek
- [ ] Veritabanı hataları için `try-catch`

👉 Sürüm sürüm detaylı gelişim günlüğü: [GELISIM.md](https://github.com/sukrumete/StokTakip/blob/master/GELISIM.md)
