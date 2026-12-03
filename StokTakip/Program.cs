using StokTakip;

List<Urun> urunler = new List<Urun>();
Urun sut = new Urun();
sut.Ad = "Süt";
sut.Marka = "Sütko";
sut.Fiyat = 40.5m;
sut.StokAdedi = 100;
urunler.Add(sut);


Urun ekmek = new Urun();
ekmek.Ad = "Ekmek";
ekmek.Marka = "Ekmeko";
ekmek.Fiyat = 15.5m;
ekmek.StokAdedi = 200;
urunler.Add(ekmek);


Urun peynir = new Urun();
peynir.Ad = "Peynir";
peynir.Marka = "Peynirko";
peynir.Fiyat = 50.5m;
peynir.StokAdedi = 50;
urunler.Add(peynir);

foreach (Urun urun in urunler)
{
    Console.WriteLine(urun.Ad + " - " + urun.Fiyat);
}
