using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CourseHub.Models.Courses;
using CourseHub.Models.Students;

namespace CourseHub.Models.StudentCourses
{
    public class StudentCourse
    {
        [Key, Column(Order = 0)] // gets overwritten by dbcontext onmodelcreating
        public int StudentId { get; set; }
        public Student Student { get; set; }

        [Key, Column(Order = 1)] // gets overwritten by dbcontext onmodelcreating
        public int CourseId { get; set; }
        public Course Course { get; set; }
    }
}