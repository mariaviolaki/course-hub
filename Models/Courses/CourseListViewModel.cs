using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CourseHub.Models.Courses
{
    public class CourseListViewModel
    {
        public List<CoursePreviewLargeViewModel> StudentCourses { get; set; } = new List<CoursePreviewLargeViewModel>();
        public List<CoursePreviewLargeViewModel> InstructorCourses { get; set; } = new List<CoursePreviewLargeViewModel>();
    }
}
