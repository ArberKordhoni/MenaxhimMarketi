namespace MenaxhimMarketi.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ShtoFaturatEShitjes : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ArtikullFatureShitjes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FatureShitjeId = c.Int(nullable: false),
                        ProduktId = c.Int(nullable: false),
                        Sasia = c.Int(nullable: false),
                        CmimiNjesi = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Totali = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.FatureShitjes", t => t.FatureShitjeId, cascadeDelete: true)
                .ForeignKey("dbo.Produkts", t => t.ProduktId, cascadeDelete: true)
                .Index(t => t.FatureShitjeId)
                .Index(t => t.ProduktId);
            
            CreateTable(
                "dbo.FatureShitjes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NumriFatures = c.String(),
                        DataShitjes = c.DateTime(nullable: false),
                        OperatorId = c.Int(nullable: false),
                        KlientId = c.Int(),
                        Nentotali = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Zbritja = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Totali = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MenyraPageses = c.String(),
                        Operatori_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Klients", t => t.KlientId)
                .ForeignKey("dbo.Perdorues", t => t.Operatori_Id)
                .Index(t => t.KlientId)
                .Index(t => t.Operatori_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ArtikullFatureShitjes", "ProduktId", "dbo.Produkts");
            DropForeignKey("dbo.FatureShitjes", "Operatori_Id", "dbo.Perdorues");
            DropForeignKey("dbo.FatureShitjes", "KlientId", "dbo.Klients");
            DropForeignKey("dbo.ArtikullFatureShitjes", "FatureShitjeId", "dbo.FatureShitjes");
            DropIndex("dbo.FatureShitjes", new[] { "Operatori_Id" });
            DropIndex("dbo.FatureShitjes", new[] { "KlientId" });
            DropIndex("dbo.ArtikullFatureShitjes", new[] { "ProduktId" });
            DropIndex("dbo.ArtikullFatureShitjes", new[] { "FatureShitjeId" });
            DropTable("dbo.FatureShitjes");
            DropTable("dbo.ArtikullFatureShitjes");
        }
    }
}
