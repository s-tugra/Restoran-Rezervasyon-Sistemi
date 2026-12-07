namespace Restoran_Rezervasyon_örnek.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class IlkKurulum : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Kullanici",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AdSoyad = c.String(nullable: false, maxLength: 60),
                        KullaniciAdi = c.String(nullable: false, maxLength: 100),
                        Sifre = c.String(nullable: false, maxLength: 255),
                        Rol = c.String(nullable: false, maxLength: 20),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Masa",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MasaNumarasi = c.Int(nullable: false),
                        Kapasite = c.Int(nullable: false),
                        Bolum = c.String(nullable: false, maxLength: 30),
                        Durum = c.String(nullable: false, maxLength: 20),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Menu",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UrunAdi = c.String(nullable: false, maxLength: 100),
                        Fiyat = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Kategori = c.String(nullable: false, maxLength: 50),
                        Aciklama = c.String(maxLength: 500),
                        Durum = c.String(nullable: false, maxLength: 20),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Rezervasyon",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AdSoyad = c.String(nullable: false, maxLength: 60),
                        Telefon = c.String(nullable: false, maxLength: 20),
                        Tarih = c.DateTime(nullable: false),
                        Saat = c.String(nullable: false, maxLength: 10),
                        KisiSayisi = c.Int(nullable: false),
                        Not = c.String(maxLength: 300),
                        Durum = c.String(nullable: false, maxLength: 20),
                        KullaniciId = c.Int(),
                        MasaId = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Kullanici", t => t.KullaniciId)
                .ForeignKey("dbo.Masa", t => t.MasaId)
                .Index(t => t.KullaniciId)
                .Index(t => t.MasaId);
            
            CreateTable(
                "dbo.SiparisDetay",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SiparisId = c.Int(nullable: false),
                        MenuId = c.Int(nullable: false),
                        Adet = c.Int(nullable: false),
                        BirimFiyat = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Menu", t => t.MenuId, cascadeDelete: true)
                .ForeignKey("dbo.Siparis", t => t.SiparisId, cascadeDelete: true)
                .Index(t => t.SiparisId)
                .Index(t => t.MenuId);
            
            CreateTable(
                "dbo.Siparis",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SiparisTarihi = c.DateTime(nullable: false),
                        ToplamTutar = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Durum = c.String(nullable: false, maxLength: 30),
                        KullaniciId = c.Int(),
                        MasaId = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Kullanici", t => t.KullaniciId)
                .ForeignKey("dbo.Masa", t => t.MasaId)
                .Index(t => t.KullaniciId)
                .Index(t => t.MasaId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.SiparisDetay", "SiparisId", "dbo.Siparis");
            DropForeignKey("dbo.Siparis", "MasaId", "dbo.Masa");
            DropForeignKey("dbo.Siparis", "KullaniciId", "dbo.Kullanici");
            DropForeignKey("dbo.SiparisDetay", "MenuId", "dbo.Menu");
            DropForeignKey("dbo.Rezervasyon", "MasaId", "dbo.Masa");
            DropForeignKey("dbo.Rezervasyon", "KullaniciId", "dbo.Kullanici");
            DropIndex("dbo.Siparis", new[] { "MasaId" });
            DropIndex("dbo.Siparis", new[] { "KullaniciId" });
            DropIndex("dbo.SiparisDetay", new[] { "MenuId" });
            DropIndex("dbo.SiparisDetay", new[] { "SiparisId" });
            DropIndex("dbo.Rezervasyon", new[] { "MasaId" });
            DropIndex("dbo.Rezervasyon", new[] { "KullaniciId" });
            DropTable("dbo.Siparis");
            DropTable("dbo.SiparisDetay");
            DropTable("dbo.Rezervasyon");
            DropTable("dbo.Menu");
            DropTable("dbo.Masa");
            DropTable("dbo.Kullanici");
        }
    }
}
