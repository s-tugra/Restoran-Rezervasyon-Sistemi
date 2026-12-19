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
            // 1. Kullanıcılar
            context.Kullanicilar.AddOrUpdate(
                k => k.KullaniciAdi,
                new Kullanici { AdSoyad = "Tuğra", KullaniciAdi = "tugra", Sifre = "1234", Rol = "Admin" },
                new Kullanici { AdSoyad = "Ahmet Yılmaz", KullaniciAdi = "ahmet", Sifre = "1234", Rol = "Kullanici" },
                new Kullanici { AdSoyad = "Zeynep Kaya", KullaniciAdi = "zeynep", Sifre = "1234", Rol = "Kullanici" },
                new Kullanici { AdSoyad = "Mehmet Demir", KullaniciAdi = "mehmet", Sifre = "1234", Rol = "Kullanici" },
                new Kullanici { AdSoyad = "Elif Çelik", KullaniciAdi = "elif", Sifre = "1234", Rol = "Kullanici" }
            );

            // 2. Masalar
            context.Masalar.AddOrUpdate(
                m => m.MasaNumarasi,
                new Masa { MasaNumarasi = 1, Kapasite = 2, Bolum = "İç Mekan", Durum = "Boş" },
                new Masa { MasaNumarasi = 2, Kapasite = 4, Bolum = "İç Mekan", Durum = "Dolu" },
                new Masa { MasaNumarasi = 3, Kapasite = 4, Bolum = "Bahçe", Durum = "Rezerve" },
                new Masa { MasaNumarasi = 4, Kapasite = 6, Bolum = "Bahçe", Durum = "Boş" },
                new Masa { MasaNumarasi = 5, Kapasite = 8, Bolum = "Teras", Durum = "Boş" }
            );

            // Eski kayıtlarda kalan Müsait veya Bakımda durumlarını Boş olarak güncelle
            foreach (var eskiMasa in context.Masalar.Where(m => m.Durum == "Müsait" || m.Durum == "Bakımda").ToList())
            {
                eskiMasa.Durum = "Boş";
            }

            // Eski seed'den kalan VIP masaları varsa temizle
            var vipMasalar = context.Masalar.Where(m => m.Bolum == "VIP").ToList();
            if (vipMasalar.Any())
            {
                var vipIds = vipMasalar.Select(m => m.Id).ToList();
                foreach (var r in context.Rezervasyonlar.Where(r => r.MasaId.HasValue && vipIds.Contains(r.MasaId.Value)))
                {
                    r.MasaId = null;
                }
                foreach (var s in context.Siparisler.Where(s => s.MasaId.HasValue && vipIds.Contains(s.MasaId.Value)))
                {
                    s.MasaId = null;
                }
                context.Masalar.RemoveRange(vipMasalar);
            }

            context.Menuler.AddOrUpdate(
                u => u.UrunAdi,
                new Menu { UrunAdi = "Mercimek Çorbası", Fiyat = 90m, Kategori = "Çorba", Aciklama = "Tereyağlı ve kıtır ekmekli süzme mercimek çorbası", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/mercimek-corbasi.jpg" },
                new Menu { UrunAdi = "Domates Çorbası", Fiyat = 95m, Kategori = "Çorba", Aciklama = "Rendelenmiş kaşar peyniri, kıtır ekmek ve taze limon eşliğinde kremalı domates çorbası", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/domates-corbasi.jpg" },
                new Menu { UrunAdi = "İşkembe Çorbası", Fiyat = 145m, Kategori = "Çorba", Aciklama = "Sarımsaklı sirke sosu, tereyağlı pul biber ve limon ile geleneksel işkembe çorbası", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/iskembe-corbasi.jpg" },
                new Menu { UrunAdi = "Yayla Çorbası", Fiyat = 90m, Kategori = "Çorba", Aciklama = "Tereyağında kızdırılmış kuru nane ve süzme yoğurtla hazırlanan geleneksel yayla çorbası", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/yayla-corbasi.jpg" },
                new Menu { UrunAdi = "Ezogelin Çorbası", Fiyat = 95m, Kategori = "Çorba", Aciklama = "Kırmızı mercimek, bulgur, tereyağlı nane ve pul biberle hazırlanan sıcacık ezogelin çorbası", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/ezogelin-corbasi.jpg" },
                new Menu { UrunAdi = "Fırın Makarna", Fiyat = 140m, Kategori = "Başlangıç", Aciklama = "Beşamel soslu ve üzeri kızarmış kaşar peynirli fırın makarna", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/firin-makarna.jpg" },
                new Menu { UrunAdi = "Sigara Böreği", Fiyat = 120m, Kategori = "Başlangıç", Aciklama = "Çıtır yufkada beyaz peynirli, yoğurt sos ve limon eşliğinde sigara böreği", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/sigara-boregi.jpg" },
                new Menu { UrunAdi = "Paçanga Böreği", Fiyat = 155m, Kategori = "Başlangıç", Aciklama = "Pastırma, kaşar peyniri, domates ve biberle hazırlanan çıtır paçanga böreği", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/pacanga-boregi.jpg" },
                new Menu { UrunAdi = "Humus", Fiyat = 110m, Kategori = "Başlangıç", Aciklama = "Zeytinyağı, sumak, kimyon ve sıcak pita ekmeği eşliğinde geleneksel humus", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/humus.jpg" },
                new Menu { UrunAdi = "Çiğ Köfte", Fiyat = 125m, Kategori = "Başlangıç", Aciklama = "Marul, limon, nar ekşisi, turşu biber ve taze lavaş eşliğinde el yoğurması çiğ köfte", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/cig-kofte.jpg" },
                new Menu { UrunAdi = "Kaşarlı Mantar Güveç", Fiyat = 145m, Kategori = "Başlangıç", Aciklama = "Tereyağlı güveçte üzeri nar gibi kızarmış erimiş kaşar peynirli taze mantar", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/kasarli-mantar.jpg" },
                new Menu { UrunAdi = "İçli Köfte", Fiyat = 150m, Kategori = "Başlangıç", Aciklama = "İnce bulgur dış harcı, cevizli kıyma dolgusu, limon ve turşu biber eşliğinde kızarmış içli köfte", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/icli-kofte.jpg" },
                new Menu { UrunAdi = "Tavuklu Sezar Salata", Fiyat = 185m, Kategori = "Başlangıç", Aciklama = "Izgara tavuk dilimleri, marul, kruton ekmek, parmesan peyniri ve özel Sezar sosu ile", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/sezar-salata.jpg" },
                new Menu { UrunAdi = "Çoban Salata", Fiyat = 95m, Kategori = "Başlangıç", Aciklama = "Taze domates, salatalık, yeşil biber, kırmızı soğan, maydanoz, zeytinyağı ve limon sosu ile", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/coban-salata.jpg" },
                new Menu { UrunAdi = "Adana Kebap", Fiyat = 320m, Kategori = "Ana yemek", Aciklama = "Zırh kıyması, közlenmiş biber, domates ve sumaklı soğan ile", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/adana-kebap.jpg" },
                new Menu { UrunAdi = "Izgara Tavuk Şiş", Fiyat = 260m, Kategori = "Ana yemek", Aciklama = "Özel marine edilmiş tavuk şiş, pilav ve mevsim salata ile", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/tavuk-sis.jpg" },
                new Menu { UrunAdi = "Izgara Tavuk Göğsü", Fiyat = 250m, Kategori = "Ana yemek", Aciklama = "Kekik ve ızgara limon eşliğinde özel marine edilmiş ızgara tavuk göğsü", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/izgara-tavuk.jpg" },
                new Menu { UrunAdi = "Izgara Köfte", Fiyat = 290m, Kategori = "Ana yemek", Aciklama = "Bulgur pilavı, közlenmiş biber, domates, sumaklı soğan ve lavaş ile ızgara köfte", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/izgara-kofte.jpg" },
                new Menu { UrunAdi = "Karışık Pide", Fiyat = 270m, Kategori = "Ana yemek", Aciklama = "Kıyma, sucuk, kaşar peyniri, domates ve biberle taş fırında pişirilmiş karışık pide", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/karisik-pide.jpg" },
                new Menu { UrunAdi = "Kuzu Pirzola", Fiyat = 460m, Kategori = "Ana yemek", Aciklama = "Köz ateşinde pişirilmiş kuzu pirzola, bulgur pilavı, közlenmiş biber, domates ve sumaklı soğan ile", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/kuzu-pirzola.jpg" },
                new Menu { UrunAdi = "Kaşarlı Pide", Fiyat = 230m, Kategori = "Ana yemek", Aciklama = "Taş fırında bol erimiş kaşar peyniri, tereyağı ve taze maydanoz ile hazırlanan çıtır pide", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/kasarli-pide.jpg" },
                new Menu { UrunAdi = "Çöp Şiş", Fiyat = 380m, Kategori = "Ana yemek", Aciklama = "Özel marine edilmiş kuzu çöp şiş, bulgur pilavı, lavaş, közlenmiş sebzeler ve sumaklı soğan ile", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/cop-sis.jpg" },
                new Menu { UrunAdi = "Beyti Sarma", Fiyat = 360m, Kategori = "Ana yemek", Aciklama = "Lavaş ekmeğine sarılı zırh kıyması kebap, özel domates sosu, tereyağı ve süzme yoğurt ile", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/beyti-sarma.jpg" },
                new Menu { UrunAdi = "Izgara Tavuk Kanat", Fiyat = 275m, Kategori = "Ana yemek", Aciklama = "Özel sosla marine edilmiş ızgara tavuk kanat, bulgur pilavı, lavaş ve közlenmiş biber ile", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/tavuk-kanat.jpg" },
                new Menu { UrunAdi = "Patlıcan Kebabı", Fiyat = 390m, Kategori = "Ana yemek", Aciklama = "Közde pişirilmiş patlıcan ve zırh kıyması köfte, lavaş, bulgur pilavı ve közlenmiş domates ile", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/patlican-kebabi.jpg" },
                new Menu { UrunAdi = "Ciğer Şiş", Fiyat = 340m, Kategori = "Ana yemek", Aciklama = "Köz ateşinde pişirilmiş taze kuzu ciğer şiş, bulgur pilavı, sumaklı soğan ve turşu biber ile", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/ciger-sis.jpg" },
                new Menu { UrunAdi = "Künefe", Fiyat = 180m, Kategori = "Tatlı", Aciklama = "Hatay peynirli, Antep fıstıklı sıcak künefe", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/kunefe.jpg" },
                new Menu { UrunAdi = "Fıstıklı Baklava", Fiyat = 190m, Kategori = "Tatlı", Aciklama = "İnce açılmış el yapımı yufka ve bol Antep fıstığıyla hazırlanan çıtır baklava", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/baklava.jpg" },
                new Menu { UrunAdi = "Fırın Sütlaç", Fiyat = 130m, Kategori = "Tatlı", Aciklama = "Güveçte üzeri nar gibi kızarmış, kavrulmuş fındık serpilmiş geleneksel fırın sütlaç", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/firin-sutlac.jpg" },
                new Menu { UrunAdi = "Fıstıklı Kadayıf", Fiyat = 185m, Kategori = "Tatlı", Aciklama = "Bol Antep fıstığı ve kaymak eşliğinde çıtır çıtır tel kadayıf", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/kadayif.jpg" },
                new Menu { UrunAdi = "Katmer", Fiyat = 210m, Kategori = "Tatlı", Aciklama = "İncecik açılmış hamur içinde kaymak ve bol Antep fıstığıyla sıcak Gaziantep katmeri", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/katmer.jpg" },
                new Menu { UrunAdi = "Şöbiyet", Fiyat = 200m, Kategori = "Tatlı", Aciklama = "Kaymak ve Antep fıstığı dolgulu, çıtır yufkalı geleneksel şöbiyet", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/sobiyet.jpg" },
                new Menu { UrunAdi = "Fıstık Sarma", Fiyat = 220m, Kategori = "Tatlı", Aciklama = "Bol öğütülmüş Antep fıstığıyla sarılmış incecik çıtır fıstık sarma", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/fistik-sarma.jpg" },
                new Menu { UrunAdi = "Yayık Ayran", Fiyat = 45m, Kategori = "İçecek", Aciklama = "Bol köpüklü ev yapımı yayık ayran", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/yayik-ayran.jpg" },
                new Menu { UrunAdi = "Şalgam Suyu", Fiyat = 40m, Kategori = "İçecek", Aciklama = "Acılı veya acısız Adana şalgamı", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/salgam-suyu.jpg" },
                new Menu { UrunAdi = "Taze Sıkılmış Portakal Suyu", Fiyat = 75m, Kategori = "İçecek", Aciklama = "Günlük taze sıkılmış, soğuk servis edilen portakal suyu", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/portakal-suyu.jpg" },
                new Menu { UrunAdi = "Türk Kahvesi", Fiyat = 65m, Kategori = "İçecek", Aciklama = "Közde pişirilmiş, bol köpüklü, su ve lokum eşliğinde Türk kahvesi", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/turk-kahvesi.jpg" },
                new Menu { UrunAdi = "Ev Yapımı Limonata", Fiyat = 70m, Kategori = "İçecek", Aciklama = "Taze limon ve nane yapraklarıyla hazırlanan serinletici ev yapımı limonata", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/limonata.jpg" },
                new Menu { UrunAdi = "Fanta", Fiyat = 55m, Kategori = "İçecek", Aciklama = "Buz ve taze portakal dilimiyle soğuk servis edilen portakallı gazoz", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/fanta.jpg" },
                new Menu { UrunAdi = "Soğuk Çay", Fiyat = 55m, Kategori = "İçecek", Aciklama = "Limon dilimi, taze nane ve buzla ferahlatıcı soğuk çay", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/soguk-cay.jpg" },
                new Menu { UrunAdi = "Gazoz", Fiyat = 55m, Kategori = "İçecek", Aciklama = "Limon ve misket limonu dilimleriyle buz gibi serinletici gazoz", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/gazoz.jpg" },
                new Menu { UrunAdi = "Su", Fiyat = 25m, Kategori = "İçecek", Aciklama = "Cam şişede soğuk servis edilen doğal kaynak suyu", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/su.jpg" },
                new Menu { UrunAdi = "Kola", Fiyat = 55m, Kategori = "İçecek", Aciklama = "Buz ve limon dilimi eşliğinde soğuk servis edilen kola", Durum = "Yayında", ResimYolu = "~/Content/Images/Menu/kola.jpg" }
            );

            foreach (var u in context.Menuler.ToList()) {
                if (u.Kategori == "Çorbalar" || (u.Kategori == "Başlangıç" && u.UrunAdi != null && u.UrunAdi.Contains("Çorba"))) {
                    u.Kategori = "Çorba";
                }
                else if (u.Kategori == "Ana Yemekler") {
                    u.Kategori = "Ana yemek";
                }
                else if (u.Kategori == "Tatlılar") {
                    u.Kategori = "Tatlı";
                }
                else if (u.Kategori == "İçecekler") {
                    u.Kategori = "İçecek";
                }
            }

            // İlişkili tablolar için önce üstteki kayıtların ID'lerini oluştur
            context.SaveChanges();

            // Gerçek ID'leri veritabanından çek (Foreign Key hatası almamak için)
            var ahmet = context.Kullanicilar.FirstOrDefault(k => k.KullaniciAdi == "ahmet");
            var zeynep = context.Kullanicilar.FirstOrDefault(k => k.KullaniciAdi == "zeynep");
            var masa2 = context.Masalar.FirstOrDefault(m => m.MasaNumarasi == 2);
            var masa3 = context.Masalar.FirstOrDefault(m => m.MasaNumarasi == 3);

            // 4. Örnek Rezervasyonlar (Tablo boşsa ekle)
            if (!context.Rezervasyonlar.Any() && ahmet != null && zeynep != null && masa2 != null && masa3 != null)
            {
                context.Rezervasyonlar.Add(new Rezervasyon
                {
                    AdSoyad = ahmet.AdSoyad,
                    Telefon = "0532 111 22 33",
                    Tarih = DateTime.Today.AddDays(1),
                    Saat = "19:30",
                    KisiSayisi = 4,
                    Not = "Bahçe tarafında sakin bir masa olsun.",
                    Durum = "Onaylandı",
                    KullaniciId = ahmet.Id,
                    MasaId = masa3.Id
                });

                context.Rezervasyonlar.Add(new Rezervasyon
                {
                    AdSoyad = zeynep.AdSoyad,
                    Telefon = "0542 444 55 66",
                    Tarih = DateTime.Today.AddDays(2),
                    Saat = "20:00",
                    KisiSayisi = 2,
                    Not = "Doğum günü kutlaması.",
                    Durum = "Beklemede",
                    KullaniciId = zeynep.Id,
                    MasaId = masa2.Id
                });

                context.SaveChanges();
            }

            // 5. Örnek Siparişler ve Sipariş Detayları (Tablo boşsa ekle)
            if (!context.Siparisler.Any() && ahmet != null && zeynep != null && masa2 != null)
            {
                var corba = context.Menuler.FirstOrDefault(m => m.UrunAdi == "Mercimek Çorbası");
                var kebap = context.Menuler.FirstOrDefault(m => m.UrunAdi == "Adana Kebap");
                var tavuk = context.Menuler.FirstOrDefault(m => m.UrunAdi == "Izgara Tavuk Şiş");
                var kunefe = context.Menuler.FirstOrDefault(m => m.UrunAdi == "Künefe");
                var ayran = context.Menuler.FirstOrDefault(m => m.UrunAdi == "Yayık Ayran");
                var salgam = context.Menuler.FirstOrDefault(m => m.UrunAdi == "Şalgam Suyu");

                if (corba != null && kebap != null && tavuk != null && kunefe != null && ayran != null && salgam != null)
                {
                    var siparis1 = new Siparis
                    {
                        SiparisTarihi = DateTime.Now.AddHours(-2),
                        ToplamTutar = 910m, // (2x320) + (2x45) + (1x180)
                        Durum = "Tamamlandı",
                        KullaniciId = ahmet.Id,
                        MasaId = masa2.Id
                    };

                    var siparis2 = new Siparis
                    {
                        SiparisTarihi = DateTime.Now.AddMinutes(-20),
                        ToplamTutar = 390m, // (1x90) + (1x260) + (1x40)
                        Durum = "Hazırlanıyor",
                        KullaniciId = zeynep.Id,
                        MasaId = null // Gel-al sipariş örneği
                    };

                    context.Siparisler.Add(siparis1);
                    context.Siparisler.Add(siparis2);
                    context.SaveChanges();

                    context.SiparisDetaylari.Add(new SiparisDetay { SiparisId = siparis1.Id, MenuId = kebap.Id, Adet = 2, BirimFiyat = kebap.Fiyat });
                    context.SiparisDetaylari.Add(new SiparisDetay { SiparisId = siparis1.Id, MenuId = ayran.Id, Adet = 2, BirimFiyat = ayran.Fiyat });
                    context.SiparisDetaylari.Add(new SiparisDetay { SiparisId = siparis1.Id, MenuId = kunefe.Id, Adet = 1, BirimFiyat = kunefe.Fiyat });

                    context.SiparisDetaylari.Add(new SiparisDetay { SiparisId = siparis2.Id, MenuId = corba.Id, Adet = 1, BirimFiyat = corba.Fiyat });
                    context.SiparisDetaylari.Add(new SiparisDetay { SiparisId = siparis2.Id, MenuId = tavuk.Id, Adet = 1, BirimFiyat = tavuk.Fiyat });
                    context.SiparisDetaylari.Add(new SiparisDetay { SiparisId = siparis2.Id, MenuId = salgam.Id, Adet = 1, BirimFiyat = salgam.Fiyat });

                    context.SaveChanges();
                }
            }
        }
    }
}