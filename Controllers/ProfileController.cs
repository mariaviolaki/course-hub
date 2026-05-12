using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CourseHub.Data;
using CourseHub.Models.Courses;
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
        public JsonResult GetStudent(int courseId, string query)
        {
            query = query.Trim().TrimStart('@');

            var userResponse = db.Users
                .Where(u => query == u.Username || query == u.Email)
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
    }
}
