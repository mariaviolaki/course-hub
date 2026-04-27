using System;

namespace CourseHub.Models.Courses
{
    public class CourseMainViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public CourseCategory Category { get; set; }
        public CourseLevel Level { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}