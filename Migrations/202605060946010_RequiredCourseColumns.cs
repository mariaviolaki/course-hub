namespace CourseHub.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RequiredCourseColumns : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Courses", "ImageName", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Courses", "ImageName", c => c.String());
        }
    }
}
