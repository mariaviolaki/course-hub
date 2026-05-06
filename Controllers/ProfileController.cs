using System.Linq;
using System.Web;
using System.Web.Mvc;
using CourseHub.Data;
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

            User student = db.Users.Include("StudentCourses.Course").FirstOrDefault(s => s.Id == (int)sessionUserId);
            if (student == null) return RedirectToAction("NotFound", "Error");

            UserProfileViewModel studentProfile = new UserProfileViewModel();
            studentProfile.Id = student.Id;
            studentProfile.FirstName = student.FirstName;
            studentProfile.LastName = student.LastName;
            studentProfile.Email = student.Email;
            studentProfile.Username = student.Username;
            studentProfile.SignupDate = student.SignupDate;
            studentProfile.StudentCourses = student.StudentCourses.Select(sc => sc.Course).ToList();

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
    }
}
