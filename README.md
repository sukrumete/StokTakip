Stok Takip 📦

C# ile yazılmış basit bir konsol stok takip uygulaması. C# öğrenme sürecimdeki beşinci projem. Ürünleri bir listede tutuyor, listeliyor, ada göre arıyor ve stok adedini güncelliyor. Bu README projenin Aşama 1 hâlini anlatıyor: veritabanı yok, her şey programın hafızasında duruyor. Aşama 2'de (final sınavlarımdan sonra) aynı projeyi EF Core ve SQL Server ile kalıcı hâle getirmeyi planlıyorum.

Ne yapıyor?

Program açılınca bir menü gösterir, çıkış seçilene kadar tekrar eder:

Ürünleri listele: Ad, fiyat ve stok adedi gösterilir
Ürün ara: Ürün adı yazılır, bulunursa ad ve fiyatı gösterilir, bulunamazsa "Bulunamadı" der
Stok güncelle: Ürün adı yazılır, mevcut stok gösterilir, yeni stok adedi sorulur ve güncellenir. Ürün bulunamazsa uyarır. Yeni stok sayı değilse (örneğin abc) program çökmez, "Geçersiz stok adedi" der
Çıkış: "Çıkış yapılıyor..." yazıp programı bitirir

Menüde olmayan bir seçim yazılırsa "Geçersiz seçim" der ve menüye döner.

Program açılırken kodun içinde elle yazılmış dört ürünle başlar: Süt, Ekmek, Peynir ve Yoğurt (ad, marka, fiyat ve stok adedi).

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

Hatalı girişte örnek çıktı:

Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Çıkış
3
Stok Güncellenecek Ürün Adı:
Peynir
Mevcut Stok Adedi: 50
Yeni Stok Adedi:
abc
Geçersiz stok adedi
LINQ denemeleri

Projenin ilk yarısında listeyi LINQ ile sorguladım: Where (süzme), OrderBy / OrderByDescending (sıralama), Sum (toplama), FirstOrDefault (tek ürün bulma, boş gelirse kontrol) ve GroupBy (markaya göre gruplama). Bu denemeler çalıştı ama menüye bağlı değil: Program.cs içinde yorum satırı olarak duruyor. Menüde sadece FirstOrDefault (arama ve stok güncelleme için) kullanılıyor.

Kullanılanlar
C#
.NET 10
LINQ
Dosyalar
Program.cs: ürünlerin eklenmesi, menü ve menü seçeneklerinin kodu
Urun.cs: bir ürünün bilgileri (Ad, Marka, Fiyat, StokAdedi)
Nasıl çalıştırılır?

Projeyi Visual Studio'da açıp çalıştırın (F5). Veritabanı ya da ek paket gerekmiyor. Gereksinim: .NET 10.

Nasıl çalıştım?
Bu projeyi yapay zekâ ile soru-cevap şeklinde ilerleyerek yaptım. Yapay zekâ bana sorular sordu, ipuçları verdi ve kavramları benzetmelerle (kurabiye kalıbı, tepsi, koli, zarf) açıkladı.
Kod satırlarını kendim yazdım. Takıldığım yerde ipucu istedim, hatalarımın nedenini sordum. Bazı yerlerde çözümü, bazı yerlerde de cevabı neredeyse veren ipuçlarını yapay zekâ verdi (örneğin OrderByDescending adını bir ipucunda doğrudan söyledi).
Anlamadığım kodu yapıştırmadım. Her değişiklikten sonra programı kendim çalıştırıp test ettim.
Her adımdan sonra commit attım. Nerede kendim bulduğumu, nerede yardım aldığımı sürüm sürüm GELISIM.md dosyasında yazacağım.
Yapay zekâ yardımı

Bu projede Claude (yapay zekâ) ile birlikte çalıştım. Dökümü şöyle:

Yapay zekânın yaptığı:

Projenin planını çıkardı: önce veritabanı olmadan konsol uygulaması (Aşama 1), sonra EF Core ve SQL Server (Aşama 2).
Konuları benzetmelerle, adım adım anlattı.
Kalıpları gösterdi: { get; set; } ile özellik yazmak, List<Urun> ile .Add ve foreach, LINQ'nun Where ve => yapısı, OrderBy yapısı, Sum yapısı.
OrderByDescending, FirstOrDefault ve GroupBy adlarını söyledi. FirstOrDefault'ta bulunamazsa null döndüğünü ve programın çökebileceğini (NullReferenceException) anlattı. GroupBy'ı koli benzetmesiyle ve iç içe foreach yerleşimini gösterdi.
Menü için while döngüsünü, Console.ReadLine() kullanımını, seçim kutusunun döngüden önce açılması gerektiğini ve else if zincirini (iki ayrı if ile else kullanmanın tuzağını) gösterdi.
Stok güncelleme için int.Parse ve int.TryParse(..., out int ...) kalıbını gösterdi. abc yazınca programın çökeceğini denememi önerdi, çözüm olarak TryParse'ı gösterdi.
Hatalarımı bulmam için ipucu verdi (örneğin = ile == karışıklığı, Fiyat yerine StokAdedi yazmam, urun adını lambda dışında kullanmam, else'i yanlış yere yazmam).
Notlarımın ve bu README'nin ilk taslağının yazılmasına yardım etti.

Benim yaptığım:

Urun sınıfını ve dört özelliğini, Program.cs içindeki bütün kod satırlarını kendim yazdım (ürünleri eklemek, menü, listeleme, arama, stok güncelleme).
Ürün için hangi bilgileri tutacağımı (Ad, Marka, Fiyat, StokAdedi) kendim düşündüm. Visual Studio'nun gri tahminlerini kabul etmedim, kendim yazdım.
LINQ satırlarındaki şartları (urun.Fiyat > 20, urun.StokAdedi < 100, urun.Ad == "Peynir"), foreach döngülerini, FirstOrDefault sonrası if (... != null) / else kontrolünü kendim yazdım.
Menüde hangi seçeneklerin olacağını kendim seçtim (listele, ara, stok güncelle, çıkış). Ürün ekle seçeneğini tekrar olacağı için bilerek eklemedim. Çıkış yazınca kullanıcının bunu görmesi gerektiğini ve listede stoğun da görünmesi gerektiğini kendim fark ettim.
while şartını (secim != "4"), if / else if / else zincirini, ürün arama ve stok güncelleme bloklarını yazdım. Arama bloğunu yazarken önceki FirstOrDefault satırına bakarak kalıbı kullandım.
Programı farklı girdilerle (olan ürün, olmayan ürün, geçersiz seçim, harf girişi, çıkış) kendim test ettim. Her adımdan sonra commit attım.

Yani kavramları ve kalıpları yapay zekâ gösterdi, programı ben yazdım. Birçok yerde ipucu aldım, bunu saklamıyorum.

Bu projede öğrendiklerim
Sınıf ve özellik: kendi Urun sınıfımı yazmak, { get; set; }, kalıptan (new Urun()) ürün üretmek
Liste: List<Urun> ile kendi sınıfımı listede tutmak, Add, foreach
LINQ: Where, OrderBy / OrderByDescending, Sum, FirstOrDefault, GroupBy ve => (lambda) yapısı
null kavramı: FirstOrDefault bulamazsa null döner, kontrol etmezsem program çöker
Menü: while ile çıkış seçilene kadar tekrarlamak, else if zinciri, Console.ReadLine()
int.TryParse ile güvenli sayı alma ve Parse ile farkı
Bulunan ürün listedeki aynı üründür: özelliğini değiştirince listedeki ürün de değişir
Alışkanlıklar: her değişiklikten sonra test etmek, küçük adımlarla commit atmak, dürüst README

En çok zorlandığım konular: GroupBy (özellikle gruplarla çalışırken elimdeki şeyin ürün değil grup olması), TryParse'ın out mantığı (hâlâ unutuyorum) ve lambda'daki urun adının sadece ok işaretinin içinde geçerli olması. Ayrıca sürekli ;, =, ) gibi işaretleri unutuyorum. Tekrar ederek oturtmaya devam ediyorum.

Bilinen sınırlamalar
Veriler kalıcı değil. Program kapanınca tepsi (liste) silinir. Yaptığım stok güncellemeleri kaybolur, açılınca kodun içindeki dört ürün yeniden gelir. Bunu Aşama 2'de veritabanıyla çözmeyi planlıyorum.
Yeni ürün eklemek ya da ürün silmek yok. Ürünler kodun içinde elle yazılı.
Arama büyük/küçük harfe duyarlı ve boşlukları temizlemiyor: peynir ya da Peynir  yazılırsa ürün bulunamıyor.
Arama tam ada göre çalışıyor, kısmi arama (örneğin Pey) yok.
Stok güncellerken negatif sayı da kabul ediliyor (-5 gibi).
LINQ'nun Where, OrderBy, Sum ve GroupBy örnekleri menüye bağlı değil, yorum satırı olarak duruyor.
Her şey tek dosyada (Program.cs) ve metotlara bölünmedi.
İleride yapmayı düşündüklerim
Aşama 2: EF Core ve SQL Server ile ürünleri kalıcı olarak veritabanına kaydetmek
Kodu metotlara bölmek
Ürün ekleme ve silme seçenekleri

👉 Sürüm sürüm detaylı gelişim günlüğü: GELISIM.md
