using System;
using System.Collections.Generic;
using CourseHub.Models.Users;
using CourseHub.Utilities;

namespace CourseHub.Models.Courses
{
    public class CourseMainViewModel
    {
        public int CourseId { get; set; }
        public int InstructorId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string InstructorFirstName { get; set; }
        public string InstructorLastName { get; set; }
        public string StudentUsername { get; set; }
        public string ImageName { get; set; }
        public WeekDay LectureWeekDay { get; set; }
        public int LectureStartMinutes { get; set; }
        public int LectureDurationMinutes { get; set; }
        public int UserCount { get; set; } = 0;
        public List<UserPreviewViewModel> Students { get; set; }
    }
}