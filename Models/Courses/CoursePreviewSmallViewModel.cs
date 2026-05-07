using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CourseHub.Models.Courses
{
    public class CoursePreviewSmallViewModel
    {
        public string Name { get; set; }
        public CourseLevel Level { get; set; }
        public decimal Rating { get; set; }
        public string ImageName { get; set; }
    }
}