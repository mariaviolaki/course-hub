using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using CourseHub.Utilities;

namespace CourseHub.Models.Courses
{
    public class NewCourseViewModel
    {
        private string name;
        private string description;

        [Required]
        public string Name { get => name; set => name = value?.Trim(); }

        [Required]
        public string Description { get => description; set => description = value?.Trim(); }

        [Required]
        public CourseCategory Category { get; set; }

        [Required]
        public CourseLevel Level { get; set; }

        [Required]
        public WeekDay LectureWeekDay { get; set; }

        [Required]
        public int LectureStartMinutes { get; set; }

        [Required]
        public int LectureDurationMinutes { get; set; }

        [Required]
        [Range(0, 200)]
        public decimal Price { get; set; }
    }
}
