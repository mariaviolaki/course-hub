using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Web;
using System.Web.Mvc;
using CourseHub.Data;
using CourseHub.Models.Courses;
using CourseHub.Models.StudentCourses;
using CourseHub.Models.Users;
using CourseHub.Utilities;

namespace CourseHub.Controllers
{
    public class ProfileController : Controller
    {
        CourseHubContext db = new CourseHubContext();

        [ActionName("Profile")]
        public ActionResult ProfileMain()
        {
            object sessionUserId = Session["UserId"];
            if (sessionUserId == null) return RedirectToAction("Login", "Home");

            User user = db.Users
                .Include("StudentCourses.Course")
                .Include("CreatedCourses")
                .FirstOrDefault(s => s.Id == (int)sessionUserId);

            if (user == null) return RedirectToAction("NotFound", "Error");

            CourseListViewModel coursesViewModel = new CourseListViewModel();
            coursesViewModel.StudentCourses = user.StudentCourses
                .Select(sc => new CoursePreviewLargeViewModel()
                {
                    Id = sc.Course.Id,
                    Name = sc.Course.Name,
                    ImageName = sc.Course.ImageName,
                    Level = sc.Course.Level,
                    Price = sc.Course.Price,
                    CreatedAt = sc.Course.CreatedAt
                })
                .ToList();
            coursesViewModel.InstructorCourses = user.CreatedCourses
                .Select(c => new CoursePreviewLargeViewModel()
                {
                    Id = c.Id,
                    Name = c.Name,
                    ImageName = c.ImageName,
                    Level = c.Level,
                    Price = c.Price,
                    CreatedAt = c.CreatedAt
                })
                .ToList();

            UserProfileViewModel studentProfile = new UserProfileViewModel();
            studentProfile.Id = user.Id;
            studentProfile.FirstName = user.FirstName;
            studentProfile.LastName = user.LastName;
            studentProfile.Email = user.Email;
            studentProfile.Username = user.Username;
            studentProfile.SignupDate = user.SignupDate;
            studentProfile.Courses = coursesViewModel;

            return View(studentProfile);
        }

        public ActionResult Edit()
        {
            object sessionStudentId = Session["UserId"];
            if (sessionStudentId == null) return RedirectToAction("Login", "Home");

            int studentId = (int)sessionStudentId;
            User student = db.Users.Find(studentId);
            if (student == null) return RedirectToAction("NotFound", "Error");

            UserEditViewModel studentEdit = new UserEditViewModel();
            studentEdit.FirstName = student.FirstName;
            studentEdit.LastName = student.LastName;
            studentEdit.Email = student.Email;
            studentEdit.Username = student.Username;
            studentEdit.ProfileImageName = student.ProfileImageName;

            return View(studentEdit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UserEditViewModel studentEdit, HttpPostedFileBase UploadedImage)
        {
            if (!ModelState.IsValid) return View(studentEdit);

            object sessionStudentId = Session["UserId"];
            if (sessionStudentId == null) return RedirectToAction("Login", "Home");

            int studentId = (int)sessionStudentId;
            User student = db.Users.Find(studentId);
            if (student == null) return RedirectToAction("NotFound", "Error");

            student.FirstName = studentEdit.FirstName;
            student.LastName = studentEdit.LastName;
            student.Email = studentEdit.Email;

            if (UploadedImage != null && UploadedImage.ContentLength > 0)
            {
                if (!Utilities.Files.IsValidImage(UploadedImage, out string errorText))
                {
                    ModelState.AddModelError("", errorText);
                    return View(studentEdit);
                }

                string imageName = Utilities.Files.SaveUploadedImage(UploadedImage, Constants.ImagePathUsers, Server);
                string webPath = Constants.ImagePathUsers + imageName;

                if (student.ProfileImageName != null)
                    Utilities.Files.DeleteImage(Constants.ImagePathUsers + student.ProfileImageName, Server);

                student.ProfileImageName = imageName;
                Session["ProfileImage"] = imageName; 
            }

            db.SaveChanges();

            return this.RedirectToLowerRoute("ProfileMain");
        }

        [HttpGet]
        public JsonResult GetStudent(int courseId, int userId)
        {
            var userResponse = db.Users
                .Where(u => userId == u.Id)
                .Select(u =>
                new
                {
                    status = db.StudentCourses.Any(sc => sc.UserId == u.Id && sc.CourseId == courseId)
                        ? GetStudentStatus.AlreadyEnrolled
                        : GetStudentStatus.OK,
                    user = new UserPreviewViewModel()
                    {
                        Id = u.Id,
                        Username = u.Username,
                        Email = u.Email,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        ProfileImageName = u.ProfileImageName
                    }
                })
                .FirstOrDefault();

            if (userResponse == null)
                userResponse = new { status = GetStudentStatus.NotFound, user = (UserPreviewViewModel)null };

            return Json(userResponse, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetUserList(int pageIndex)
        {
            List<UserPreviewViewModel> users = db.Users
                .Select(u =>
                    new UserPreviewViewModel()
                    {
                        Id = u.Id,
                        Username = u.Username,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        ProfileImageName = u.ProfileImageName
                    })
                .OrderBy(u => u.LastName)
                .Skip(pageIndex * UserConstants.UsersPerPage)
                .Take(UserConstants.UsersPerPage)
                .ToList();

            return Json(users, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetFilteredUserList(string query, int pageIndex)
        {
            string[] args = query.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);

            IOrderedQueryable<UserPreviewViewModel> usersQuery = db.Users
                .Where(u => args.All(a => u.Username.Contains(a) || u.Email.Contains(a) || u.FirstName.Contains(a) || u.LastName.Contains(a)))
                .Select(u =>
                    new UserPreviewViewModel()
                    {
                        Id = u.Id,
                        Username = u.Username,
                        Email = u.Email,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        ProfileImageName = u.ProfileImageName
                    })
                .OrderBy(uvm => uvm.LastName);

            int count = usersQuery.Count();
            List<UserPreviewViewModel> users = usersQuery
                .Skip(pageIndex * UserConstants.UsersPerPage)
                .Take(UserConstants.UsersPerPage)
                .ToList();

            return Json(new { users, count }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult StudentTimetable()
        {
            int userId = Session["UserId"] == null ? 0 : (int)Session["UserId"];
            if (userId == 0) return MethodExtensions.RedirectToLowerAction(this, "Login", "Home");

            User user = db.Users.Include("StudentCourses.Course.Instructor").FirstOrDefault(u => u.Id == userId);
            ICollection<StudentCourse> studentCourses = user.StudentCourses;

            TimetableViewModel timetable = new TimetableViewModel();
            timetable.IsTeaching = false;
            timetable.EarliestHour = studentCourses.Min(c => c.Course.LectureStartMinutes) / 60;
            timetable.LatestHour = (studentCourses.Max(c => c.Course.LectureStartMinutes + c.Course.LectureDurationMinutes) - 1) / 60;
           
            timetable.Courses = studentCourses
                .Select(c => TimetableCourseViewModel.FromCourse(c.Course, c.Course.Instructor))
                .GroupBy(c => c.LectureDay)
                .ToDictionary(g => g.Key, g => g.OrderBy(c => c.LectureStartMinutes).ToList());

            return View("Timetable", timetable);
        }

        public ActionResult TeacherTimetable()
        {
            int userId = Session["UserId"] == null ? 0 : (int)Session["UserId"];
            if (userId == 0) return MethodExtensions.RedirectToLowerAction(this, "Login", "Home");

            User user = db.Users.Include("CreatedCourses").FirstOrDefault(u => u.Id == userId);
            ICollection<Course> studentCourses = user.CreatedCourses;

            TimetableViewModel timetable = new TimetableViewModel();
            timetable.IsTeaching = true;
            timetable.EarliestHour = studentCourses.Min(c => c.LectureStartMinutes) / 60;
            timetable.LatestHour = (studentCourses.Max(c => c.LectureStartMinutes + c.LectureDurationMinutes) - 1) / 60;


            timetable.Courses = user.CreatedCourses
                .Select(c => TimetableCourseViewModel.FromCourse(c, user))
                .GroupBy(c => c.LectureDay)
                .ToDictionary(g => g.Key, g => g.OrderBy(c => c.LectureStartMinutes).ToList());

            return View("Timetable", timetable);
        }
    }
}
