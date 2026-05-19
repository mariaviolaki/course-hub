using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CourseHub.Utilities
{
    public static class Constants
    {
        public static string ImagePathRoot = "/Content/Images/";
        public static string ImagePathUsers = ImagePathRoot + "Students/";
        public static string ImagePathCourses = ImagePathRoot + "Courses/";
        public static string ImagePathIcons = ImagePathRoot + "Icons/";

        public const int MaxMinutesInDay = 24 * 60 - 1;
        public const int MinLectureDurationMinutes = 30;
        public const int MaxLectureDurationMinutes = 6 * 60 - 1;
    }
}