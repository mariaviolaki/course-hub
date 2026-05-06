namespace CourseHub.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InstructorToggle : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Students", newName: "Users");
            AddColumn("dbo.Users", "IsInstructor", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Users", "IsInstructor");
            RenameTable(name: "dbo.Users", newName: "Students");
        }
    }
}
