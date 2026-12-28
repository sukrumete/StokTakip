using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace StokTakip
{
    public class StokDbContext : DbContext
    {
        public DbSet<Urun> Urunler { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost;Database=StokTakipDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        public DbSet<Kategori> Kategoriler { get; set; }
    }


}
