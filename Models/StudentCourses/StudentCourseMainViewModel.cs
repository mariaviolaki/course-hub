using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CourseHub.Models.StudentCourses
{
    public class StudentCourseMainViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseDescription { get; set; }

        public int StudentId { get; set; }
        public string StudentUsername { get; set; }
    }
}