using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CourseHub.Models.Users
{
    public class UserPreviewViewModel
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ProfileImageName { get; set; }
    }
}
