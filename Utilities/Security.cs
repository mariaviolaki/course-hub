using System;
using System.Text.RegularExpressions;

namespace CourseHub.Utilities
{
    public static class Security
    {
        private static readonly Regex passwordRegex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\p{L}\d]).+$");

        public static string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] passwordBytes = System.Text.Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = sha256.ComputeHash(passwordBytes);
                return Convert.ToBase64String(hashBytes);
            }
        }

        public static bool IsValidPassword(string password, out string errorText)
        {
            if (password.Length < 8)
            {
                errorText = "Passwords must contain at least 8 characters.";
                return false;
            }

            if (!passwordRegex.IsMatch(password))
            {
                errorText = "Must contain uppercase, lowercase, numbers, and symbols.";
                return false;
            }

            errorText = null;
            return true;
        }
    }
}