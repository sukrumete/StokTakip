# Stok Takip 📦

StokTakip'i yaparken nasıl ilerlediğimi, nerede takıldığımı ve yapay zekâdan nerede yardım aldığımı anlatan not. Bu günlük projenin **Aşama 1** (veritabanı olmadan konsol uygulaması) ve **Aşama 2** (EF Core ve SQL Server ile kalıcı veri, ürün ekleme ve silme, veritabanı hatalarını yakalamak, kodu metotlara bölmek, metotları ayrı bir sınıfa taşımak) hâlini anlatıyor. Aşama 2'yi planda final sınavlarından sonraya bırakmıştık, ama finallerden önce başlamak istedim.

## Nasıl çalıştım?

- Bu projeyi de yapay zekâ (Claude) ile soru-cevap şeklinde ilerleyerek yaptım. Her adımda yapay zekâ bana sorular sordu, ipuçları verdi ve kavramları açıkladı.
- Kod satırlarını kendim yazdım. Takıldığım yerde önce küçük ipucu, sonra boşluk doldurma şeklinde yardım istedim. Bazı yerlerde cevabı neredeyse veren ipuçları aldım, bunları aşağıda açıkça yazdım.
- Planı ve fikirleri birlikte oluşturduk. Notlarımı, README'yi ve bu dosyanın ilk taslağını yapay zekâ ile birlikte hazırladım.
- Her adımdan sonra programı kendim çalıştırıp test ettim ve commit attım.

## Bu projede öğrendiklerim

### Versiyon 1: Proje ve Urun sınıfı

- Planı yapay zekâ çıkardı: Aşama 1 veritabanı olmadan konsol uygulaması (liste ve LINQ), Aşama 2 EF Core ve SQL Server. Entity Framework zor bir konu diye duyduğum için sordum, yapay zekâ bunun Aşama 2'de ve adım adım geleceğini anlattı
- Ürün için hangi bilgileri tutacağımı kendim söyledim: ad, marka, fiyat, stok adedi. Türlerini (yazı için string, adet için int, para için decimal) yapay zekâ yönlendirdi. Para için decimal olması gerektiğini ben bilmiyordum
- Sınıf (kalıp) ile metot (iş) farkını sordum, yapay zekâ kurabiye kalıbı benzetmesiyle anlattı
- Önce `string ad;` yazdım (başında `public` ve sonunda `{ get; set; }` yok). Bunun bir alan (kapaksız kutu) olduğunu, `public string Ad { get; set; }` yazınca dışarıdan erişilen özellik olduğunu yapay zekâ gösterdi. Sınıfı ve dört özelliğini (Ad, Marka, Fiyat, StokAdedi) ben yazdım
- Visual Studio'nun gri tahmin yazısı bana `Model` önerdi. Tab'a basmadım, kendim yazdım. Yapay zekânın olasılıkla tahmin ettiğini ve benim planımı bilmediğini anladım
- Repo'yu Visual Studio'dan oluşturdum (Public). Yapay zekâ henüz repo yokken "commit / push yap" demişti, bunu ben fark ettim, yapay zekâ hatasını kabul etti

### Versiyon 2: List ve foreach

- Yapay zekâ `List<Urun>` ile `new Urun()` farkını tepsi ve kurabiye benzetmesiyle anlattı: `new List<Urun>()` boş tepsi, `new Urun()` kalıptan tek ürün
- `.Add` ile ürünü tepsiye koymayı ve `foreach`'i yapay zekâ gösterdi. Dört ürünü (Süt, Ekmek, Peynir, Yoğurt) ve foreach satırlarını ben yazdım. "foreach için biraz yardım ettin, dürüst olalım" dedim, bunu bu yüzden açıkça yazıyorum
- Kod yukarıdan aşağı çalıştığı için `foreach`'i ilk ürünü ekledikten hemen sonra yazınca Süt'ün iki kez çıktığını gördüm (liste iki kez okundu, listede iki Süt yok). Yazdıran `foreach` bütün `Add` satırlarından sonra olmalı
- `foreach (Urun urun in urunler)` başlığındaki iki parçayı ilk denemede ters yazdım, ipucuyla düzelttim

### Versiyon 3: LINQ Where ve OrderBy

- `Where` (süzme) ve `=>` yapısını yapay zekâ gösterdi. `urun => urun.Fiyat > 20` şartını yazdım, noktadan sonra `Fiyat` olması gerektiğini ipucuyla buldum
- İlk denemelerde `urun.sut` yazdım (özellik adı gelmeli), `=` ve `;` unuttum, `urunler.StokAdedi` ve lambda dışında `urun.Ad` yazdım, `pahalıUrunler` ve `markaGrupları` gibi adlarda Türkçe `ı` kullandım. Yapay zekâ fark ettirdi, düzeltmeyi ben yaptım
- `Where` ve `OrderBy` ana listeyi değiştirmez, yeni bir tepsi çıkarır. Bunu listeyi tekrar yazdırınca gördüm
- `OrderBy` yapısını yapay zekâ gösterdi. `OrderByDescending` adını yapay zekâ bir ipucunda doğrudan söyledi (önce kendim denemek isterdim, bunu belirttim). Sıralama satırlarını ben yazdım
- Stok adedi 100'den az olanları bulan `Where`'i yazdım. İlk denemede `Fiyat` yazmıştım, yapay zekâ `StokAdedi` olması gerektiğini fark ettirdi. Süt'ün stoğu 100 olduğu için `< 100`'ün dışında kaldığını gördüm (`<` ile `<=` farkı)
- Ada göre ürün bulan `Where`'de `==` kullanmam gerektiğini yapay zekâ söyledi. "Neden `==` yaptık?" diye sordum: `=` atama, `==` karşılaştırma (evet / hayır sorusu)
- Birkaç yerde ne istendiğini anlamadım (yeni kutu mu açacağım, `Console.WriteLine` mi `if` mi yazacağım), yapay zekâ tekrar anlattı

### Versiyon 4: Sum

- `Sum` yapısını yapay zekâ gösterdi, `urunler.Sum(urun => urun.StokAdedi)` satırını ve yazdırmayı ben yazdım
- İlk denemede `urunler.StokAdedi` yazdım (tek ürünün özelliği olmalı), sonda `)` ve `;` unuttum, yazdırırken `urun.StokAdedi` yazdım (takma ad sadece ok işaretinin içinde yaşar). Yapay zekâ fark ettirdi, düzeltmeyi ben yaptım
- Toplamın neden 350 çıktığını sordum, stoğu fiyatla karıştırmıştım. Süt 100 + Ekmek 200 + Peynir 50 olduğunu görünce anladım. Sonra Yoğurt (150) eklenince 500 oldu
- `Sum`'ın sonucunun tepsi değil tek bir sayı olduğunu, bu yüzden `foreach` gerekmediğini öğrendim

### Versiyon 5: FirstOrDefault ve null

- `FirstOrDefault` adını ve bulamazsa `null` döndürdüğünü yapay zekâ gösterdi. `Where` tepsi verir, `FirstOrDefault` ürünün kendisini verir
- "Muz" aratınca program çöktü (NullReferenceException). Boş kutunun üstündeki etiketi okumaya çalışmak gibi olduğunu anladım
- `if (bulunanUrun != null)` ve `else` kontrolünü ve yazdırmayı ben yazdım. "Muz" için "Bulunamadı", "Peynir" için ürünün göründüğünü test ettim
- `bulunanurun` (küçük `u`) gibi harf hatası yaptım, kutu adının büyük / küçük harfe duyarlı olduğunu tekrar gördüm

### Versiyon 6: GroupBy

- `GroupBy` adını, koli (grup) benzetmesini ve iç içe `foreach` yerleşimini yapay zekâ gösterdi
- `GroupBy` bana en karışık gelen konu oldu. "Karışık" dedim, yapay zekâ koli benzetmesiyle ve kontrol sorularıyla (kaç koli açılır, ilk etiket ne olur) tek tek anlattı. Çıktıyı görünce oturdu: dört ürün, üç grup
- Hiçbir markadan iki ürün yoksa gruplamanın farkı görünmüyordu. Yoğurt'u ekledim, ama Marka'sını ilk "Yoğurtko" yazmıştım, "Sütko" olarak düzelttim, böylece Sütko grubunda iki ürün oldu
- Gruplarda elimde ürün değil grup (koli) olduğu için `Urun urun` yerine `var grup` yazıldığını, `grup.Key` ile marka yazısına ulaşıldığını, ürünler için `foreach (Urun urun in grup)` gerektiğini öğrendim. `Foreach` (büyük F), `GroypBy` ve `grup.key` gibi yazım hatalarını yaptım
- Satırları ve boşlukları ben yazdım

### Versiyon 7: Menü, listeleme ve ürün arama

- Menüde hangi seçeneklerin olacağını kendim söyledim: ürünleri listele, "ürünleri seç", çıkış. "Seç" seçeneğinin aslında ürün arama olduğunu yapay zekâ söyledi. Ürün ekle seçeneğini yapay zekâ önerdi, önceki projelerde yaptığım için bilerek eklemedim (sonra Versiyon 16'da ekledim)
- Menü yazısını kendim yazdım. İlk koyduğum yer yanlıştı (ürünlerden önce): kod yukarıdan aşağı çalıştığı için ürünler tepsiye girdikten sonra gelmeli. Yerini düzelttim
- `Console.ReadLine()` ile seçimi almayı yapay zekâ gösterdi. Kutuya sadece yazı (`"1"`) girdiğini, bu yüzden `secim == "1"` yazdığımı öğrendim
- Karar vermek için `if` kullanılacağını yapay zekâ ipucuyla buldum, `if (secim == "1")` ve içindeki `foreach`'i ben yazdım
- Eski LINQ denemelerini silmeden yorum satırı yaptım (Ctrl+K, Ctrl+C)
- Ürün arama: "Aranacak Ürün Adı:" sorusunu ve `ReadLine` satırını kendim yazdım. `FirstOrDefault` satırını daha önce yazdığım satıra bakarak, `"Peynir"` yerine kutunun adını (`aranacakUrun`) koyarak yazdım. `if / else` null kontrolünü ben yazdım, ilk denemede `else` eksikti, yapay zekâ fark ettirdi. Peynir ve Muz ile test ettim
- `FirstOrDefault` satırını satır satır sordum, yapay zekâ tek tek açıkladı

### Versiyon 8: Menü döngüsü, geçersiz seçim ve çıkış

- Programın tek seçimden sonra kapandığını gördüm. Hangi yapının tekrarlayacağını önce `return`, sonra `foreach` diye tahmin ettim, ikisi de yanlıştı. Yapay zekâ "su dolana kadar musluğu açık tut" ipucuyla `while`'ı buldurdu. `while (secim != ...)` satırını kendim yazdım, çıkış numarasını (`"3"`) ipucuyla tamamladım
- `secim` kutusunun döngüden önce açılması gerektiğini (`string secim = "";`) yapay zekâ ipucuyla söyledi. İlk denemede `ReadLine`'ı döngünün dışında bıraktım. Yapay zekâ bunun sabah bir kere "çay ister misin" diye sorup bütün gün aynı cevaba göre çay yapmak gibi olduğunu açıkladı. Menüyü ve `ReadLine`'ı döngünün içine taşımayı sonra kendim yaptım
- `secim = Console.ReadLine();` satırında neden başında `string` olmadığını sordum (kutu zaten var, içi güncelleniyor)
- Menü yazısındaki ters tırnakları (`` ` ``) yapay zekânın yazısından kopyalamıştım, ekranda aynen çıktı. Menüyü üstte bir kere de yazmıştım, ilk açılışta iki kere çıktı, fazlalığı sildim
- `5` yazınca menünün sessizce geri geldiğini gördüm. "Bulunamadı" diyeceğini tahmin etmiştim (yanlış, o yazı sadece `2`'nin bloğunda). Yapay zekâ `else` ipucunu verdi. `else`'in en yakın `if`'e bağlandığını ve bunun bir tuzak olduğunu yapay zekâ anlattı. `else if` zincirini yapmam gerektiğini ben söyledim
- `else if` kısmını yazarken "Geçersiz" mesajını ürün arama bloğunun içindeki `else`'e koydum, sonra dıştaki `else`'i `else if` bloğunun kapanış parantezinden önce yazdım (ekran görüntüsü gönderdim). Yapay zekâ kapanış parantezini nereye taşıyacağımı gösterdi
- Çıkış (3) yazınca "Geçersiz seçim" çıktığını gördüm. Kullanıcının çıktığını anlaması için ayrı bir mesaj gerektiğini kendim fark ettim, `else if (secim == "3")` ve "Çıkış yapılıyor..." satırını ben yazdım
- `ReadLine`'ın ne yaptığını sordum, kutuda ürünlerin değil sadece yazılan yazının durduğunu yapay zekâ düzeltti (ben "ürünler olur" demiştim)

### Versiyon 9: Stok güncelleme

- Yeni bir şey öğrenmek için "stok güncelle" seçeneğini yapay zekâ önerdi, ben seçtim
- Menüye 3 olarak ekledim, çıkışı 4 yaptım. `while` şartını ve çıkış `else if`'ini güncellemeyi unuttum ("hepsini yaptım" demiştim, ikisi eksikti), yapay zekâ fark ettirdi
- Ürünü bulma ve null kontrolünü menü 2'ye bakarak kendim yazdım
- Kullanıcıdan yeni stok adedini alırken `ReadLine`'ın `string`, `StokAdedi`'nin `int` olduğunu ve ikisinin aynı olmadığını kendim söyledim. Çevirmek için `int.Parse(...)` komutunu yapay zekâ ipucuyla gösterdi
- İlk denemede `int.Parse(yeniStokAdedi)` yazdım (çevrilecek yazı kutusu `yeniStok` olmalıydı). "Yeni Stok Adedi:" sorusunu da unutmuştum. İkisini yapay zekâ fark ettirdi
- `bulunanUrun.StokAdedi = yeniStokAdedi;` satırını `sut.StokAdedi = 100;` kalıbına bakarak yazdım. Ne anlama geldiğini sordum: bulunan ürünün etiketinin üstünü silip yenisini yazmak gibi. Bulunan ürünün listedeki aynı ürün olduğunu, bu yüzden listede de değiştiğini öğrendim
- Listede stoğun görünmediğini kendim fark ettim, `foreach`'teki satıra `urun.StokAdedi` ekledim. Peynir'i 50'den 80'e çekip listeyi tekrar açarak test ettim

### Versiyon 10: Geçersiz sayı kontrolü (TryParse)

- Yapay zekânın önerdiği testle yeni stok yerine `abc` yazdım: program çöktü (FormatException). Ürün adı yerine `abc` yazarak da denemiştim, o sadece "Bulunamadı" dedi
- `int.TryParse(yeniStok, out int yeniStokAdedi)` kalıbını yapay zekâ gösterdi, bunu kendi kendime bulamazdım. `if` şartının içine yazılması ve `else`'e "Geçersiz stok adedi" yazdırmak gerektiğini ben yazdım
- `TryParse`'ın `out` mantığını hâlâ unutuyorum. Yapay zekâ zarf benzetmesiyle anlattı: görevli iki şey söyler, "zarfta sayı var mıydı?" (evet / hayır) ve varsa sayıyı kutuya koyar. `abc` için cevabın hayır olduğunu ve atamanın çalışmayacağını söyleyebildim
- Menüde `80` yazınca "Geçersiz seçim" dediğini gördüm (`80`'i yeni stok sorusu yerine menüye yazmıştım, bu doğru davranıştı)
- Programı kapatıp açınca stok güncellemelerinin gittiğini gördüm, çünkü veritabanı yok. Bunu kendim fark ettim, Aşama 2'de çözüldü (bkz. Versiyon 15)

### Versiyon 11: EF Core paketleri ve StokDbContext

- Aşama 2'ye finallerden önce başladım. SSMS'e bağlanıp sunucuya (`localhost`) ve eski projelerimden kalan veritabanlarına (MarketDb, MarketTest, YapilacaklarDb) baktım. StokTakip için bir veritabanını elle açmama gerek olmadığını, EF Core'un kendisi oluşturacağını yapay zekâ söyledi
- Paketleri (`Microsoft.EntityFrameworkCore.SqlServer` ve `Microsoft.EntityFrameworkCore.Tools`) yapay zekâ gösterdi, NuGet'ten kurmayı ben yaptım. Projem .NET 10 olduğu için `10.0.15` sürümünü seçmem gerektiğini (11.0.0 uymaz) yapay zekâ söyledi. "Bunları neden kuruyoruz" diye sordum: SqlServer paketi C# ile SQL Server arasındaki tercüman, Tools paketi veritabanını kurduran alet çantası
- `StokDbContext` sınıfını ekleme adımını ben yaptım. İlk denemede sınıfın adını `DbContext` yapmıştım (yanlış, `DbContext` miras alınan hazır sınıf), yapay zekâ fark ettirdi. Dosyanın üstüne `using Microsoft.EntityFrameworkCore;` satırını paketin adından kendim buldum. Son hâli `public class StokDbContext : DbContext`
- Tabloyu tanıtan `public DbSet<Urun> Urunler { get; set; }` satırında ilk denemede `string` yazdım (tür yanlış). Yapay zekâ türün `DbSet<Urun>` olması gerektiğini söyledi: `List<Urun>`'un veritabanına bağlı hâli. "Bu da karışık" dedim, yapay zekâ `List` ile karşılaştırarak tekrar anlattı
- `OnConfiguring` satırını ve bağlantı adresini (`UseSqlServer("Server=localhost;Database=StokTakipDb;...")`) yapay zekâ hazır kalıp olarak verdi, ben yazıp yerleştirdim. Bu kısım bana çok karışık geldi, "öncekinden ne farkı var" diye sordum. Anladığım: `DbSet` satırı hangi tabloyu yöneteceğini, `UseSqlServer` ise veritabanının nerede olduğunu söylüyor. Önceki projelerimde (MarketSistemi) `SqlConnection` ile bağlanmıştım, bu yeni yolda adres bir kere `StokDbContext`'in içine yazılıyor

### Versiyon 12: Id, migration ve veritabanının oluşması

- Package Manager Console'u açıp `Add-Migration IlkOlusturma` komutunu çalıştırdım (komutu yapay zekâ verdi). Kırmızı bir hata çıktı ama asıl nedeni göstermiyordu. Yapay zekâ komutu `-Verbose` ile çalıştırmamı söyledi, asıl hata mesajı çıktı: `Urun` için primary key (birincil anahtar) yok. Mesaj İngilizce olduğu için yapay zekâ çevirdi
- Primary key'in her ürünün kimlik numarası olduğunu, EF Core'un `Id` adlı özelliği otomatik kimlik yaptığını yapay zekâ anlattı. `Urun` sınıfına `public int Id { get; set; }` satırını diğer özelliklere bakarak ben yazdım
- `Add-Migration` çalışınca `Migrations` klasörü ve plan dosyası çıktı. Dosyayı okudum (`CreateTable`, sütunlar, `PrimaryKey`), içini değiştirmedim. "Migrations nedir" diye iki kez sordum: plan (mimarın çizdiği plan), `Update-Database` ise inşaat. `Update-Database` komutunu yapay zekâ verdi, ben çalıştırdım, sonunda `Done.` yazdı
- SSMS'te Refresh yapınca `StokTakipDb` veritabanı çıktı. Ben yazmadım, kodum kurdu. Tabloyu açıp Design ile sütunlara baktım: Id (anahtar simgeli), Ad, Marka, Fiyat, StokAdedi, benim `Urun` sınıfımın aynısı
- Bu konu bana direkt karışık geldi ("yapacak bir şey yok" dedim). Yapay zekâ konuyu dört cümleye indirdi: sınıf tablo kalıbı, `DbContext` kapı görevlisi, `Add-Migration` plan, `Update-Database` inşaat. "Unutacağım hep büyük ihtimalle" dedim, kalıpları unutmamak için yapay zekâ notlarıma EF Core bölümünü ekledi, ben okuyup onayladım

### Versiyon 13: Ürünleri veritabanına koymak

- Görevliyi çağıran `StokDbContext db = new StokDbContext();` satırını `Urun sut = new Urun();` kalıbına bakarak ben yazdım
- İlk denemede ürünü koymak yerine `urunler = db.Urunler.List();` yazdım (okumaya çalışmışım, `.List()` diye komut da yok). Yapay zekâ düzeltti: `urunler.Add(sut)` kalıbında `urunler` yerine `db.Urunler` yazılacak. `db.Urunler.Add(sut);` satırını ben yazdım. `db.SaveChanges();` satırını yapay zekâ gösterdi (sepete koymak ile kasaya gitmek benzetmesi: `Add` sepete koyar, `SaveChanges` kaydeder)
- Programı bir kere çalıştırıp SSMS'te `Select Top 1000 Rows` ile baktım: Süt `Id = 1` ile tabloda. `Id`'yi ben vermedim, veritabanı verdi
- Aynı satırlar her çalıştırmada tekrar çalışıp ürünü ikinci kez ekleyeceği için satırları yorum satırı yaptım
- Ekmek, Peynir ve Yoğurt'un satırlarını çalıştırmadan yorum yapmıştım, bu yüzden tabloda sadece Süt vardı. "Execute yaptım bir şey olmadı, // yüzünden mi" diye sordum, evet. Satırları açıp bir kere çalıştırdım, sonra tekrar yorum yaptım. Tabloda dört ürün göründü (Id 1-4)

### Versiyon 14: Ürünleri veritabanından okumak

- Menü ve LINQ satırları hâlâ `urunler` listesini kullandığı için listeyi veritabanından doldurdum: `List<Urun> urunler = db.Urunler.ToList();`. `ToList()` komutunu yapay zekâ gösterdi, satırı ben yazdım
- İlk denemede kutunun adını `urunlerDb` yapmıştım. Aşağıdaki kodlar `urunler` adını kullandığı için hata verecekti, yapay zekâ fark ettirdi, adı geri `urunler` yaptım
- Menüden `1` ile listeleyince dört ürün de (Süt, Ekmek, Peynir, Yoğurt) veritabanından geldi. Eski `urunler.Add(...)` satırları artık kullanılmıyor, `Where`, `FirstOrDefault` ve `foreach` satırlarını değiştirmem gerekmedi

### Versiyon 15: Stok güncellemeyi kalıcı yapmak

- Menü 3'te stok güncelleyince sadece bellekteki ürün değişiyordu, veritabanı haberdar değildi. Hangi satırın eksik olduğunu ilk tahminimde `StokAdedi` dedim (yanlış, o ürünün özelliği). Yapay zekâ "kasaya gitmek" ipucunu hatırlattı ("sepete koy, kasaya git nerede dedik" diye sormuştum) ve boşluk doldurma ipucu verdi (`db. ______ ();`), `db.SaveChanges();` satırını ben tamamladım
- Satırı doğru yere koydum: `bulunanUrun.StokAdedi = yeniStokAdedi;` satırından sonra, `TryParse`'ın `if`'inin içine. Geçersiz sayıda kaydedilecek bir şey olmadığı için `else`'e koymadım
- Test ettim: Peynir'in stoğunu 80 yaptım, programı kapatıp açtım, Peynir hâlâ 80 çıktı. Aşama 1'in en büyük eksiği (veriler kalıcı değil) çözüldü

### Versiyon 16: Ürün ekle menüsü

- Yeni menü seçeneğini yapay zekâ önerdi (Versiyon 7'de önerip ben "bilerek eklememiştim"), bu sefer veritabanına yazma pratiği için kabul ettim. Ürün Ekle 4, Çıkış 5 oldu
- Menü yazısını ve çıkış numarasını değiştirdim ama `while (secim != "4")` şartını unuttum, 5 yazınca program kapanmadı (Versiyon 9'daki hatanın aynısı). Yapay zekânın yardımıyla `while` şartını ve çıkış `else if`'ini 5 yaptım. Çıkış numarasının iki yerde geçtiğini artık biliyorum
- Formdaki soruları (ad, marka, fiyat, stok) ve `ReadLine` satırlarını kendim yazdım. Fiyat ve stok için `TryParse` kalıbını Versiyon 10'dan ve MarketSistemi'nden biliyordum ama karıştırdım: stok için `decimal.TryParse` yazdım, `out` kutularını yanlış yere koydum, `intstokSayisi` (boşluk eksik) yazdım. Yapay zekâ her `TryParse` satırındaki üç kutuyu (metin kutusu, bool kutusu, sayı kutusu) bir tabloyla gösterdi, düzeltmeyi ben yaptım
- `if` şartını `TryParse` satırlarından önce yazmıştım (kutu henüz tanımlı değildi, kod yukarıdan aşağı çalışır) ve `&` yazmıştım. Yapay zekâ `&&` olduğunu ve `if`'in aşağıda olması gerektiğini söyledi, `else` eklememi hatırlattı. Düzeltmeyi ben yaptım
- Visual Studio'nun gri önerisini Tab ile kabul edip koda istemediğim bir `Trim()` satırı soktum. Yapay zekâ silmemi ve Tab'a basmamamı söyledi, sildim
- Yeni ürünü kaydetmek için kartı kendim oluşturdum (`new Urun()`), ama özelliklere değer atarken kendi kendine atamalar yazdım (`yeniUrunAd = yeniUrunAd;` gibi). Yapay zekâ bir örnek satır gösterdi (`yeniUrun.Ad = yeniUrunAd;`), diğer üç özelliği ben yazdım. Veritabanına kaydeden `db.Urunler.Add(yeniUrun);` ve `db.SaveChanges();` satırlarını Versiyon 13'teki kalıba bakarak ben yazdım
- Test ettim: "Muz" ekledim, "Yeni Ürün Eklendi" yazdı ama menü 1'de Muz görünmedi. Nedenini ben bulamadım. Yapay zekâ `urunler` listesinin program açılırken bir kere doldurulduğunu, sonradan veritabanına eklenenin listeye kendiliğinden gelmediğini anlattı. İki çözüm seçeneği sundu (listeye de eklemek ya da listeyi veritabanından yeniden okumak), ilkini ben seçtim
- `urunler.Add(...)` satırını yazmakta takıldım, ipucu istedim. Yapay zekâ boşluk doldurma ipucu verdi (`urunler.Add( ______ );`), kartın adını (`yeniUrun`) ben yazdım ve doğru yere (`if`'in içine) koydum
- "Bunu neden ekledik" diye sordum, tam anlamamıştım. Yapay zekâ depo (veritabanı) ve tepsi (liste) benzetmesiyle anlattı: `db.` satırı depoyu, `urunler.` satırı tepsiyi değiştirir, ikisi ayrı yerdir. "Sanırım anladım" dedim. Kontrol sorusuna (program kapanıp açılınca Muz listede olur mu) doğru cevap verdim: tepsi açılışta depodan dolduğu için evet
- Test ettim: Muz eklendi ve listede göründü, fiyat ve stok yerine `abc` yazınca "Geçersiz fiyat veya stok adedi" çıktı ve ürün eklenmedi, programı kapatıp açınca ürünler yerinde durdu. Testte ilk Muz'u iki kez eklediğim için iki Muz oldu
- Commit: "Urun ekleme menusu eklendi". Push ederken Visual Studio "uzaktaki sürüm senden önde" dedi (README ve GELISIM'i GitHub'dan düzenlemiştim). "Pull then Push" ile çözdüm

### Versiyon 17: Ürün sil menüsü

- Ürün silme seçeneğini kendim istedim ("ürün silme de ekleyelim" dedim). Ürün Sil 5, Çıkış 6 oldu. Bu sefer menü yazısını, `while (secim != "6")` şartını ve çıkış `else if`'ini ilk seferde doğru güncelledim
- Silinecek ürünün adını soran satırları ve `ReadLine`'ı kendim yazdım. Ürünü bulmak için yapay zekâ menü 3'teki `FirstOrDefault` satırını hatırlattı, kutunun adını (`silinecekUrun`) koyarak ben yazdım. "Bunu neden yazdık" diye sordum: silmeden önce kullanıcının yazdığı yazıdan listedeki gerçek kartı bulmak gerekiyor (rafta yoğurdu bul, sonra çıkar). `if (bulunanUrun != null)` ve `else` ("Bulunamadı") kontrolünü menü 3'e bakarak ben yazdım
- Silmek için `Remove` adını yapay zekâ ipucuyla söyledi (`Add`'in tersi). Ekleme gibi silmede de iki yerden çıkarmam gerektiğini (depo ve tepsi) ve en sonda `SaveChanges` gerektiğini yapay zekâ söyledi. Satırları (`db.Urunler.Remove(bulunanUrun);`, `urunler.Remove(bulunanUrun);`, `db.SaveChanges();`, "Ürün Silindi" mesajı) ben yazdım
- Bloğun tamamını satır satır anlatmasını istedim, ayrıca "neden `db`" diye sordum. Yapay zekâ `db`'nin kapı görevlisi olduğunu, veritabanıyla sadece onun konuştuğunu, `urunler`'in ise sadece programın hafızasındaki liste olduğunu anlattı. "Anladım" dedim
- Test ettim: "Muz" yazınca ilk Muz silindi (iki Muz vardı, yalnızca ilk bulunan gitti), listede bir Muz kaldı, `abc` yazınca "Bulunamadı" çıktı, programı kapatıp açınca silinen ürün geri gelmedi (veritabanından gerçekten silindi)
- Commit: "Urun silme menusu eklendi"
- Programın artık ekleme, listeleme, güncelleme ve silme işlemlerinin dördünü de yaptığını fark ettim

### Versiyon 18: Veritabanı hataları için try-catch ve kodu baştan okumak

- Bir sonraki konu olarak `try-catch`'i yapay zekâ önerdi (README'deki eksikler listesinden), ben "try catch bitirmek istiyorum" diyerek devam ettim. Fikri: veritabanı kapalıyken program çökmesin
- Menü 5'ten başladık. Önce hangi satırların veritabanıyla konuştuğunu tahmin etmem istendi, ben `FirstOrDefault` satırlarını söyledim (yanlış, onlar `urunler` listesine bakıyor, hafızada). Yapay zekâ asıl veritabanına giden satırın `db.SaveChanges();` olduğunu söyledi. `try { } catch { }` kalıbının iskeletini yapay zekâ gösterdi
- İlk denememde `try`'ı `if` bloğuna sardım ama `else`'i `catch`'in arkasına yazdım (hata verirdi) ve `catch`'in içini boş bıraktım. Yapay zekâ iki sorunu söyledi: `else`, `if`'inin hemen arkasında ve `try`'ın içinde olmalı, boş `catch` hata olunca hiçbir şey yazmaz. Düzeltmeyi ben yaptım, `catch`'e "Ürün silinirken veritabanı hatası oluştu" mesajını yazdım
- Menü 4 ve menü 3'ün `try-catch`'ini kendim yazdım, ikisi de ilk denemede doğruydu (menü 5'te öğrendiğim kalıbı uyguladım, yapay zekâ sadece hangi satırı korumam gerektiğini hatırlattı). Sorular ve `TryParse` satırları `try`'ın dışında, veritabanına giden kısım içinde. Üç menüyü test ettim, hiçbir şey bozulmadı
- Açılıştaki `db.Urunler.ToList()` satırı da veritabanına gittiği için onu da korumamız gerektiğini yapay zekâ söyledi. `urunler` kutusunun neden `try`'ın dışında açılması gerektiğini ilk soruda bilemedim ("bilmiyorum" dedim). Yapay zekâ kapsamı benzetmeyle anlattı: `try { }` bir oda gibi, içinde açılan kutu odadan çıkınca yok olur. Boşluk doldurma iskeletini (`List<Urun> urunler = ______ ;` ve `urunler = ______ ;`) yapay zekâ verdi
- Yazarken dört kez düzeltme gerekti: eski `List<Urun> urunler = db.Urunler.ToList();` satırını silmemiştim (hata hâlâ `try`'ın dışında çıkardı), dosyanın başında benim yazmadığım bir `using Microsoft.EntityFrameworkCore.Diagnostics;` satırı vardı (muhtemelen Visual Studio ekletmiş, yapay zekâ silmemi söyledi), `try`'ın içine iki kez `new List<Urun>(db.Urunler)` yazdım (Visual Studio'nun gri önerisinden gelmiş olabilir, çalışır ama bizim kalıbımız değildi). Son boşluk doldurma ipucuyla (`urunler = db.Urunler.______ ();`) `ToList()`'i yazdım
- `catch` içine "Veritabanı bağlantısı kurulamadı..." mesajını ve `return;` yazdım (`return;` fikrini yapay zekâ söyledi, daha önce MarketSistemi'nde de kullanmıştım)
- Test için `StokDbContext.cs`'te `Server=localhost` yazısını bilerek `localhostt` yaptım (yapay zekâ önerdi). Mesaj çıktı, program çökmeden kapandı. Hemen geri aldım (`localhostt` → `localhost`) ve menünün geldiğini kontrol ettim. "Ne yaptığımızı anlamadım" dedim, yapay zekâ depo kilitli benzetmesiyle ve kodu satır satır yeniden anlattı. "Sanırım anladım" dedim
- Yapay zekâ `urunler.Remove(...)` satırının `SaveChanges`'ten önce olduğunu, bu yüzden depo hata verirse tepsi ile depoyu birbirinden ayırabileceğini söyledi. Menü 5 için doğru sırayı (`db.Urunler.Remove`, `db.SaveChanges`, `urunler.Remove`) ben yazdım. Aynı mantığı menü 4'te de uyguladım (`db.Urunler.Add`, `db.SaveChanges`, `urunler.Add`). İkisini test ettim (Elma ekleyip sildim). Commit: "Liste guncellemesi SaveChanges sonrasina alindi". Kuralı tek cümleye indirdik: önce depo, sonra tepsi
- Menü 3'te aynı türden bir sorun olduğunu yapay zekâ söyledi, ben bulamadım. "Bir değişiklik olmayabilir" diye tahmin ettim (yanlış: `bulunanUrun.StokAdedi = yeniStokAdedi;` satırı kasadan önce çalışıyor, hata olursa tepsideki ürün yeni stoğu gösterir, depoda eski stok kalır). Buradaki sırayı değiştiremeyeceğimi de yapay zekâ anlattı (tepsideki ürün ile depoya yazılacak ürün aynı kart). Çözüm fikri: `catch` içinde eski stoğu geri koymak. Yapay zekâ `int eskiStok = 0;` satırını `try`'ın dışında açmamı, `eskiStok = ______ ;` boşluğunu doldurmamı istedi, ikisini yazdım (`eskiStok = bulunanUrun.StokAdedi;`)
- Sonra "yani bunu yapınca ben anlamıyorum artık, kodları okuyamamaya başladım" dedim. Yapay zekâ konunun karışık olduğunu (kapsam, `try-catch` ve geri alma bir arada) ve yorgun olduğumu söyledi, bu eksiği çözmeden "bilinen sınırlama" olarak bırakmayı önerdi. `catch` içinde eski stoğu geri koyma satırını yazmadım, `eskiStok` kutusu şu an kullanılmıyor
- Kodu **baştan sona, blok blok** okumak istedim ("tek tek okuyalım"). Yapay zekâ `Program.cs`'i sekiz bloğa böldü (açılış, eski ürün kartları, menü döngüsü ve menü 1, menü 2, menü 3 başı, menü 3 devamı, menü 4, menü 5-6 ve geçersiz seçim), her blokta satır satır anlattı, sonunda küçük sorular sordu. İlk blokta "daha detaylı açıklar mısın" dedim, yapay zekâ benzetmeleri tabloyla ayırdı (kurabiye kalıbı, kurabiye, tepsi, depo, kapı görevlisi)
- Soruların bazılarına doğru, bazılarına kısmen doğru cevap verdim: `urunler` ile depo farkını doğru söyledim (tepsi geçici, depo kalıcı), `//` ile başlayan satırın çalışmadığını bildim, ürün bulunamazsa kutuda ne olduğunu sorduğunda ekrana yazılan mesajı söyledim (doğrusu: kutuda `null` var), `abc` yazınca çökmemesinin sebebini `try-catch` sandım (doğrusu: `TryParse` `false` döner, `catch`'e sıra gelmez), geçersiz menü seçiminde ekranda yazan mesajı kendi kelimelerimle söyledim (doğrusu: "Geçersiz seçim")
- Yapay zekâ benim için notlarıma `try-catch` (menülerde ve açılışta) ve "önce depo, sonra tepsi" başlıklarını ekledi (11, 12, 13). Menü 3'teki bilinen eksiği ve çözüm fikrini notlardan çıkarmasını ben istedim, çünkü notlarda unutmak istemediğim bilgiler olmalı, bilinen eksik README ve GELISIM'e ait
- Commit'ler: "Silme menusune try-catch eklendi", "Ekleme ve guncelleme menulerine try-catch eklendi", "Acilista veritabani baglantisi icin try-catch eklendi", "Liste guncellemesi SaveChanges sonrasina alindi"

### Versiyon 19: Menü 3'ün geri koyma satırı ve kodu metotlara bölmek

- Menü 3'ü bitirmek istedim ("menü 3 devam"). Yapay zekâ sorunu kısaca tekrar anlattı (`SaveChanges` hata verirse tepsideki etiket yeni sayıyı gösterir, depoda eski sayı kalır) ve `catch` içine etiketi eski sayıya geri çeviren tek bir satır yazmamı istedi
- İlk tepkim "eskiStok'a mı çevireceğiz" oldu, yani yönü ters anladım (`eskiStok`'u değiştireceğimi sandım). Yapay zekâ atama satırında sol tarafın değişen, sağ tarafın konan değer olduğunu `bulunanUrun.StokAdedi = yeniStokAdedi;` satırıyla gösterdi ve boşluk doldurma ipucu verdi (`______ = ______;`). `catch`'in içine `bulunanUrun.StokAdedi = eskiStok;` satırını ben yazdım, mesajın üstüne, doğru yere koydum
- Normal yolu test ettim (Peynir'in stoğunu 120'den 350'ye çektim, listede 350 göründü, hiçbir şey bozulmadı). Hata yolunu gerçekten denemek için yapay zekâ SQL Server servisini durdurmayı önerdi, zahmetli olduğu için denemeden geçtik. Bu yüzden `catch`'in içindeki satırın çalıştığını kendi gözümle görmedim, mantığına güveniyorum
- Commit: "Menu 3 hata olunca eski stok geri konuyor"
- Sonra kodu metotlara bölmeye başladık. Yapay zekâ metodu tarif kartı benzetmesiyle anlattı: menüde "kartı uygula" denir, tarifin içi dosyanın altında durur. Metotların `Program.cs`'in en altına yazıldığını ilk önce ben de hatırlamıştım ("bunu en alta yazıyorduk sanırım", doğruydu)
- Menü 1'den başladık. Metoda `UrunleriListele` adını yapay zekâ verdi (ben ad önermedim, "devam edelim" dedim). İlk denememde metodun başına `public` yazdım, Visual Studio hata verdi (`public` sınıf içindeki metotlarda kullanılıyor, burada sınıf yok, MarketSistemi'nden kalma alışkanlıktı). Yapay zekâ nedenini söyledi, ben sildim. `foreach` bloğunu metoda kopyalarken sadece başlığı kopyalamışım, içindeki `Console.WriteLine` satırı eksikti, yapay zekâ fark ettirdi, ben tamamladım. Menü 1'de `UrunleriListele();` çağrısını ben yazdım. Test ettim, çıktı eskisiyle aynı. Commit: "Urunleri listeleme metoda tasindi"
- Menü 2'yi kendim yaptım: metodu (`UrunleriAra`) ve içine bir parametre (`string aranacakUrun`) eklemeyi yapay zekâ söylemeden kendim yazdım. Menüde soru ve `ReadLine` kaldı, çağrıyı (`UrunleriAra(aranacakUrun);`) ben yazdım. Peynir ve olmayan bir ürünle test ettim. Commit: "Urun arama metoda tasindi"
- Menü 3'ü de kendim yaptım (yapay zekâ sıradaki olarak menü 5'i istemişti, ben menü 3'ü yazdım). Metodu (`StokGuncelle(string guncellenecekUrun)`) `try-catch` ve geri koyma satırı dahil olduğu gibi taşıdım, menüde çağrıyı yazdım. Üç durumu test ettim: olan ürün ve geçerli sayı, olmayan ürün, olan ürün ve `abc`. Commit: "Stok guncelleme metoda tasindi"
- Menü 4 bana zor geldi. Metoda `urunEkle` diye küçük harfle ve menüdeki kutu adlarıyla aynı parametrelerle (`yeniUrunAd, yeniUrunMarka, fiyatSayisi, stokSayisi`) başlamıştım, kırmızı çizgi çıktı. Büyük harfle `UrunEkle` ve `yeniUrunAd, yeniMarka, yeniFiyat, yeniStokAdedi` yaptım. Metodun içine ise menüdeki kodu aynen yapıştırdım, `if (fiyatGecerli && stokGecerli)` ve `else` de dahil. Yapay zekâ bu iki kutunun (`fiyatGecerli`, `stokGecerli`) menüde yaşadığını, metodun onları göremediğini söyledi
- Ne metoda gideceğini, ne menüde kalacağını bir türlü oturtamadım, "ben hâlâ anlamadım, salağım sanırım" dedim (saat 23:40'tı). Yapay zekâ işi ikiye ayırdı: menü, kullanıcıya soran ve kontrol eden garson; metot, veritabanına kaydeden mutfak. Metodun içi için kod bloğunu yapay zekâ verdi (benim kendi satırlarımdı, sadece kutu adları parametre adlarıyla değişmişti). Ben yapıştırınca üç satırda eski kutu adları (`yeniUrunMarka`, `fiyatSayisi`, `stokSayisi`) kalmıştı, kırmızı çizili yerleri ipucuyla (hangi ad hangi satıra gelir) düzelttim
- Menüde çağrıyı `UrunEkle(yeniUrunAd, yeniUrunMarka, fiyatSayisi, stokSayisi);` diye doğru yazdım ama `if / else`'i silmiştim. Yapay zekâ bunun riskini söyledi (fiyata `abc` yazılırsa `TryParse` başarısız olur, kutuya `0` konur, ürün 0 fiyatla eklenirdi). `if (fiyatGecerli && stokGecerli)` ve `else` mesajını ben geri yazdım
- Test ettim: geçerli ürünle (Karpuz) ekledim, "Yeni Ürün Eklendi" çıktı, menü 1'de göründü
- Menü 5'i kendim yaptım: metodu (`UrunSil(string silinecekUrun)`) `try-catch` ve "önce depo, sonra tepsi" sırasıyla taşıdım, `bulunanUrun`'u `try`'ın dışında açtım, menüde çağrıyı yazdım. Karpuz'u silerek test ettim (silindi, listeden gitti)
- Bu sürümde bir şeyi yeniden gördüm: metodun içi menüdeki kutuları göremez (kapsam, Versiyon 18'deki oda benzetmesiyle aynı fikir). Malzeme metoda parametre olarak verilir. Menü ve metot ayrımını (soran kısım menüde, kaydeden kısım metotta) menü 4'te zor oturttum
- Commit'ler: "Menu 3 hata olunca eski stok geri konuyor", "Urunleri listeleme metoda tasindi", "Urun arama metoda tasindi", "Stok guncelleme metoda tasindi", "Urun silme metoda tasindi". Menü 4'ün metoda taşınması ayrı bir commit olmadan "Urun silme metoda tasindi" commit'ine girdi

### Versiyon 20: Metotları UrunServisi sınıfına taşımak

- Metotları bölünce "bu metotları sınıfa koymak nasıl olurdu? Saçma mı?" diye sormuştum. Yapay zekâ saçma olmadığını, biraz daha zor olduğunu (alan ve constructor gerekir) söylemişti. Bu gün "metotları taşıdık" dedim, yani metotları `Program.cs`'in altına taşımayı kastetmiştim. Sonra "sınıfa taşıyalım mı, yoksa yol haritasında mı devam edelim" diye sordum. Yapay zekâ finallere (27–28 Aralık) 17 gün kaldığı için sınıfa taşımayı ve HTML/CSS'i finalden sonraya bırakmayı önerdi. Ben "direkt taşıyalım" dedim ve aynı akşam yaptık (yapay zekânın önerisinden farklı karar verdim)
- Fikri yapay zekâ garson (menü) ve mutfak (metotlar) benzetmesini sürdürerek anlattı: mutfak ayrı bir sınıf olacak, kendi kapı görevlisini (`db`) ve kendi tepsisini (`urunler`) kendi rafında tutacak. Sınıfın içinde tutulan bu kutulara alan (field) deniyor
- Yeni dosyayı (`UrunServisi.cs`) Add → Class ile ekledim, `public class UrunServisi` satırı bende hazır geldi. İki alanı yapay zekâ söyledi (`private StokDbContext` ve `private List<Urun>`), adlarını `_db` ve `_urunler` olarak ben yazdım (yapay zekâ alt çizgi önermemişti, sonra bunun alanlar için yaygın bir alışkanlık olduğunu söyledi). "Neden `private`" diye sordum: malzemeye sadece mutfak dokunsun, garson (menü) mutfaktan metotlar üzerinden istesin
- Kurucu metodu (constructor) kavramını ve satırın şeklini (`public UrunServisi(StokDbContext db, List<Urun> urunler)`) yapay zekâ gösterdi. "Yeni bir `public` mi oluşturacağız" diye sordum (yeni bir sınıf sandım, aslında sınıfın içine eklenen bir parçaydı). İlk denememde constructor'ı sınıfın dışına yazdım: alanların hemen altına sınıfı kapatan `}` koymuştum, constructor onun altında kaldı. Visual Studio "Invalid token '}' in a member declaration" ve "} expected" hatalarını verdi (ekran görüntüsü gönderdim). Yapay zekâ fazla `}`'in yerini gösterdi, ben düzelttim
- Constructor'ın içini anlamadım ("ne" dedim). Yapay zekâ ilk satırı yazdı (`_db = db;`), "bu ne demek, detaylıca söylesene" dedim. Yapay zekâ parametre (kapıda teslim edilen geçici emanet) ile alan (mutfağın kendi rafı) farkını anlattı, `db` ve `_db`'nin kopya olmadığını, aynı kapı görevlisini gösterdiğini söyledi. İkinci satırı (`_urunler = urunler;`) ben yazdım
- `UrunleriListele`'yi ilk taşıdığım metot yaptım. Metodu kopyalayıp sınıfa yapıştırırken yeri bilmiyordum ("nereye yapıştıracağım" dedim, yapay zekâ constructor'ın altını ve sınıfın kapanış `}`'inin üstünü gösterdi). İlk yapıştırışta `public`'i eklememiştim ve `urunler`'i `_urunler` yapmamıştım. Yapay zekâ ikisini söyledi, "`_urunler` neden yaptık" diye sordum: sınıfın içinde `urunler` adında bir şey yok, mutfaktaki tepsinin adı `_urunler`. İkisini düzelttim
- Mutfağı `Program.cs`'te açmak: nereye yazacağımı bulamadım ("anlamadım" dedim). Yapay zekâ `Program.cs`'teki yeri (açılıştaki `try-catch`'in altı, ürün kartlarının üstü) gösterdi ve boşluk doldurma ipucu verdi (`___ ___ = new ___(___, ___);`). İlk denememde `new UrunServisi UrunServisi = new UrunServisi(db, urunler);` yazdım (başta fazladan `new`, değişken adı da sınıf adıyla aynı). "İlk başta new yapmıyor muyduk" diye sordum, yapay zekâ `new`'in `=`'in sağında durduğunu `Urun sut = new Urun();` ile gösterdi. Son hâli: `UrunServisi urunServisi = new UrunServisi(db, urunler);` (adı `urunServisi` yapmayı ben seçtim, yapay zekâ `servis` demişti)
- Menü 1'de çağrıyı (`urunServisi.UrunleriListele();`) ben yazdım. Test ettim, liste eskisiyle aynı çıktı. Sonra `Program.cs`'teki eski `UrunleriListele`'yi sildim
- Diğer dört metodu aynı kalıpla ben taşıdım: kopyala, `public` ekle, `urunler` → `_urunler`, `db` → `_db`, menüde çağrıyı `urunServisi.` ile yaz, test et, eski metodu sil. `UrunleriAra`'yı ilk seferde doğru yaptım. `StokGuncelle`'de `public`'i unutmuştum, yapay zekâ fark ettirdi. `UrunEkle` ve `UrunSil` ilk denemede doğruydu. `try-catch` ve eski stoğu geri koyan satır taşınırken aynen kaldı. Menü 4'te `if (fiyatGecerli && stokGecerli)` ve `else` menüde kaldı. Taşıdıktan sonra `Program.cs`'in altında metot kalmadı
- Testler: menü 1 (liste geldi); menü 2 (Peynir bulundu, olmayan ürün "Bulunamadı"); menü 3 (olmayan ürün "Bulunamadı", Ekmek'in stoğunu 200'den 1000'e çektim, listede 1000 göründü); menü 4 (Çilek eklendi ve listede göründü, bütün alanlara `abc` yazınca "Geçersiz fiyat veya stok adedi" çıktı); menü 5 (Yoğurt'u sildim, listeden gitti, olmayan ürün için "Bulunamadı"). Test verisi veritabanında kaldı: Ekmek'in stoğu 1000, Çilek eklendi, Yoğurt silindi
- Taşıdıktan sonra menü 3'te geçersiz stok (`abc`) yazmayı denemedim, sadece olmayan ürünü ve geçerli sayıyı denedim. `catch`'in geri koyma yolu da hâlâ gerçek bir kesintiyle denenmedi
- Commit: "Metotlar UrunServisi sinifina tasindi". GitHub'da bir de "Merge branch 'master'..." commit'i göründü, çünkü GELISIM ve README'yi GitHub'dan düzenlemiştim, Visual Studio iki geçmişi birleştirdi
- Bu sürümde sınıf, alan (field), constructor, `public` / `private` ve parametre ile alan farkı gibi nesneye yönelik temel şeyleri gerçek bir projede kullandım. Constructor'ın içi (`_db = db;`) ve nesneyi `Program.cs`'te oluşturan satır bana zor geldi

## Özet: kim ne yaptı?

- **Yapay zekâ gösterdi:** `{ get; set; }`, `List`, `.Add` ve `foreach`, `Where` ve `=>` yapısı, `OrderBy` yapısı, `OrderByDescending`, `FirstOrDefault` ve `null` kavramı, `GroupBy` adı ve iç içe `foreach`, `Console.ReadLine()`, `while` fikri (ipucuyla) ve `else if` tuzağı, `int.Parse` ve `int.TryParse(..., out int ...)` kalıbı, EF Core paketleri, `DbSet<Urun>`, `OnConfiguring` ve bağlantı adresi, `Add-Migration` ve `Update-Database` komutları, `-Verbose` ile hatayı görmek, primary key (Id) fikri, `db.SaveChanges()` ve `ToList()`, ürün ekle menüsü önerisi, `TryParse` üç kutu tablosu, `&&`, kartın özelliğine değer atama örneği, listenin veritabanından ayrı olması (depo ve tepsi) ve `urunler.Add` ipucu, `Remove` adı ve silmede iki yerden çıkarma, `try-catch` kalıbı ve hangi satırın veritabanına gittiği, `try`'ın dışında kutu açma (kapsam), açılış için iskelet, `localhostt` ile deneme, "önce depo, sonra tepsi" kuralı, menü 3'teki eksik ve çözüm fikri (eski stoğu geri koymak), metot kavramı (tarif kartı) ve metotların dosyanın altına yazılması, `public`'in burada kullanılmayacağı, menü 4'te neyin menüde neyin metotta kalacağı (garson ve mutfak), metot içi kodunun son hâli (menü 4), `if / else`'in menüde kalması gerektiği, metotları ayrı bir sınıfa taşıma fikri ve mutfak (`UrunServisi`) benzetmesi, sınıfın içinde alan (field) ve `private`, constructor kavramı ve satırın şekli, `_db = db;` satırı ve parametre ile alan farkı, nesneyi `Program.cs`'te oluşturan satırın yeri ve boşluk doldurma ipucu, sınıfın içinde metotların `public` olması, her metotta `urunler` → `_urunler` ve `db` → `_db` değişikliği
- **Kendim yaptım:** `Urun` sınıfını ve dört özelliğini yazmak, bütün kod satırlarını yazmak, LINQ şartlarını ve null kontrolünü yazmak, menü seçeneklerini seçmek (ürün silmeyi ben istedim), `while` şartını ve menü yapısını kurmak, ürün arama, stok güncelleme, ürün ekleme ve ürün silme bloklarını yazmak, `StokDbContext` sınıfını ve `using` satırını yazmak, `Urun`'a `Id` eklemek, ürünleri veritabanına eklemek, `ToList()` ile okumak, stok güncellemeye `SaveChanges()` koymak (boşluk doldurma ipucuyla), `urunler.Add(yeniUrun)` satırını yazmak (boşluk doldurma ipucuyla), üç menüye (3, 4, 5) `try-catch` yazmak (menü 5 ipuçlarıyla, 3 ve 4 ilk denemede), açılışa `try-catch` yazmak (iskelet ve boşluk doldurma ipuçlarıyla), ekleme ve silmede sırayı düzeltmek, `eskiStok` satırlarını yazmak (ipucuyla), menü 3'ün `catch`'ine eski stoğu geri koyan satırı yazmak (boşluk doldurma ipucuyla), menü 1'in metodunu ve çağrısını yazmak (ipuçlarıyla), menü 2, 3 ve 5'in metotlarını parametreleriyle ve çağrılarıyla kendim yazmak, menü 4'te çağrıyı ve `if / else`'i menüye geri yazmak, `localhostt` testini yapıp geri almak, eksikleri fark etmek (çıkış mesajı, listede stok, ürünlerin yorum yüzünden tabloya girmediği), SSMS'te tabloyu kontrol etmek, testleri çalıştırmak ve her adımdan sonra commit atmak, `UrunServisi.cs` dosyasını eklemek, alanlara `_db` ve `_urunler` adlarını vermek, constructor'ı sınıfın içine taşımak ve ikinci satırı (`_urunler = urunler;`) yazmak, `UrunServisi urunServisi = new UrunServisi(db, urunler);` satırını (ipuçlarıyla, `urunServisi` adını kendim seçerek) yazmak, beş metodu sınıfa taşımak (`public`, `_db`, `_urunler`), menülerde çağrıları `urunServisi.` ile yazmak, eski metotları silmek, testleri çalıştırıp commit atmak
- **Bana zor geldi:** `TryParse` ve `out` (ürün eklerken tekrar karıştırdım), lambda (`=>`), `GroupBy`, `DbContext` ve `OnConfiguring`, migration kavramı, veritabanı ile listenin ayrı olması (`urunler.Add` neden gerekli), `try`'ın içinde açılan kutunun dışarıdan görünmemesi (kapsam), menü 3'teki eski stoğu geri koyma konusu (önce yarıda bıraktım, sonra Versiyon 19'da bitirdim), kodu bir anda hepsini okumak (yorulunca okuyamaz hâle geldim, blok blok okuyunca oturdu), menü 4'ü metoda bölmek (neyin menüde neyin metotta kalacağı, parametre adları), constructor'ın içi (`_db = db;`, parametre ile alan farkı), constructor'ın nereye yazılacağı (sınıfın içinde, `}`'in önünde), nesneyi `Program.cs`'te oluşturan satır (`new`'ün yeri)

## Bilinen sınırlamalar

- Menü 3'teki geri koyma satırının (`catch` içinde `bulunanUrun.StokAdedi = eskiStok;`) hata yolu gerçek bir veritabanı kesintisiyle denenmedi, sadece normal yol test edildi
- Metotlar `UrunServisi` sınıfına taşındıktan sonra menü 3'te geçersiz stok (`abc`) tekrar denenmedi
- `try-catch` sadece menü 3, 4, 5 ve açılışta var. Mesajlar genel ("veritabanı hatası oluştu"), hatanın asıl nedenini göstermiyor
- Aynı adda ürün eklenmesini engelleyen kontrol yok (test ederken iki "Muz" eklendi). Ürün adı ve marka boş bırakılabiliyor
- Silme ada göre çalışıyor, aynı adda birden fazla ürün varsa sadece ilk bulunan silinir. Silmeden önce onay sorulmuyor
- Bağlantı adresi (connection string) `StokDbContext` içine yazılı, ayrı bir ayar dosyasında değil
- Arama ve silme büyük / küçük harfe duyarlı, boşlukları temizlemiyor ve kısmi arama yok
- Stok güncellerken ve ürün eklerken negatif sayı da kabul ediliyor
- `Where`, `OrderBy`, `Sum` ve `GroupBy` örnekleri menüye bağlı değil, yorum satırı olarak duruyor
- İlk dört ürünü ekleyen satırlar yorum satırı olarak duruyor, proje yeni kurulursa tablo boş gelir (ürünler menüden eklenebilir)
- Metotlar artık `UrunServisi` sınıfında (`UrunServisi.cs`), menü ve sorular `Program.cs`'te. `db` ve `urunler` `Program.cs`'te oluşturulup sınıfa veriliyor. Sınıfın metotları hem ekrana yazıyor (`Console.WriteLine`) hem de veritabanıyla konuşuyor, ekranla veritabanı işini ayırmadım

## Sonraki adımlar

- [x] Proje ve `Urun` sınıfı
- [x] `List<Urun>` ve ürün eklemek
- [x] LINQ: `Where`, `OrderBy` / `OrderByDescending`
- [x] LINQ: `Sum`
- [x] LINQ: `FirstOrDefault` ve null kontrolü
- [x] LINQ: `GroupBy`
- [x] Menü, ürünleri listelemek ve ürün aramak
- [x] Menü döngüsü (`while`), geçersiz seçim ve çıkış mesajı
- [x] Stok güncelleme
- [x] Geçersiz sayı kontrolü (`TryParse`)
- [x] Aşama 2: EF Core ve SQL Server ile ürünleri kalıcı olarak kaydetmek
- [x] Ürün ekleme (veritabanıyla)
- [x] Ürün silme (veritabanıyla)
- [x] Veritabanı hataları için `try-catch` (açılış, menü 3, 4, 5)
- [x] Ekleme ve silmede "önce depo, sonra tepsi" sırası
- [x] Menü 3'te hata olunca eski stoğu geri koymak
- [x] Kodu metotlara bölmek
- [x] Metotları ayrı bir sınıfa taşımak (`UrunServisi`)
