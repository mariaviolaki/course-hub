using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CourseHub.Models.StudentCourses;
using CourseHub.Models.Users;
using CourseHub.Utilities;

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

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public string ImageName { get; set; }

        [Required]
        public WeekDay LectureWeekDay { get; set; }

        [Required]
        public int LectureStartMinutes { get; set; }

        [Required]
        public int LectureDurationMinutes { get; set; }

        [Required]
        public int InstructorId { get; set; }
        public User Instructor { get; set; }

        public virtual ICollection<StudentCourse> StudentCourses { get; set; }
    }
}