using System.ComponentModel.DataAnnotations;

namespace CourseHub.Models.Users
{
    public class UserEditViewModel
    {
        private string email;

        public string Username { get; set; }

        [Required][EmailAddress][MaxLength(75)]
        public string Email { set => email = value?.Trim().ToLower(); get => email; }

        [Required][MaxLength(25)][Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required][MaxLength(25)][Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        public string ProfileImageName { get; set; }
    }
}