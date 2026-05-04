namespace CourseHub.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CourseRating : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Courses", "Rating", c => c.Decimal(nullable: false, precision: 2, scale: 1));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Courses", "Rating");
        }
    }
}
