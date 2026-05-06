using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CourseHub.Models.Courses;
using CourseHub.Models.StudentCourses;

namespace CourseHub.Models.Users
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required][MaxLength(25)]
        public string FirstName { get; set; }

        [Required][MaxLength(25)]
        public string LastName { get; set; }

        [Required][MaxLength(75)][Index(IsUnique = true)]
        public string Email { get; set; }

        [Required][MaxLength(50)][Index(IsUnique = true)]
        public string Username { get; set; }

        [Required][MaxLength(75)]
        public string Password { get; set; }

        public DateTime SignupDate { get; set; }

        public string ProfileImageName { get; set; }

        public virtual ICollection<StudentCourse> StudentCourses { get; set; }

        public virtual ICollection<Course> CreatedCourses { get; set; }
    }
}