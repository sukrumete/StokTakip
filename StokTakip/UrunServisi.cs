
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Text;

namespace StokTakip
{
    public class UrunServisi
    {
        private StokDbContext _db;
        private List<Urun> _urunler;
        private List<Kategori> _kategoriler;

        public UrunServisi(StokDbContext db, List<Urun> urunler, List<Kategori> kategoriler)
        {
            _db = db;
            _urunler = urunler;
            _kategoriler = kategoriler;
        }

        public void UrunleriListele()
        {
            foreach (Urun urun in _urunler)
            {
                Console.WriteLine(urun.Ad + " - " + urun.Fiyat + " - " + urun.StokAdedi + " - " + urun.Kategori.Ad);
            }
        }

        public void UrunleriAra(string aranacakUrun)
        {
            var bulunanUrun = _urunler.FirstOrDefault(urun => urun.Ad.Trim().ToLower().Contains(aranacakUrun.Trim().ToLower()));
            if (bulunanUrun != null)
            {
                Console.WriteLine("Bulundu: " + bulunanUrun.Ad + " - " + bulunanUrun.Fiyat);
            }
            else
            {
                Console.WriteLine("Bulunamadı");
            }

        }

        public void StokGuncelle(string guncellenecekUrun)
        {
            var bulunanUrun = _urunler.FirstOrDefault(urun => urun.Ad.Trim().ToLower() == guncellenecekUrun.Trim().ToLower());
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
                        _db.SaveChanges();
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

        public void UrunEkle(string yeniUrunAd, string yeniMarka, decimal yeniFiyat, int yeniStokAdedi, int yeniKategoriId)
        {
            if (string.IsNullOrWhiteSpace(yeniUrunAd))
            {
                Console.WriteLine("Ürün Adı Boş Olamaz");
                    return;
            }

            Urun yeniUrun = new Urun();
            try
            {
                bool urunVarMi = _urunler.Any(urun => urun.Ad.Trim().ToLower() == yeniUrunAd.Trim().ToLower());
                if (urunVarMi)
                {
                    Console.WriteLine("Bu İsimde Ürün Var.");
                    return;
                }
                yeniUrun.Ad = yeniUrunAd;
                yeniUrun.Marka = yeniMarka;
                yeniUrun.Fiyat = yeniFiyat;
                yeniUrun.StokAdedi = yeniStokAdedi;
                yeniUrun.KategoriId = yeniKategoriId;
                _db.Urunler.Add(yeniUrun);
                _db.SaveChanges();
                _urunler.Add(yeniUrun);
                Console.WriteLine("Yeni Ürün Eklendi: " + yeniUrun.Ad + " - " + yeniUrun.Fiyat + " - " + yeniUrun.StokAdedi);


            }

            catch
            {
                Console.WriteLine("Ürün eklenirken veritabanı hatası oluştu");
                _db.Urunler.Remove(yeniUrun);
                

            }
        }

        public void UrunSil(string silinecekUrun)
        {
            var bulunanUrun = _urunler.FirstOrDefault(urun => urun.Ad.Trim().ToLower() == silinecekUrun.Trim().ToLower());
            try
            {


                if (bulunanUrun != null)
                {
                    _db.Urunler.Remove(bulunanUrun);
                    _db.SaveChanges();
                    _urunler.Remove(bulunanUrun);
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
                _db.Entry(bulunanUrun).State = Microsoft.EntityFrameworkCore.EntityState.Unchanged;
            }
        }

        public void UrunOzeti()
        {
            Console.WriteLine("Ürün Özeti:");
            Console.WriteLine("Toplam Ürün Sayısı: " + _urunler.Count);
            Console.WriteLine("Stoğu 100 ve Altında Olan Ürün Sayısı: " + _urunler.Count(urun => urun.StokAdedi <= 100));

            var azStoklular = _urunler.Where(urun => urun.StokAdedi <= 100);
            Console.WriteLine("Az Stoklu Ürünler:");
            foreach (Urun urun in azStoklular)
            {
                Console.WriteLine(urun.Ad + " - " + urun.StokAdedi);
            }
        }

        public void KategoriOzeti()
        {
            Dictionary<string, int> kategoriSayilari = new Dictionary<string, int>();
            foreach (var urun in _urunler)
            {
                if (!kategoriSayilari.ContainsKey(urun.Kategori.Ad))
                {
                    kategoriSayilari[urun.Kategori.Ad] = 1;
                }
                else
                {
                    kategoriSayilari[urun.Kategori.Ad]++;
                }
            }
            foreach (var kategori in kategoriSayilari)
            {
                Console.WriteLine("Kategori: " + kategori.Key + " - Ürün Sayısı: " + kategori.Value);
            }
        }



        public void KategoriEkle(string kategoriAdi)
        {
            if (string.IsNullOrWhiteSpace(kategoriAdi))
            {
                Console.WriteLine("Kategori adı boş olamaz");
                return;
            }
            bool kategoriVarMi = _kategoriler.Any(kategori => kategori.Ad.Trim().ToLower() == kategoriAdi.Trim().ToLower());
            if (kategoriVarMi)
            {
                Console.WriteLine("Bu İsimde Kategori Mevcut");
                return;
            }
            Kategori yeniKategori = new Kategori();
            yeniKategori.Ad = kategoriAdi;
            try
            {


                _db.Kategoriler.Add(yeniKategori);
                _db.SaveChanges();
                _kategoriler.Add(yeniKategori);
                Console.WriteLine("Yeni Kategori Eklendi: " + yeniKategori.Ad);
            }
            catch
            {
                Console.WriteLine("Kategori eklenirken veritabanı hatası oluştu");
                _db.Kategoriler.Remove(yeniKategori);
            }
        }
    }
}
