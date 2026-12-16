using Microsoft.EntityFrameworkCore;
using StokTakip;

StokDbContext db = new StokDbContext();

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


UrunServisi urunServisi = new UrunServisi(db, urunler, kategoriler);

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
        urunServisi.KategoriEkle(yeniKategoriAd);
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
 

