namespace CourseHub.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CourseInstructor : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.StudentCourses", "StudentId", "dbo.Users");
            RenameColumn(table: "dbo.StudentCourses", name: "StudentId", newName: "UserId");
            RenameIndex(table: "dbo.StudentCourses", name: "IX_StudentId", newName: "IX_UserId");
            AddColumn("dbo.Courses", "InstructorId", c => c.Int(nullable: false));
            CreateIndex("dbo.Courses", "InstructorId");
            AddForeignKey("dbo.Courses", "InstructorId", "dbo.Users", "Id");
            AddForeignKey("dbo.StudentCourses", "UserId", "dbo.Users", "Id");
            DropColumn("dbo.Users", "IsInstructor");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Users", "IsInstructor", c => c.Boolean(nullable: false));
            DropForeignKey("dbo.StudentCourses", "UserId", "dbo.Users");
            DropForeignKey("dbo.Courses", "InstructorId", "dbo.Users");
            DropIndex("dbo.Courses", new[] { "InstructorId" });
            DropColumn("dbo.Courses", "InstructorId");
            RenameIndex(table: "dbo.StudentCourses", name: "IX_UserId", newName: "IX_StudentId");
            RenameColumn(table: "dbo.StudentCourses", name: "UserId", newName: "StudentId");
            AddForeignKey("dbo.StudentCourses", "StudentId", "dbo.Users", "Id", cascadeDelete: true);
        }
    }
}
