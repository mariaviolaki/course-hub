using System;
using System.Data.Entity;
using CourseHub.Models.Courses;
using CourseHub.Models.StudentCourses;
using CourseHub.Models.Users;

namespace CourseHub.Data
{
    public class CourseHubContext : DbContext
    {
        public CourseHubContext() : base("CourseHubContext") { }

        public DbSet<User> Users { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }

        // Note that this will overwrite data annotations for keys in tables
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>().Property(c => c.Rating).HasPrecision(2, 1);

            /* Configure Many-to-Many relationship between instructors and courses */

            modelBuilder.Entity<Course>()
                .HasRequired(c => c.Instructor)
                .WithMany(u => u.CreatedCourses)
                .HasForeignKey(c => c.InstructorId)
                .WillCascadeOnDelete(false);

            /* Configure Many-to-Many relationship between students and courses */

            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new { sc.UserId, sc.CourseId });

            modelBuilder.Entity<StudentCourse>()
                .HasRequired(sc => sc.User)
                .WithMany(u => u.StudentCourses)
                .HasForeignKey(sc => sc.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<StudentCourse>()
                .HasRequired(sc => sc.Course)
                .WithMany(c => c.StudentCourses)
                .HasForeignKey(sc => sc.CourseId);

            base.OnModelCreating(modelBuilder);
        }
    }
}

