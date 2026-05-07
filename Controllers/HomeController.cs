using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CourseHub.Data;
using CourseHub.Models.Courses;
using CourseHub.Models.Users;
using CourseHub.Utilities;

namespace CourseHub.Controllers
{
    public class HomeController : Controller
    {
        CourseHubContext db = new CourseHubContext();

        public ActionResult Home()
        {
            List<CoursePreviewSmallViewModel> courses = db.Courses
                .Select(c => new CoursePreviewSmallViewModel() { Name = c.Name, Level = c.Level, ImageName = c.ImageName })
                .Where(c => c.ImageName != null && c.ImageName != "")
                .Take(5)
                .ToList();

            return View(courses);
        }

        public ActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Signup(UserSignupViewModel studentSignup)
        {
            if (!ModelState.IsValid) return View(studentSignup);

            bool emailExists = db.Users.Any(s => s.Email == studentSignup.Email);
            if (emailExists)
                ModelState.AddModelError("Email", "This email is already registered.");

            bool usernameExists = db.Users.Any(s => s.Username == studentSignup.Username);
            if (usernameExists)
                ModelState.AddModelError("Username", "This username is already taken.");

            if (!Utilities.Security.IsValidPassword(studentSignup.Password, out string errorText))
                ModelState.AddModelError("Password", errorText);

            if (!ModelState.IsValid) return View(studentSignup);

            User student = new User()
            {
                FirstName = studentSignup.FirstName,
                LastName = studentSignup.LastName,
                Email = studentSignup.Email,
                Username = studentSignup.Username,
                Password = Utilities.Security.HashPassword(studentSignup.Password),
                SignupDate = DateTime.UtcNow
            };

            db.Users.Add(student);
            db.SaveChanges();

            Session["UserId"] = student.Id;
            Session["Username"] = student.Username;
            Session["ProfileImage"] = student.ProfileImageName;

            return this.RedirectToLowerRoute("ProfileMain");
        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(UserLoginViewModel studentLogin)
        {
            if (!ModelState.IsValid) return View(studentLogin);

            string hashedPassword = Utilities.Security.HashPassword(studentLogin.Password);

            User student = db.Users.FirstOrDefault(s => s.Username == studentLogin.Username && s.Password == hashedPassword);
            if (student == null) return View(studentLogin);

            Session["UserId"] = student.Id;
            Session["Username"] = student.Username;
            Session["ProfileImage"] = student.ProfileImageName;

            return this.RedirectToLowerRoute("ProfileMain");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return this.RedirectToLowerRoute("HomeMain");
        }
    }
}