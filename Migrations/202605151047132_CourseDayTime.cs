namespace CourseHub.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CourseDayTime : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Courses", "LectureWeekDay", c => c.Int(nullable: false));
            AddColumn("dbo.Courses", "LectureStartMinutes", c => c.Int(nullable: false));
            AddColumn("dbo.Courses", "LectureDurationMinutes", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Courses", "LectureDurationMinutes");
            DropColumn("dbo.Courses", "LectureStartMinutes");
            DropColumn("dbo.Courses", "LectureWeekDay");
        }
    }
}
