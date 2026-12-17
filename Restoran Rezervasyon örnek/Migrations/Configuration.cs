namespace Restoran_Rezervasyon_örnek.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using Restoran_Rezervasyon_örnek.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<Restoran_Rezervasyon_örnek.Models.AppDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(Restoran_Rezervasyon_örnek.Models.AppDbContext context)
        {
            context.Kullanicilar.AddOrUpdate(
                k => k.KullaniciAdi,
                new Kullanici
                {
                    AdSoyad = "Sofra Admin",
                    KullaniciAdi = "admin@sofra.com",
                    Sifre = "Sofra123!",
                    Rol = "Admin"
                },
                new Kullanici
                {
                    AdSoyad = "Ayşe Yılmaz",
                    KullaniciAdi = "ayse@sofra.com",
                    Sifre = "123456",
                    Rol = "Musteri"
                }
            );

            context.Masalar.AddOrUpdate(
                m => m.MasaNumarasi,
                new Masa { MasaNumarasi = 1, Kapasite = 2, Bolum = "Salon", Durum = "Boş" },
                new Masa { MasaNumarasi = 2, Kapasite = 4, Bolum = "Salon", Durum = "Rezerve" },
                new Masa { MasaNumarasi = 3, Kapasite = 4, Bolum = "Teras", Durum = "Dolu" },
                new Masa { MasaNumarasi = 4, Kapasite = 6, Bolum = "Teras", Durum = "Boş" },
                new Masa { MasaNumarasi = 5, Kapasite = 4, Bolum = "Bahçe", Durum = "Boş" },
                new Masa { MasaNumarasi = 6, Kapasite = 6, Bolum = "Bahçe", Durum = "Boş" }
            );

            context.Menuler.AddOrUpdate(
                u => u.UrunAdi,
                new Menu { UrunAdi = "Mercimek çorbası", Kategori = "Başlangıç", Fiyat = 95, Aciklama = "Günün çorbası, sıcak servis edilir.", Durum = "Yayında" },
                new Menu { UrunAdi = "Paçanga böreği", Kategori = "Başlangıç", Fiyat = 135, Aciklama = "Pastırma ve kaşarla hazırlanır.", Durum = "Yayında" },
                new Menu { UrunAdi = "Ev yapımı mantı", Kategori = "Ana yemek", Fiyat = 260, Aciklama = "Yoğurt ve tereyağlı sosla sunulur.", Durum = "Yayında" },
                new Menu { UrunAdi = "Izgara tavuk", Kategori = "Ana yemek", Fiyat = 320, Aciklama = "Mevsim garnitürü ve pilav ile sunulur.", Durum = "Yayında" },
                new Menu { UrunAdi = "Fırın makarna", Kategori = "Ana yemek", Fiyat = 245, Aciklama = "Fırında kaşarla kızartılarak hazırlanır.", Durum = "Yayında" },
                new Menu { UrunAdi = "Izgara köfte", Kategori = "Ana yemek", Fiyat = 295, Aciklama = "Pilav ve mevsim garnitürüyle sunulur.", Durum = "Yayında" },
                new Menu { UrunAdi = "Fırın sütlaç", Kategori = "Tatlı", Fiyat = 145, Aciklama = "Fırından yeni çıkmış, hafif bir tatlı.", Durum = "Yayında" },
                new Menu { UrunAdi = "Baklava", Kategori = "Tatlı", Fiyat = 180, Aciklama = "Fıstıklı, küçük porsiyon olarak servis edilir.", Durum = "Yayında" },
                new Menu { UrunAdi = "Ev yapımı limonata", Kategori = "İçecek", Fiyat = 75, Aciklama = "Taze limonlarla hazırlanır.", Durum = "Yayında" },
                new Menu { UrunAdi = "Ayran", Kategori = "İçecek", Fiyat = 45, Aciklama = "Soğuk servis edilir.", Durum = "Yayında" }
            );

            context.SaveChanges();
        }
    }
}
