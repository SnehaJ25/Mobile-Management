namespace Mobile_Management.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class kigh : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Customers", "Company", c => c.String(nullable: false));
            AddColumn("dbo.Customers", "ModelName", c => c.String(nullable: false));
            DropColumn("dbo.Customers", "ModelId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Customers", "ModelId", c => c.String(nullable: false));
            DropColumn("dbo.Customers", "ModelName");
            DropColumn("dbo.Customers", "Company");
        }
    }
}
