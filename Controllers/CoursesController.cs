using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CourseHub.Data;
using CourseHub.Models.Courses;
using CourseHub.Models.StudentCourses;
using CourseHub.Models.Users;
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

            CourseListViewModel viewModel = new CourseListViewModel();
            viewModel.StudentCourses = db.Courses
                .Select(c => new CoursePreviewLargeViewModel()
                {
                    Id = c.Id,
                    Name = c.Name,
                    ImageName = c.ImageName,
                    Level = c.Level,
                    Price = c.Price,
                    CreatedAt = c.CreatedAt
                })
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            return View(viewModel);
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

            CourseListViewModel viewModel = new CourseListViewModel();
            viewModel.StudentCourses = query
                .Select(c => new CoursePreviewLargeViewModel()
                {
                    Id = c.Id,
                    Name = c.Name,
                    ImageName = c.ImageName,
                    Level = c.Level,
                    Price = c.Price,
                    CreatedAt = c.CreatedAt
                })
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            return PartialView("_CourseList", viewModel);
        }

        public ActionResult Course(int? id)
        {
            if (!id.HasValue) return MethodExtensions.RedirectToLowerAction(this, "Courses");

            int userId = Session["UserId"] == null ? 0 : (int)Session["UserId"];

            Course course = db.Courses.Include("Instructor").FirstOrDefault(c => c.Id == id);
            if (course == null) return RedirectToAction("NotFound", "Error");

            User student = null;
            if (userId != 0)
            {
                student = db.StudentCourses
                    .Where(sc => sc.CourseId == id && sc.UserId == userId)
                    .Select(sc => sc.User)
                    .FirstOrDefault();
            }

            CourseMainViewModel viewModel = new CourseMainViewModel();
            viewModel.CourseId = course.Id;
            viewModel.InstructorId = course.InstructorId;
            viewModel.Name = course.Name;
            viewModel.Description = course.Description;
            viewModel.ImageName = course.ImageName;
            viewModel.LectureWeekDay = course.LectureWeekDay;
            viewModel.LectureStartMinutes = course.LectureStartMinutes;
            viewModel.LectureDurationMinutes = course.LectureDurationMinutes;
            viewModel.InstructorFirstName = course.Instructor.FirstName;
            viewModel.InstructorLastName = course.Instructor.LastName;
            viewModel.StudentUsername = student?.Username;

            if (userId == course.InstructorId)
            {
                viewModel.UserCount = db.Users.Count();
                viewModel.Students = db.StudentCourses
                    .Where(sc => sc.CourseId == id)
                    .Select(sc =>
                        new UserPreviewViewModel()
                        {
                            Id = sc.User.Id,
                            Username = sc.User.Username,
                            FirstName = sc.User.FirstName,
                            LastName = sc.User.LastName,
                            ProfileImageName = sc.User.ProfileImageName
                        })
                    .ToList();
            }

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BuyCourse(int id)
        {
            object sessionUserId = Session["UserId"];
            if (sessionUserId == null) return RedirectToAction("Login", "Home");

            int studentId = (int)sessionUserId;
            bool isAlreadyEnrolled = db.StudentCourses.Any(sc => sc.CourseId == id && sc.UserId == studentId);

            if (!isAlreadyEnrolled)
            {
                db.StudentCourses.Add(new StudentCourse() { CourseId = id, UserId = studentId });
                db.SaveChanges();
            }

            return this.RedirectToLowerAction("Course", new { id });
        }

        public ActionResult NewCourse()
        {
            return View(new NewCourseViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewCourse(NewCourseViewModel newCourse, HttpPostedFileBase UploadedImage)
        {
            if (!ModelState.IsValid) return View(newCourse);

            int userId = Session["UserId"] == null ? 0 : (int)Session["UserId"];
            if (userId == 0) return MethodExtensions.RedirectToLowerAction(this, "Login", "Home");

            string name = newCourse.Name.Trim();
            if (name.Length < 1 || name.Length > 100)
            {
                ModelState.AddModelError("Name", "Name needs to be between 1 and 100 characters.");
                return View(newCourse);
            }

            string description = newCourse.Description.Trim();
            if (description.Length < 10 || description.Length > 200)
            {
                ModelState.AddModelError("Description", "Description needs to be between 10 and 200 characters.");
                return View(newCourse);
            }

            if (newCourse.LectureStartMinutes < 0 || newCourse.LectureStartMinutes > Constants.MaxMinutesInDay)
            {
                ModelState.AddModelError("LectureStartMinutes", "Please select a valid start time for new lectures.");
                return View(newCourse);
            }

            if (newCourse.LectureDurationMinutes < Constants.MinLectureDurationMinutes || newCourse.LectureDurationMinutes > Constants.MaxLectureDurationMinutes)
            {
                ModelState.AddModelError("LectureDurationMinutes", "Duration should be at least 30 minutes and less than 6 hours.");
                return View(newCourse);
            }

            if (UploadedImage == null || UploadedImage.ContentLength == 0)
            {
                ModelState.AddModelError("ImageName", "Please upload a valid course image.");
                return View(newCourse);
            }
            else if (!Utilities.Files.IsValidImage(UploadedImage, out string imageErrorText))
            {
                ModelState.AddModelError("ImageName", imageErrorText);
                return View(newCourse);
            }

            string imageName = Utilities.Files.SaveUploadedImage(UploadedImage, Constants.ImagePathCourses, Server);

            Course course = new Course();
            course.InstructorId = userId;
            course.Name = name;
            course.Description = description;
            course.Category = newCourse.Category;
            course.Level = newCourse.Level;
            course.Price = newCourse.Price;
            course.ImageName = imageName;
            course.CreatedAt = DateTime.Now;
            course.Rating = CourseConstants.DefaultRating;
			course.LectureWeekDay = newCourse.LectureWeekDay;
			course.LectureStartMinutes = newCourse.LectureStartMinutes;
			course.LectureDurationMinutes = newCourse.LectureDurationMinutes;

			db.Courses.Add(course);
            db.SaveChanges();

            return MethodExtensions.RedirectToLowerRoute(this, "ProfileMain");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EnrollStudent(int courseId, int studentId)
        {
            if (!db.StudentCourses.Any(sc => sc.CourseId == courseId && sc.UserId == studentId))
            {
                db.StudentCourses.Add(new StudentCourse() { CourseId = courseId, UserId = studentId });
                db.SaveChanges();
            }
           
            return MethodExtensions.RedirectToLowerAction(this, "Course", "Courses", new { id = courseId });
        }
    }
}
