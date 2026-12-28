using StokTakip;

namespace StokTakipWeb.Services
{
    public class UrunServisi
    {
        private StokDbContext db;
        public UrunServisi(StokDbContext db)
        {
            this.db = db;
        }

        public List<Urun> Listele()
        {
            return db.Urunler.OrderBy(urun => urun.Ad).ToList();
        }

        public Urun Sil(int id)
        {
            Urun urun = db.Urunler.Find(id);
            if (urun != null)
            {
                db.Urunler.Remove(urun);
                db.SaveChanges();
            }
            return urun;
        }

        public Urun StokGuncelle(int id, int yeniStok)
        {
            Urun urun = db.Urunler.Find(id);
            if (urun != null)
            {
                urun.StokAdedi = yeniStok;
                db.SaveChanges();
            }
            return urun;
        }

        public void Ekle(Urun urun)
        {
            db.Urunler.Add(urun);
            db.SaveChanges();
        }

    }
}