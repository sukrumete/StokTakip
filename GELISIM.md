# Stok Takip 📦

StokTakip'i yaparken nasıl ilerlediğimi, nerede takıldığımı ve yapay zekâdan nerede yardım aldığımı anlatan not. Bu günlük projenin **Aşama 1** (veritabanı olmadan konsol uygulaması) ve **Aşama 2** (EF Core ve SQL Server ile kalıcı veri, ürün ekleme ve silme) hâlini anlatıyor. Aşama 2'yi planda final sınavlarından sonraya bırakmıştık, ama finallerden önce başlamak istedim.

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

## Özet: kim ne yaptı?

- **Yapay zekâ gösterdi:** `{ get; set; }`, `List`, `.Add` ve `foreach`, `Where` ve `=>` yapısı, `OrderBy` yapısı, `OrderByDescending`, `FirstOrDefault` ve `null` kavramı, `GroupBy` adı ve iç içe `foreach`, `Console.ReadLine()`, `while` fikri (ipucuyla) ve `else if` tuzağı, `int.Parse` ve `int.TryParse(..., out int ...)` kalıbı, EF Core paketleri, `DbSet<Urun>`, `OnConfiguring` ve bağlantı adresi, `Add-Migration` ve `Update-Database` komutları, `-Verbose` ile hatayı görmek, primary key (Id) fikri, `db.SaveChanges()` ve `ToList()`, ürün ekle menüsü önerisi, `TryParse` üç kutu tablosu, `&&`, kartın özelliğine değer atama örneği, listenin veritabanından ayrı olması (depo ve tepsi) ve `urunler.Add` ipucu, `Remove` adı ve silmede iki yerden çıkarma
- **Kendim yaptım:** `Urun` sınıfını ve dört özelliğini yazmak, bütün kod satırlarını yazmak, LINQ şartlarını ve null kontrolünü yazmak, menü seçeneklerini seçmek (ürün silmeyi ben istedim), `while` şartını ve menü yapısını kurmak, ürün arama, stok güncelleme, ürün ekleme ve ürün silme bloklarını yazmak, `StokDbContext` sınıfını ve `using` satırını yazmak, `Urun`'a `Id` eklemek, ürünleri veritabanına eklemek, `ToList()` ile okumak, stok güncellemeye `SaveChanges()` koymak (boşluk doldurma ipucuyla), `urunler.Add(yeniUrun)` satırını yazmak (boşluk doldurma ipucuyla), eksikleri fark etmek (çıkış mesajı, listede stok, ürünlerin yorum yüzünden tabloya girmediği), SSMS'te tabloyu kontrol etmek, testleri çalıştırmak ve her adımdan sonra commit atmak
- **Bana zor geldi:** `TryParse` ve `out` (ürün eklerken tekrar karıştırdım), lambda (`=>`), `GroupBy`, `DbContext` ve `OnConfiguring`, migration kavramı, veritabanı ile listenin ayrı olması (`urunler.Add` neden gerekli)

## Bilinen sınırlamalar

- Aynı adda ürün eklenmesini engelleyen kontrol yok (test ederken iki "Muz" eklendi). Ürün adı ve marka boş bırakılabiliyor
- Silme ada göre çalışıyor, aynı adda birden fazla ürün varsa sadece ilk bulunan silinir. Silmeden önce onay sorulmuyor
- Bağlantı adresi (connection string) `StokDbContext` içine yazılı, ayrı bir ayar dosyasında değil
- Arama ve silme büyük / küçük harfe duyarlı, boşlukları temizlemiyor ve kısmi arama yok
- Stok güncellerken ve ürün eklerken negatif sayı da kabul ediliyor
- `Where`, `OrderBy`, `Sum` ve `GroupBy` örnekleri menüye bağlı değil, yorum satırı olarak duruyor
- İlk dört ürünü ekleyen satırlar yorum satırı olarak duruyor, proje yeni kurulursa tablo boş gelir (ürünler menüden eklenebilir)
- Her şey `Program.cs` içinde tek blokta, metotlara bölünmedi
- `db.SaveChanges()` için hata yönetimi (`try-catch`) yok (ekleme, güncelleme ve silmede), veritabanı kapalıysa program çöker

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
- [ ] Kodu metotlara bölmek
- [ ] Veritabanı hataları için `try-catch`
