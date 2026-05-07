using System;

namespace CourseHub.Models.Courses
{
    public class CoursePreviewLargeViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageName { get; set; }
        public CourseLevel Level { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
