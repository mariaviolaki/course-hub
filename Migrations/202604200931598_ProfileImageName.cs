namespace CourseHub.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProfileImageName : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Students", "ProfileImageName", c => c.String());
            DropColumn("dbo.Students", "ProfileImagePath");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Students", "ProfileImagePath", c => c.String());
            DropColumn("dbo.Students", "ProfileImageName");
        }
    }
}
