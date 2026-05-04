using System.Linq;
using System.Web;
using System.Web.Mvc;
using CourseHub.Data;
using CourseHub.Models.Students;
using CourseHub.Utilities;

namespace CourseHub.Controllers
{
    public class ProfileController : Controller
    {
        CourseHubContext db = new CourseHubContext();

        [ActionName("Profile")]
        public ActionResult ProfileMain()
        {
            object sessionStudentId = Session["StudentId"];
            if (sessionStudentId == null) return RedirectToAction("Login", "Home");

            Student student = db.Students.Include("StudentCourses.Course").FirstOrDefault(s => s.Id == (int)sessionStudentId);
            if (student == null) return RedirectToAction("NotFound", "Error");

            StudentProfileViewModel studentProfile = new StudentProfileViewModel();
            studentProfile.Id = student.Id;
            studentProfile.FirstName = student.FirstName;
            studentProfile.LastName = student.LastName;
            studentProfile.Email = student.Email;
            studentProfile.Username = student.Username;
            studentProfile.SignupDate = student.SignupDate;
            studentProfile.Courses = student.StudentCourses.Select(sc => sc.Course).ToList();

            return View(studentProfile);
        }

        public ActionResult Edit()
        {
            object sessionStudentId = Session["StudentId"];
            if (sessionStudentId == null) return RedirectToAction("Login", "Home");

            int studentId = (int)sessionStudentId;
            Student student = db.Students.Find(studentId);
            if (student == null) return RedirectToAction("NotFound", "Error");

            StudentEditViewModel studentEdit = new StudentEditViewModel();
            studentEdit.FirstName = student.FirstName;
            studentEdit.LastName = student.LastName;
            studentEdit.Email = student.Email;
            studentEdit.Username = student.Username;
            studentEdit.ProfileImageName = student.ProfileImageName;

            return View(studentEdit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(StudentEditViewModel studentEdit, HttpPostedFileBase UploadedImage)
        {
            if (!ModelState.IsValid) return View(studentEdit);

            object sessionStudentId = Session["StudentId"];
            if (sessionStudentId == null) return RedirectToAction("Login", "Home");

            int studentId = (int)sessionStudentId;
            Student student = db.Students.Find(studentId);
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

                string imageName = Utilities.Files.SaveUploadedImage(UploadedImage, Server);
                string webPath = Constants.ImagePathStudents + imageName;

                if (student.ProfileImageName != null)
                    Utilities.Files.DeleteImage(Constants.ImagePathStudents + student.ProfileImageName, Server);

                student.ProfileImageName = imageName;
                Session["StudentProfileImage"] = imageName; 
            }

            db.SaveChanges();

            return this.RedirectToLowerRoute("ProfileMain");
        }
    }
}
