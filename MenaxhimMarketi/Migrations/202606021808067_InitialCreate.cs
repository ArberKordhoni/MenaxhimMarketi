namespace MenaxhimMarketi.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Kategoris",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Emri = c.String(nullable: false, maxLength: 80),
                        Pershkrimi = c.String(maxLength: 250),
                        Aktiv = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Produkts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Emri = c.String(nullable: false, maxLength: 120),
                        Barkodi = c.String(maxLength: 50),
                        KategoriId = c.Int(nullable: false),
                        CmimiBlerjes = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CmimiShitjes = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SasiaNeStok = c.Int(nullable: false),
                        SasiaMinimale = c.Int(nullable: false),
                        Aktiv = c.Boolean(nullable: false),
                        DataKrijimit = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Kategoris", t => t.KategoriId, cascadeDelete: true)
                .Index(t => t.KategoriId);
            
            CreateTable(
                "dbo.Perdorues",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EmriPlote = c.String(nullable: false, maxLength: 80),
                        EmerPerdoruesi = c.String(nullable: false, maxLength: 50),
                        Fjalekalimi = c.String(nullable: false, maxLength: 100),
                        Roli = c.Int(nullable: false),
                        Aktiv = c.Boolean(nullable: false),
                        DataKrijimit = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Produkts", "KategoriId", "dbo.Kategoris");
            DropIndex("dbo.Produkts", new[] { "KategoriId" });
            DropTable("dbo.Perdorues");
            DropTable("dbo.Produkts");
            DropTable("dbo.Kategoris");
        }
    }
}
