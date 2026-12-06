# Stok Takip 📦

C# ile yazılmış basit bir konsol stok takip uygulaması. C# öğrenme sürecimdeki beşinci projem. Ürünleri bir SQL Server veritabanında tutuyor (Entity Framework Core ile), listeliyor, ada göre arıyor ve stok adedini güncelliyor. Güncellenen stok veritabanına kaydedildiği için program kapanıp açılınca da duruyor. Proje iki aşamada ilerledi: Aşama 1'de veritabanı olmadan listeyle çalıştım, Aşama 2'de aynı projeyi EF Core ve SQL Server ile kalıcı hâle getirdim. Aşama 2'yi planda final sınavlarından sonraya bırakmıştım, finallerden önce başladım.

## Ne yapıyor?

Program açılınca ürünleri veritabanından okur ve bir menü gösterir. Çıkış seçilene kadar menü tekrar eder:

- **Ürünleri listele:** Ad, fiyat ve stok adedi gösterilir
- **Ürün ara:** Ürün adı yazılır, bulunursa ad ve fiyatı gösterilir, bulunamazsa "Bulunamadı" der
- **Stok güncelle:** Ürün adı yazılır, mevcut stok gösterilir, yeni stok adedi sorulur ve güncellenir, değişiklik veritabanına kaydedilir. Ürün bulunamazsa uyarır. Yeni stok sayı değilse (örneğin `abc`) program çökmez, "Geçersiz stok adedi" der
- **Çıkış:** "Çıkış yapılıyor..." yazıp programı bitirir

Menüde olmayan bir seçim yazılırsa "Geçersiz seçim" der ve menüye döner.

Veritabanında dört ürün var: Süt, Ekmek, Peynir ve Yoğurt (ad, marka, fiyat ve stok adedi). Bunları ilk seferde koddan ekleyip veritabanına kaydettim.

```
Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Çıkış
3
Stok Güncellenecek Ürün Adı:
Peynir
Mevcut Stok Adedi: 50
Yeni Stok Adedi:
80
Stok Güncellendi: Peynir - 80
Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Çıkış
1
Süt - 40,5 - 100
Ekmek - 15,5 - 200
Peynir - 50,5 - 80
Yoğurt - 30,5 - 150
Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Çıkış
2
Aranacak Ürün Adı:
Muz
Bulunamadı
```

Programı kapatıp tekrar açınca Peynir hâlâ 80 olarak geliyor, çünkü değişiklik veritabanına yazıldı.

Hatalı girişte örnek çıktı:

```
Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Çıkış
3
Stok Güncellenecek Ürün Adı:
Peynir
Mevcut Stok Adedi: 50
Yeni Stok Adedi:
abc
Geçersiz stok adedi
```

## LINQ denemeleri

Projenin ilk yarısında listeyi LINQ ile sorguladım: `Where` (süzme), `OrderBy` / `OrderByDescending` (sıralama), `Sum` (toplama), `FirstOrDefault` (tek ürün bulma, boş gelirse kontrol) ve `GroupBy` (markaya göre gruplama). Bu denemeler çalıştı ama menüye bağlı değil: `Program.cs` içinde yorum satırı olarak duruyor. Menüde sadece `FirstOrDefault` (arama ve stok güncelleme için) kullanılıyor.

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

Dikkat: Bağlantı adresi `StokDbContext.cs` içine yazılı (`Server=localhost;Database=StokTakipDb;Trusted_Connection=True;...`, Windows hesabıyla giriş). SQL Server'ınız farklıysa orayı değiştirmeniz gerekir. Ayrıca ürünleri veritabanına koyan satırları (`db.Urunler.Add(...)` ve `db.SaveChanges()`) çalıştırdıktan sonra yorum satırı yaptım, tekrar çalışınca aynı ürünler ikinci kez eklenmesin diye. Yani projeyi yeni kurarsanız tablo **boş** gelir. Ürünleri görmek için `Program.cs`'teki o satırların yorumunu bir kere açıp çalıştırmanız, sonra tekrar yorum yapmanız gerekir.

## Nasıl çalıştım?

Bu projeyi yapay zekâ ile soru-cevap şeklinde ilerleyerek yaptım. Yapay zekâ bana sorular sordu, ipuçları verdi ve kavramları benzetmelerle (kurabiye kalıbı, tepsi, koli, zarf, sepet ve kasa, kapı görevlisi) açıkladı.

Kod satırlarını kendim yazdım. Takıldığım yerde ipucu istedim, hatalarımın nedenini sordum. Bazı yerlerde çözümü, bazı yerlerde de cevabı neredeyse veren ipuçlarını yapay zekâ verdi (örneğin `OrderByDescending` adını bir ipucunda doğrudan söyledi).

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
- Hatalarımı bulmam için ipucu verdi (örneğin `=` ile `==` karışıklığı, `Fiyat` yerine `StokAdedi` yazmam, `urun` adını lambda dışında kullanmam, `else`'i yanlış yere yazmam, sınıfa `DbContext` adını vermem, `DbSet` yerine `string` yazmam, listenin adını değiştirmem).
- Notlarımın ve bu README'nin ilk taslağının yazılmasına yardım etti.

**Benim yaptığım:**

- `Urun` sınıfını ve özelliklerini, `Program.cs` içindeki bütün kod satırlarını kendim yazdım (ürünleri eklemek, menü, listeleme, arama, stok güncelleme).
- Ürün için hangi bilgileri tutacağımı (Ad, Marka, Fiyat, StokAdedi) kendim düşündüm. Visual Studio'nun gri tahminlerini kabul etmedim, kendim yazdım.
- LINQ satırlarındaki şartları (`urun.Fiyat > 20`, `urun.StokAdedi < 100`, `urun.Ad == "Peynir"`), `foreach` döngülerini, `FirstOrDefault` sonrası `if (... != null)` / `else` kontrolünü kendim yazdım.
- Menüde hangi seçeneklerin olacağını kendim seçtim (listele, ara, stok güncelle, çıkış). Ürün ekle seçeneğini tekrar olacağı için bilerek eklemedim. Çıkış yazınca kullanıcının bunu görmesi gerektiğini ve listede stoğun da görünmesi gerektiğini kendim fark ettim.
- `while` şartını (`secim != "4"`), `if / else if / else` zincirini, ürün arama ve stok güncelleme bloklarını yazdım.
- `StokDbContext` sınıfını ve `using` satırını yazdım, `Urun`'a `Id` özelliğini ekledim. `db.Urunler.Add(...)` satırını `urunler.Add(...)` kalıbına bakarak ve `ToList()` ile okuma satırını yazdım (`ToList()` adını yapay zekâ söyledi). Stok güncellemedeki `db.SaveChanges();` satırını yapay zekânın boşluk doldurma ipucuyla yazdım ve doğru yere koydum. SSMS'te tabloyu ve ürünleri kontrol ettim. Ürün ekleme satırlarını çalıştırmadan yorum yapınca tabloya girmediklerini kendim fark ettim.
- Programı farklı girdilerle (olan ürün, olmayan ürün, geçersiz seçim, harf girişi, çıkış, programı kapatıp açmak) kendim test ettim. Her adımdan sonra commit attım.

Yani kavramları ve kalıpları yapay zekâ gösterdi, programı ben yazdım. Birçok yerde ipucu aldım, bunu saklamıyorum.

## Bu projede öğrendiklerim

- **Sınıf ve özellik:** kendi `Urun` sınıfımı yazmak, `{ get; set; }`, kalıptan (`new Urun()`) ürün üretmek
- **Liste:** `List<Urun>` ile kendi sınıfımı listede tutmak, `Add`, `foreach`
- **LINQ:** `Where`, `OrderBy` / `OrderByDescending`, `Sum`, `FirstOrDefault`, `GroupBy` ve `=>` (lambda) yapısı
- **null kavramı:** `FirstOrDefault` bulamazsa `null` döner, kontrol etmezsem program çöker
- **Menü:** `while` ile çıkış seçilene kadar tekrarlamak, `else if` zinciri, `Console.ReadLine()`
- **`int.TryParse`** ile güvenli sayı alma ve `Parse` ile farkı
- Bulunan ürün listedeki aynı üründür: özelliğini değiştirince listedeki ürün de değişir
- **Entity Framework Core:** `DbContext` (kapı görevlisi), `DbSet<Urun>` (veritabanına bağlı tepsi), bağlantı adresi
- **Migration:** `Add-Migration` ile plan çizmek, `Update-Database` ile veritabanını ve tabloyu oluşturmak, primary key (`Id`) gerekliliği
- **`Add` ve `SaveChanges`:** ürün sepete eklenir, `SaveChanges` ile veritabanına kaydedilir. `ToList()` ile veritabanından okumak
- SSMS ile veritabanını ve tabloyu kontrol etmek
- **Alışkanlıklar:** her değişiklikten sonra test etmek, küçük adımlarla commit atmak, dürüst README

**En çok zorlandığım konular:** `GroupBy` (özellikle gruplarla çalışırken elimdeki şeyin ürün değil grup olması), `TryParse`'ın `out` mantığı (hâlâ unutuyorum), lambda'daki `urun` adının sadece ok işaretinin içinde geçerli olması, ve Aşama 2'de `DbContext` ile `OnConfiguring` satırı ile migration kavramı. Ayrıca sürekli `;`, `=`, `)` gibi işaretleri unutuyorum. Tekrar ederek oturtmaya devam ediyorum.

## Bilinen sınırlamalar

- Ürün ekleme ya da silme menüsü yok. İlk dört ürünü koddan ekledim, o satırlar yorum satırı olarak duruyor. Proje yeni kurulursa tablo boş gelir.
- Bağlantı adresi (connection string) `StokDbContext.cs` içine yazılı, ayrı bir ayar dosyasında değil.
- `db.SaveChanges()` için hata yönetimi (`try-catch`) yok. Veritabanı kapalıysa program çöker.
- Arama büyük/küçük harfe duyarlı ve boşlukları temizlemiyor: `peynir` ya da `Peynir ` yazılırsa ürün bulunamıyor.
- Arama tam ada göre çalışıyor, kısmi arama (örneğin `Pey`) yok.
- Stok güncellerken negatif sayı da kabul ediliyor (`-5` gibi).
- LINQ'nun `Where`, `OrderBy`, `Sum` ve `GroupBy` örnekleri menüye bağlı değil, yorum satırı olarak duruyor.
- Her şey tek dosyada (`Program.cs`) ve metotlara bölünmedi.

## İleride yapmayı düşündüklerim

- [x] Aşama 2: EF Core ve SQL Server ile ürünleri kalıcı olarak veritabanına kaydetmek
- [ ] Kodu metotlara bölmek
- [ ] Ürün ekleme ve silme seçenekleri (veritabanıyla)
- [ ] Veritabanı hataları için `try-catch`

👉 Sürüm sürüm detaylı gelişim günlüğü: [GELISIM.md](https://github.com/sukrumete/StokTakip/blob/master/GELISIM.md)
