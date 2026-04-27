using System.ComponentModel.DataAnnotations;

namespace CourseHub.Models.Students
{
    public class StudentSignupViewModel
    {
        private string firstName;
        private string lastName;
        private string password;
        private string username;
        private string email;

        [Required][MaxLength(25)][Display(Name = "First Name")]
        public string FirstName { set => firstName = value?.Trim(); get => firstName; }

        [Required][MaxLength(25)][Display(Name = "Last Name")]
        public string LastName { set => lastName = value?.Trim(); get => lastName; }

        [Required][EmailAddress][MaxLength(75)]
        public string Email { set => email = value?.Trim().ToLower(); get => email; }

        [Required][MaxLength(50)]
        public string Username { set => username = value?.Trim().ToLower(); get => username; }

        [Required][DataType(DataType.Password)][MaxLength(75)]
        public string Password { set => password = value?.Trim(); get => password; }

        [Required][Display(Name = "Confirm Password")][DataType(DataType.Password)][Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }
    }
}