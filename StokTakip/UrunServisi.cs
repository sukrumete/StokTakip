using System;
using System.Collections.Generic;
using System.Text;

namespace StokTakip
{
    public class UrunServisi
    {
        private StokDbContext _db;
        private List<Urun> _urunler;

        public UrunServisi(StokDbContext db, List<Urun> urunler)
        {
            _db = db;
            _urunler = urunler;
        }

        public void UrunleriListele()
        {
            foreach (Urun urun in _urunler)
            {
                Console.WriteLine(urun.Ad + " - " + urun.Fiyat + " - " + urun.StokAdedi);
            }
        }

        public void UrunleriAra(string aranacakUrun)
        {
            var bulunanUrun = _urunler.FirstOrDefault(urun => urun.Ad == aranacakUrun);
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
            var bulunanUrun = _urunler.FirstOrDefault(urun => urun.Ad == guncellenecekUrun);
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

        public void UrunEkle(string yeniUrunAd, string yeniMarka, decimal yeniFiyat, int yeniStokAdedi)
        {
            try
            {
                Urun yeniUrun = new Urun();
                yeniUrun.Ad = yeniUrunAd;
                yeniUrun.Marka = yeniMarka;
                yeniUrun.Fiyat = yeniFiyat;
                yeniUrun.StokAdedi = yeniStokAdedi;
                _db.Urunler.Add(yeniUrun);
                _db.SaveChanges();
                _urunler.Add(yeniUrun);
                Console.WriteLine("Yeni Ürün Eklendi: " + yeniUrun.Ad + " - " + yeniUrun.Fiyat + " - " + yeniUrun.StokAdedi);


            }

            catch
            {
                Console.WriteLine("Ürün eklenirken veritabanı hatası oluştu");
            }
        }

        public void UrunSil(string silinecekUrun)
        {
            var bulunanUrun = _urunler.FirstOrDefault(urun => urun.Ad == silinecekUrun);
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
            }
        }
    }
}
