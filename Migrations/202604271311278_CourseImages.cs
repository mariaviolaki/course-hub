namespace CourseHub.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CourseImages : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Courses", "ImageName", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Courses", "ImageName");
        }
    }
}
