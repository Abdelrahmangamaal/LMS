using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Helper
{
    public class AllowedImageAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var file = value as IFormFile;

            if (file == null)
                return new ValidationResult("Book cover image is required");

            string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
            string[] allowedTypes = { "image/jpeg", "image/png", "image/webp" };

            var ext = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(ext))
                return new ValidationResult("Only image files are allowed");

            if (!allowedTypes.Contains(file.ContentType))
                return new ValidationResult("Invalid image content");

            if (file.Length > 2 * 1024 * 1024)
                return new ValidationResult("Image size must not exceed 2MB");

            return ValidationResult.Success;
        }
    }
}
