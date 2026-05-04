using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CourseHub.Data;
using CourseHub.Models.Courses;
using CourseHub.Models.StudentCourses;
using CourseHub.Models.Students;
using CourseHub.Utilities;

namespace CourseHub.Controllers
{
    public class CoursesController : Controller
    {
        CourseHubContext db = new CourseHubContext();

        public ActionResult Courses()
        {
            //db.Courses.RemoveRange(db.Courses);
            //db.SaveChanges();

            //db.StudentCourses.RemoveRange(db.StudentCourses);
            //db.SaveChanges();

            List<Course> courseList = db.Courses.OrderByDescending(c => c.CreatedAt).ToList();
            ViewBag.MaxPrice = CourseConstants.MaxPrice;

            return View(courseList);
        }

        public ActionResult MainFiltered(string categories, string levels, decimal? maxPrice)
        {
            IQueryable<Course> query = db.Courses.AsQueryable();

            if (Utilities.General.GetEnumsFromUrl(categories, CourseCategory.None, out List<CourseCategory> categoryTypes))
                query = query.Where(c => categoryTypes.Contains(c.Category));

            if (Utilities.General.GetEnumsFromUrl(levels, CourseLevel.None, out List<CourseLevel> levelTypes))
                query = query.Where(c => levelTypes.Contains(c.Level));

            if (maxPrice.HasValue && maxPrice.Value < CourseConstants.MaxPrice)
                query = query.Where(c => c.Price <= maxPrice.Value);

            List<Course> filteredCourses = query.OrderByDescending(c => c.CreatedAt).ToList();
            ViewBag.MaxPrice = CourseConstants.MaxPrice;

            return PartialView("_CourseList", filteredCourses);
        }

        public ActionResult Course(int id)
        {
            object sessionStudentId = Session["StudentId"];

            Course course = db.Courses.Find(id);
            if (course == null) return RedirectToAction("NotFound", "Error");

            Student student = null;
            if (sessionStudentId != null)
            {
                student = db.StudentCourses
                    .Where(sc => sc.CourseId == id && sc.StudentId == (int)sessionStudentId)
                    .Select(sc => sc.Student)
                    .FirstOrDefault();
            }

            StudentCourseMainViewModel viewModel = new StudentCourseMainViewModel();
            viewModel.CourseId = course.Id;
            viewModel.CourseName = course.Name;
            viewModel.CourseDescription = course.Description;
            viewModel.StudentId = student?.Id ?? 0;
            viewModel.StudentUsername = student?.Username;
            
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BuyCourse(int id)
        {
            object sessionStudentId = Session["StudentId"];
            if (sessionStudentId == null) return RedirectToAction("Login", "Home");

            int studentId = (int)sessionStudentId;
            bool isAlreadyEnrolled = db.StudentCourses.Any(sc => sc.CourseId == id && sc.StudentId == studentId);

            if (!isAlreadyEnrolled)
            {
                db.StudentCourses.Add(new StudentCourse() { CourseId = id, StudentId = studentId });
                db.SaveChanges();
            }

            return this.RedirectToLowerAction("Course", new { id });
        }
    }
}
