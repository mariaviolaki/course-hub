using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CourseHub.Models.Users;
using CourseHub.Utilities;

namespace CourseHub.Models.Courses
{
    public class TimetableCourseViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public WeekDay LectureDay { get; set; }
        public int LectureStartMinutes { get; set; }
        public int LectureDurationMinutes { get; set; }
        public string InstructorFirstName { get; set; }
        public string InstructorLastName { get; set; }

        public int LectureEndMinutes => LectureStartMinutes + LectureDurationMinutes;

        public static TimetableCourseViewModel FromCourse(Course course, User instructor)
        {
            return new TimetableCourseViewModel()
            {
                CourseId = course.Id,
                CourseName = course.Name,
                InstructorFirstName = instructor.FirstName,
                InstructorLastName = instructor.LastName,
                LectureDay = course.LectureWeekDay,
                LectureStartMinutes = course.LectureStartMinutes,
                LectureDurationMinutes = course.LectureDurationMinutes
            };
        }
    }
}
