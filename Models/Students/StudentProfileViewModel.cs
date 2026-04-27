using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using CourseHub.Models.Courses;

namespace CourseHub.Models.Students
{
    public class StudentProfileViewModel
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

        public List<Course> Courses { get; set; }
    }
}