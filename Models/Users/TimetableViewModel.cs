using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CourseHub.Models.Courses;
using CourseHub.Utilities;

namespace CourseHub.Models.Users
{
    public class TimetableViewModel
    {
        public bool IsTeaching { get; set; }
        public int EarliestHour { get; set; }
        public int LatestHour { get; set; }
        public Dictionary<WeekDay, List<TimetableCourseViewModel>> Courses { get; set; }
    }
}