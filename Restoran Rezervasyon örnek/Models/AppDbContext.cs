using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace Restoran_Rezervasyon_örnek.Models
{
    public class AppDbContext : DbContext
    {
   
        public AppDbContext() : base("name=RestoranDb")
        {
        }

        public DbSet<Masa> Masalar { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Menu> Menuler { get; set; }
        public DbSet<Rezervasyon> Rezervasyonlar { get; set; }
        public DbSet<Siparis> Siparisler { get; set; }
        public DbSet<SiparisDetay> SiparisDetaylari { get; set; }

        // EF6'nın İngilizce çoğul eki (Masas, Kullanicis gibi) takmasını engeller
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
        }
    }
}