namespace MenaxhimMarketi.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ShtoFurnitoret : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Furnitors",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Emri = c.String(nullable: false, maxLength: 120),
                        Telefoni = c.String(maxLength: 30),
                        Email = c.String(maxLength: 120),
                        Nipt = c.String(maxLength: 50),
                        Adresa = c.String(maxLength: 250),
                        Aktiv = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Furnitors");
        }
    }
}
