using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using CourseHub.Models.StudentCourses;

namespace CourseHub.Models.Courses
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(75)]
        [Required]
        public string Name { get; set; }

        [MaxLength(200)]
        [Required]
        public string Description { get; set; }

        [Required]
        public CourseCategory Category { get; set; }

        [Required]
        public CourseLevel Level { get; set; }

        [Required]
        [Range(0, 10000)]
        public decimal Price { get; set; }

        [Range(1, 5)]
        public decimal Rating { get; set; }

        public DateTime CreatedAt { get; set; }

        public string ImageName { get; set; }

        public virtual ICollection<StudentCourse> StudentCourses { get; set; }
    }
}