namespace MenaxhimMarketi.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ShtoKostonNeFaturenEShitjes : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ArtikullFatureShitjes", "CmimiBlerjesNeMomentinEShitjes", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ArtikullFatureShitjes", "CmimiBlerjesNeMomentinEShitjes");
        }
    }
}
