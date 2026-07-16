namespace MenaxhimMarketi.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ShtoFaturatEBlerjes : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ArtikullFatureBlerjes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FatureBlerjeId = c.Int(nullable: false),
                        ProduktId = c.Int(nullable: false),
                        Sasia = c.Int(nullable: false),
                        CmimiBlerjesNjesi = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Totali = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.FatureBlerjes", t => t.FatureBlerjeId, cascadeDelete: true)
                .ForeignKey("dbo.Produkts", t => t.ProduktId, cascadeDelete: true)
                .Index(t => t.FatureBlerjeId)
                .Index(t => t.ProduktId);
            
            CreateTable(
                "dbo.FatureBlerjes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NumriFatures = c.String(),
                        DataBlerjes = c.DateTime(nullable: false),
                        FurnitorId = c.Int(nullable: false),
                        PerdoruesId = c.Int(nullable: false),
                        Totali = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Furnitors", t => t.FurnitorId, cascadeDelete: true)
                .ForeignKey("dbo.Perdorues", t => t.PerdoruesId, cascadeDelete: true)
                .Index(t => t.FurnitorId)
                .Index(t => t.PerdoruesId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ArtikullFatureBlerjes", "ProduktId", "dbo.Produkts");
            DropForeignKey("dbo.FatureBlerjes", "PerdoruesId", "dbo.Perdorues");
            DropForeignKey("dbo.FatureBlerjes", "FurnitorId", "dbo.Furnitors");
            DropForeignKey("dbo.ArtikullFatureBlerjes", "FatureBlerjeId", "dbo.FatureBlerjes");
            DropIndex("dbo.FatureBlerjes", new[] { "PerdoruesId" });
            DropIndex("dbo.FatureBlerjes", new[] { "FurnitorId" });
            DropIndex("dbo.ArtikullFatureBlerjes", new[] { "ProduktId" });
            DropIndex("dbo.ArtikullFatureBlerjes", new[] { "FatureBlerjeId" });
            DropTable("dbo.FatureBlerjes");
            DropTable("dbo.ArtikullFatureBlerjes");
        }
    }
}
