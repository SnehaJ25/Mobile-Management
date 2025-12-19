namespace Mobile_Management.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class stockQ : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Stocks", "QuantityTotal", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Stocks", "QuantityTotal");
        }
    }
}
