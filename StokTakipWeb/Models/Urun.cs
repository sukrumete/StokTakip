using System;
using System.Collections.Generic;
using System.Text;

namespace StokTakip 
{
    public class Urun : BaseEntity
    {

        public string Marka { get; set; }

        public decimal Fiyat { get; set; }

        public int StokAdedi { get; set; }

        public int KategoriId { get; set; }

        public Kategori Kategori { get; set; } 

    }
}
