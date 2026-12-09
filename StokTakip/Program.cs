
using StokTakip;

StokDbContext db = new StokDbContext();

List<Urun> urunler = new List<Urun>();
try
{
    urunler = db.Urunler.ToList();
}
catch
{
    Console.WriteLine("Veritabanı bağlantısı kurulamadı. Lütfen bağlantınızı kontrol edin.");
    return;
}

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
while (secim != "6")
{
    Console.WriteLine("Lütfen Seçiniz: 1-) Ürünleri Listele, 2-) Ürün Ara, 3-) Stok Güncelle 4-) Ürün Ekle 5-) Ürün Silme 6-) Çıkış");
    secim = Console.ReadLine();
    if (secim == "1")
    {
        UrunleriListele();
    }

    else if (secim == "2")
    {
        Console.WriteLine("Aranacak Ürün Adı:");
        string aranacakUrun = Console.ReadLine();
        UrunleriAra(aranacakUrun);

    }

    else if (secim == "3")
    {
        Console.WriteLine("Stok Güncellenecek Ürün Adı:");
        string guncellenecekUrun = Console.ReadLine();
        var bulunanUrun = urunler.FirstOrDefault(urun => urun.Ad == guncellenecekUrun);
        int eskiStok = 0;

        try
        {
            if (bulunanUrun != null)
            {
                Console.WriteLine("Mevcut Stok Adedi: " + bulunanUrun.StokAdedi);
                Console.WriteLine("Yeni Stok Adedi:");
                string yeniStok = Console.ReadLine();
                if (int.TryParse(yeniStok, out int yeniStokAdedi))
                {
                    eskiStok = bulunanUrun.StokAdedi;
                    bulunanUrun.StokAdedi = yeniStokAdedi;
                    db.SaveChanges();
                    Console.WriteLine("Stok Güncellendi: " + bulunanUrun.Ad + " - " + bulunanUrun.StokAdedi);
                }
                else
                {
                    Console.WriteLine("Geçersiz stok adedi");
                }

            }

            else
            {
                Console.WriteLine("Bulunamadı");
            }
        }
        catch
        {
            bulunanUrun.StokAdedi = eskiStok;
            Console.WriteLine("Stok güncellenirken veritabanı hatası oluştu");
        }

    }

    else if (secim == "4")
    {
        Console.WriteLine("Yeni Ürün Adı:");
        string yeniUrunAd = Console.ReadLine();
        Console.WriteLine("Yeni Ürün Markası");
        string yeniUrunMarka = Console.ReadLine();
        Console.WriteLine("Yeni Ürün Fiyat");
        string yeniUrunFiyat = Console.ReadLine();
        bool fiyatGecerli = decimal.TryParse(yeniUrunFiyat, out decimal fiyatSayisi);
        Console.WriteLine("Yeni Ürün Stok");
        string yeniUrunStok = Console.ReadLine();
        bool stokGecerli = int.TryParse(yeniUrunStok, out int stokSayisi);
        try
        {
            if (fiyatGecerli && stokGecerli)
            {
                Urun yeniUrun = new Urun();
                yeniUrun.Ad = yeniUrunAd;
                yeniUrun.Marka = yeniUrunMarka;
                yeniUrun.Fiyat = fiyatSayisi;
                yeniUrun.StokAdedi = stokSayisi;
                db.Urunler.Add(yeniUrun);
                db.SaveChanges();
                urunler.Add(yeniUrun);
                Console.WriteLine("Yeni Ürün Eklendi: " + yeniUrun.Ad + " - " + yeniUrun.Fiyat + " - " + yeniUrun.StokAdedi);
            }
            else
            {
                Console.WriteLine("Geçersiz fiyat veya stok adedi");
            }
        }

        catch
        {
            Console.WriteLine("Ürün eklenirken veritabanı hatası oluştu");
        }
    }

    else if (secim == "5")
    {
        Console.WriteLine("Silenecek Ürün Adı:");
        string silinecekUrun = Console.ReadLine();
        var bulunanUrun = urunler.FirstOrDefault(urun => urun.Ad == silinecekUrun);
        try
        {


            if (bulunanUrun != null)
            {
                db.Urunler.Remove(bulunanUrun);
                db.SaveChanges();
                urunler.Remove(bulunanUrun);
                Console.WriteLine("Ürün Silindi: " + bulunanUrun.Ad);
            }

            else
            {
                Console.WriteLine("Bulunamadı");
            }
        }
        catch
        {
            Console.WriteLine("Ürün silinirken veritabanı hatası oluştu");
        }

    }

    else if (secim == "6")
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

void UrunleriListele()
{
    foreach (Urun urun in urunler)
    {
        Console.WriteLine(urun.Ad + " - " + urun.Fiyat + " - " + urun.StokAdedi);
    }
}

    void UrunleriAra(string aranacakUrun)
    {
        var bulunanUrun = urunler.FirstOrDefault(urun => urun.Ad == aranacakUrun);
        if (bulunanUrun != null)
        {
            Console.WriteLine("Bulundu: " + bulunanUrun.Ad + " - " + bulunanUrun.Fiyat);
        }
        else
        {
            Console.WriteLine("Bulunamadı");
        }

    }

void StokGuncelle(string guncellenecekUrun)
{

}
