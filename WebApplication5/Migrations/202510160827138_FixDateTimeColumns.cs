namespace WebApplication5.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FixDateTimeColumns : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.LoanModels", "IssueDate", c => c.DateTime(nullable: false, precision: 7, storeType: "datetime2"));
            AlterColumn("dbo.LoanModels", "ReturnDate", c => c.DateTime(precision: 7, storeType: "datetime2"));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.LoanModels", "ReturnDate", c => c.DateTime(nullable: false));
            AlterColumn("dbo.LoanModels", "IssueDate", c => c.DateTime(nullable: false));
        }
    }
}
