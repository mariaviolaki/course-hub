using System;
using System.Diagnostics;
using System.Linq;
using System.Web.Mvc;
using CourseHub.Data;
using CourseHub.Models;
using CourseHub.Models.Students;

namespace CourseHub.Controllers
{
    public class HomeController : Controller
    {
        CourseHubContext db = new CourseHubContext();

        public ActionResult Main()
        {
            return View();
        }

        public ActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Signup(StudentSignupViewModel studentSignup)
        {
            if (!ModelState.IsValid) return View(studentSignup);

            bool emailExists = db.Students.Any(s => s.Email == studentSignup.Email);
            if (emailExists)
                ModelState.AddModelError("Email", "This email is already registered.");

            bool usernameExists = db.Students.Any(s => s.Username == studentSignup.Username);
            if (usernameExists)
                ModelState.AddModelError("Username", "This username is already taken.");

            if (!Utilities.Security.IsValidPassword(studentSignup.Password, out string errorText))
                ModelState.AddModelError("Password", errorText);

            if (!ModelState.IsValid) return View(studentSignup);

            Student student = new Student()
            {
                FirstName = studentSignup.FirstName,
                LastName = studentSignup.LastName,
                Email = studentSignup.Email,
                Username = studentSignup.Username,
                Password = Utilities.Security.HashPassword(studentSignup.Password),
                SignupDate = DateTime.UtcNow
            };

            db.Students.Add(student);
            db.SaveChanges();

            Session["StudentId"] = student.Id;
            Session["StudentUsername"] = student.Username;
            Session["StudentProfileImage"] = student.ProfileImageName;
            return RedirectToRoute("Profile");
        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(StudentLoginViewModel studentLogin)
        {
            if (!ModelState.IsValid) return View(studentLogin);

            string hashedPassword = Utilities.Security.HashPassword(studentLogin.Password);

            Student student = db.Students.FirstOrDefault(s => s.Username == studentLogin.Username && s.Password == hashedPassword);
            if (student == null) return View(studentLogin);

            Session["StudentId"] = student.Id;
            Session["StudentUsername"] = student.Username;
            Session["StudentProfileImage"] = student.ProfileImageName;
            return RedirectToRoute("ProfileMain");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToRoute("HomeMain");
        }
    }
}