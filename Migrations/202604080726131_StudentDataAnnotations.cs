namespace CourseHub.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class StudentDataAnnotations : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Students", "FirstName", c => c.String(nullable: false, maxLength: 25));
            AlterColumn("dbo.Students", "LastName", c => c.String(nullable: false, maxLength: 25));
            AlterColumn("dbo.Students", "Email", c => c.String(nullable: false, maxLength: 75));
            AlterColumn("dbo.Students", "Username", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.Students", "Password", c => c.String(nullable: false, maxLength: 75));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Students", "Password", c => c.String(nullable: false));
            AlterColumn("dbo.Students", "Username", c => c.String(nullable: false));
            AlterColumn("dbo.Students", "Email", c => c.String(nullable: false));
            AlterColumn("dbo.Students", "LastName", c => c.String(nullable: false));
            AlterColumn("dbo.Students", "FirstName", c => c.String(nullable: false));
        }
    }
}
