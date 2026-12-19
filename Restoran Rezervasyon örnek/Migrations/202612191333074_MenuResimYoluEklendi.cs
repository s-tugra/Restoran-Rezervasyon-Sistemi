namespace Restoran_Rezervasyon_örnek.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MenuResimYoluEklendi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Menu", "ResimYolu", c => c.String(maxLength: 255));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Menu", "ResimYolu");
        }
    }
}
