namespace MenaxhimMarketi.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ShtoKlientet : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Klients",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EmriPlote = c.String(nullable: false, maxLength: 120),
                        Telefoni = c.String(maxLength: 30),
                        Email = c.String(maxLength: 120),
                        Adresa = c.String(maxLength: 250),
                        Aktiv = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Klients");
        }
    }
}
