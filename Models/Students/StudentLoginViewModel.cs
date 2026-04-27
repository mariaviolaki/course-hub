using System.ComponentModel.DataAnnotations;
using System.Web.Helpers;

namespace CourseHub.Models.Students
{
    public class StudentLoginViewModel
    {
        private string username;

        [Required][MaxLength(75)]
        public string Username { set => username = value?.Trim().ToLower(); get => username; }

        [Required][DataType(DataType.Password)][MaxLength(75)]
        public string Password { get; set; }
    }
}