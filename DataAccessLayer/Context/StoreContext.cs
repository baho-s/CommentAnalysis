using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Context
{
    public class StoreContext:DbContext //EF DbContex ten miras alındı.
    {
        // 1) EF'nin çalıştırırken DB oluşturmasını / tablo eklemesini kapatır
        static StoreContext()
        {
            Database.SetInitializer<StoreContext>(null);
        }

        //Veritabanındaki tablolar burada tanımlanır.
        //DbSet<Class Adı> ile tablolar tanımlandı.
        public DbSet<Store> Stores { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Comment> Comments { get; set; }

        // 2) Tablo isimlerini DB'deki isimlerle eşleştirir
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // İstersen bunu da ekleyebilirsin: çoğul tablo üretmesini kapatır
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // DB'de tabloların adı tekil ise:
            modelBuilder.Entity<Store>().ToTable("Store");
            modelBuilder.Entity<Product>().ToTable("Product");
            modelBuilder.Entity<Comment>().ToTable("Comment");

            base.OnModelCreating(modelBuilder);
        }
    }
}
