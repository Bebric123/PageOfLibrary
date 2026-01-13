namespace WebApplication5.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.BookModels", "Available", c => c.Boolean(nullable: false));
            AlterColumn("dbo.BookModels", "Title", c => c.String(nullable: false));
            AlterColumn("dbo.BookModels", "Author", c => c.String(nullable: false));
            AlterColumn("dbo.UserModels", "FullName", c => c.String(nullable: false));
            AlterColumn("dbo.UserModels", "Phone", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.UserModels", "Phone", c => c.String());
            AlterColumn("dbo.UserModels", "FullName", c => c.String());
            AlterColumn("dbo.BookModels", "Author", c => c.String());
            AlterColumn("dbo.BookModels", "Title", c => c.String());
            DropColumn("dbo.BookModels", "Available");
        }
    }
}
