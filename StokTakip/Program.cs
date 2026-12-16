using Microsoft.EntityFrameworkCore;
using StokTakip;

StokDbContext db = new StokDbContext();

//Kategori unluMamulleri = new Kategori();
//unluMamulleri.Ad = "Unlu Mamülleri";
//db.Kategoriler.Add(unluMamulleri);
//db.SaveChanges();

//Kategori Unlu Mamülleri = new Kategori();
//Ekmek.Ad = "Ekmek";
//db.Kategoriler.Add(Ekmek);
//db.SaveChanges();




List<Urun> urunler = new List<Urun>();
try
{
    urunler = db.Urunler.Include(urun => urun.Kategori).ToList();
}
catch
{
    Console.WriteLine("Veritabanı bağlantısı kurulamadı. Lütfen bağlantınızı kontrol edin.");
    return;
}
List<Kategori> kategoriler = db.Kategoriler.ToList();


UrunServisi urunServisi = new UrunServisi(db, urunler);



Urun sut = new Urun();
sut.Ad = "Süt";
sut.Marka = "Sütko";
sut.Fiyat = 40.5m;
sut.StokAdedi = 100;
//db.Urunler.Add(sut);
//db.SaveChanges();


Urun ekmek = new Urun();
ekmek.Ad = "Ekmek";
ekmek.Marka = "Ekmeko";
ekmek.Fiyat = 15.5m;
ekmek.StokAdedi = 200;
//db.Urunler.Add(ekmek);
//db.SaveChanges();


Urun peynir = new Urun();
peynir.Ad = "Peynir";
peynir.Marka = "Peynirko";
peynir.Fiyat = 50.5m;
peynir.StokAdedi = 50;
//db.Urunler.Add(peynir);
//db.SaveChanges();

Urun yogurt = new Urun();
yogurt.Ad = "Yoğurt";
yogurt.Marka = "Sütko";
yogurt.Fiyat = 30.5m;
yogurt.StokAdedi = 150;
//db.Urunler.Add(yogurt);
//db.SaveChanges();


string secim = "";
while (secim != "9")
{
    Console.WriteLine("Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Ürün Ekle 5-) Ürün Silme 6-) Ürün Özeti 7-) Kategori Özeti 8-) Kategori Ekle 9-) Çıkış");
    secim = Console.ReadLine();
    if (secim == "1")
    {
        urunServisi.UrunleriListele();
    }

    else if (secim == "2")
    {
        Console.WriteLine("Aranacak Ürün Adı:");
        string aranacakUrun = Console.ReadLine();
        urunServisi.UrunleriAra(aranacakUrun);

    }

    else if (secim == "3")
    {
        Console.WriteLine("Stok Güncellenecek Ürün Adı:");
        string guncellenecekUrun = Console.ReadLine();
        urunServisi.StokGuncelle(guncellenecekUrun);

    }

    else if (secim == "4")
    {



        Console.WriteLine("Yeni Ürün Adı:");
        string yeniUrunAd = Console.ReadLine();
        bool urunVarMi = urunler.Any(urun => urun.Ad.Trim().ToLower() == yeniUrunAd.Trim().ToLower());
        if (urunVarMi)
        {
            Console.WriteLine("Bu isimde bir ürün zaten mevcut.");
            continue;
        }
        Console.WriteLine("Yeni Ürün Markası");
        string yeniUrunMarka = Console.ReadLine();
        Console.WriteLine("Yeni Ürün Fiyat");
        string yeniUrunFiyat = Console.ReadLine();
        bool fiyatGecerli = decimal.TryParse(yeniUrunFiyat, out decimal fiyatSayisi);
        if (!fiyatGecerli)
        {
            Console.WriteLine("Geçersiz fiyat");
            continue;
        }
        Console.WriteLine("Yeni Ürün Stok");
        string yeniUrunStok = Console.ReadLine();
        bool stokGecerli = int.TryParse(yeniUrunStok, out int stokSayisi);
        if (!stokGecerli)
        {
            Console.WriteLine("Geçersiz stok adedi");
            continue;
        }
        foreach (var kategori in kategoriler)
        {
            Console.WriteLine(kategori.Id + " - " + kategori.Ad);
        }
        if (kategoriler.Count == 0)
        {
            Console.WriteLine("Kategori bulunamadı. Lütfen önce kategori ekleyin.");
            continue;
        }
        Console.WriteLine("Yeni Ürün Kategorisi");
        string yeniUrunKategori = Console.ReadLine();
        bool kategoriGecerli = int.TryParse(yeniUrunKategori, out int kategoriId);
        bool kategoriVarMi = kategoriler.Any(kategori => kategoriId == kategori.Id);
        if (!kategoriGecerli || !kategoriVarMi)
        {
            Console.WriteLine("Geçersiz Kategori Id");
            continue;
        }
        urunServisi.UrunEkle(yeniUrunAd, yeniUrunMarka, fiyatSayisi, stokSayisi, kategoriId);

    }

    else if (secim == "5")
    {
        Console.WriteLine("Silenecek Ürün Adı:");
        string silinecekUrun = Console.ReadLine();

        urunServisi.UrunSil(silinecekUrun);
    }

    else if (secim == "6")
    {
        urunServisi.UrunOzeti();
    }

    else if (secim == "7")
    {
        urunServisi.KategoriOzeti();
    }

    else if (secim == "8")
    {

        Console.WriteLine("Yeni Kategori Adı:");
        string yeniKategoriAd = Console.ReadLine();
        bool kategoriVarMi = kategoriler.Any(kategori => kategori.Ad.Trim().ToLower() == yeniKategoriAd.Trim().ToLower());
        if (kategoriVarMi)
        {
            Console.WriteLine("Bu İsimde Kategori Mevcut");
            continue;
        }
        Kategori yeniKategori = new Kategori();
        yeniKategori.Ad = yeniKategoriAd;
        try
        {

 
            db.Kategoriler.Add(yeniKategori);
            db.SaveChanges();
            kategoriler.Add(yeniKategori);
            Console.WriteLine("Yeni Kategori Eklendi: " + yeniKategori.Ad);
        }
        catch
        {
            Console.WriteLine("Kategori eklenirken veritabanı hatası oluştu");
        }
    }

    else if (secim == "9")
    {
        Console.WriteLine("Çıkış yapılıyor...");
    }
    else
    {
        Console.WriteLine("Geçersiz seçim");
    }
}
 









//var pahaliUrunler = urunler.Where(urun => urun.Fiyat > 20);
//foreach (Urun urun in pahaliUrunler)
//{
//    Console.WriteLine("Pahalı Ürün: " + urun.Ad + " - " + urun.Fiyat);
//}

//var pahalidenUcuza = urunler.OrderByDescending(urun => urun.Fiyat);
//foreach (Urun urun in pahalidenUcuza)
//{
//    Console.WriteLine("Pahalıdan Ucuz: " + urun.Ad + " - " + urun.Fiyat);
//}


//var azStokluUrunler = urunler.Where(urun => urun.StokAdedi < 100);
//foreach (Urun urun in azStokluUrunler)
//{
//    Console.WriteLine("Az Stoklu Ürünler : " + urun.Ad + " - " + urun.StokAdedi);
//}

//var bulunanUrunler = urunler.Where(urun => urun.Ad == "Peynir");
//foreach (Urun urun in bulunanUrunler)
//{
//    Console.WriteLine("Bulunan Ürünler :  " + urun.Ad + " - " + urun.Fiyat);
//}

//var bulunanUrun = urunler.FirstOrDefault(urun => urun.Ad == "Peynir");
//if (bulunanUrun != null)
//{
//    Console.WriteLine("Bulundu :  " + bulunanUrun.Ad + " - " + bulunanUrun.Fiyat);
//}
//else
//{
//    Console.WriteLine("Bulunamadı");
//}

//var toplamStok = urunler.Sum(urun => urun.StokAdedi);
//Console.WriteLine("Toplam Stok: " + toplamStok);

//var markaGrupları = urunler.GroupBy(urun => urun.Marka);
//Console.WriteLine("Grup sayısı: " + markaGrupları.Count());
//foreach (var grup in markaGrupları)
//{
//    Console.WriteLine("Marka Adı: " + grup.Key);
//    foreach (Urun urun in grup)
//    {
//        Console.WriteLine(" - " + urun.Ad);
//    }
//}


//var adlar = urunler.Select(urun => urun.Ad);
//foreach (string ad in adlar)
//{
//    Console.WriteLine("Ürün Adı: " + ad);
//}
