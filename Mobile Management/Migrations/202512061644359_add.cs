namespace Mobile_Management.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AddMobiles",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Company = c.String(nullable: false),
                        ModelName = c.String(nullable: false),
                        Ram = c.String(nullable: false),
                        InternalStorage = c.String(nullable: false),
                        ExapandableMemory = c.String(nullable: false),
                        Display = c.String(nullable: false),
                        RearCamera = c.String(nullable: false),
                        FrontCamera = c.String(nullable: false),
                        SimType = c.String(nullable: false),
                        NetworkType = c.String(nullable: false),
                        Fingerprint = c.String(nullable: false),
                        Price = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.AddMobiles");
        }
    }
}
