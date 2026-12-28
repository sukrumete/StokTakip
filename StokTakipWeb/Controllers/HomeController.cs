using Microsoft.AspNetCore.Mvc;
using StokTakip;
using StokTakipWeb.Models;
using System.Diagnostics;
using StokTakipWeb.Services;

namespace StokTakipWeb.Controllers
{
    public class HomeController : Controller
    {
        private StokDbContext db;
        private UrunServisi servis;

        public HomeController(StokDbContext db, UrunServisi servis)
        {
            this.db = db;
            this.servis = servis;
        }

        // LİSTELE
        [HttpGet]
        public IActionResult Index()
        {
            List<Urun> urunler = servis.Listele();
            ViewData["Kategoriler"] = db.Kategoriler.ToList();
            return View(urunler);
        }

        // EKLE
        [HttpPost]
        public IActionResult Index(Urun urun)
        {
            if (!string.IsNullOrWhiteSpace(urun.Ad) && !string.IsNullOrWhiteSpace(urun.Marka)
                && urun.Fiyat > 0 && urun.StokAdedi >= 0)
            {
                servis.Ekle(urun);
                TempData["Mesaj"] = "Ürün eklendi: " + urun.Ad;
            }
            else
            {
                TempData["Mesaj"] = "Hatalı giriş, kaydedilmedi.";
            }
            return RedirectToAction("Index");
        }

        // GÜNCELLE
        [HttpPost]
        public IActionResult StokGuncelle(int id, int yeniStok)
        {
            Urun urun = servis.StokGuncelle(id, yeniStok);
            if (urun != null)
            {
                TempData["Mesaj"] = "Stok güncellendi: " + urun.Ad;
            }
            return RedirectToAction("Index");
        }

        // SİL
        [HttpPost]
        public IActionResult Sil(int id)
        {
            Urun urun = servis.Sil(id);
            if (urun != null)
            {
                TempData["Mesaj"] = "Ürün silindi: " + urun.Ad;
            }
            return RedirectToAction("Index");
        }

        public IActionResult Privacy() { return View(); }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}