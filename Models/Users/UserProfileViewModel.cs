using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CourseHub.Models.Courses;

namespace CourseHub.Models.Users
{
    public class UserProfileViewModel
    {
        public int Id { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        [Display(Name = "Joined At")]
        public DateTime SignupDate { get; set; }

        public List<Course> StudentCourses { get; set; }

        public List<Course> InstructorCourses { get; set; }
    }
}