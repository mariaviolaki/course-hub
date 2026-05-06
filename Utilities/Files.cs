using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace CourseHub.Utilities
{
    public static class Files
    {
        public static bool IsValidImage(HttpPostedFileBase imageFile, out string errorText)
        {
            string extension = Path.GetExtension(imageFile.FileName).ToLower();
            if (extension != ".png" && extension != ".jpg" && extension != ".jpeg")
            {
                errorText = "Only JPG and PNG images are allowed.";
                return false;
            }

            if (!imageFile.ContentType.StartsWith("image/"))
            {
                errorText = "Invalid image type.";
                return false;
            }

            if (imageFile.ContentLength > 2 * 1024 * 1024)
            {
                errorText = "File must be under 2MB.";
                return false;
            }

            try
            {
                using (System.Drawing.Image image = System.Drawing.Image.FromStream(imageFile.InputStream)) { }
                imageFile.InputStream.Position = 0;
            }
            catch
            {
                errorText = "Invalid image type.";
                return false;
            }

            errorText = null;
            return true;
        }

        public static string SaveUploadedImage(HttpPostedFileBase imageFile, string directoryPath, HttpServerUtilityBase server)
        {
            string imageName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName).ToLower();
            string webPath = directoryPath + imageName;
            string filesystemPath = server.MapPath(webPath);

            imageFile.SaveAs(filesystemPath);
            return imageName;
        }

        public static void DeleteImage(string webPath, HttpServerUtilityBase server)
        {
            if (string.IsNullOrWhiteSpace(webPath)) return;

            string filesystemPath = server.MapPath(webPath);
            if (File.Exists(filesystemPath))
                File.Delete(filesystemPath);
        }
    }
}