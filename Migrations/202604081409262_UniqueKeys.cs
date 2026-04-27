namespace CourseHub.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UniqueKeys : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Students", "Email", unique: true);
            CreateIndex("dbo.Students", "Username", unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Students", new[] { "Username" });
            DropIndex("dbo.Students", new[] { "Email" });
        }
    }
}
