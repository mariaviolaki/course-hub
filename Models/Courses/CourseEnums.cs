using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CourseHub.Models.Courses
{
    public enum CourseCategory
    {
        None,
        [Display(Name = "Computer Science")]
        ComputerScience,
        [Display(Name = "English")]
        English
    }

    public enum CourseLevel
    {
        None,
        Beginner,
        Intermediate,
        Expert
    }
}