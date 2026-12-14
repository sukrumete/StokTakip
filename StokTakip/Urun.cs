using System;
using System.Collections.Generic;
using System.Text;

namespace StokTakip
{
    public class Urun
    {
        public string Ad { get; set; }

        public string Marka { get; set; }

        public decimal Fiyat { get; set; }

        public int StokAdedi { get; set; }

        public int Id { get; set; }

        public int KategoriId { get; set; }

        public Kategori Kategori { get; set; } 

    }
}
