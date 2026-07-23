using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.Common.Extension
{
    public class PdfValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            if (value is IFormFile file)
            {
                var ext = Path.GetExtension(file.FileName);

                string[] allowedExtensions = { ".pdf" };

                if (string.IsNullOrEmpty(ext) || !allowedExtensions.Contains(ext))
                {
                    return new ValidationResult($"{ext} files are not allowed.");
                }

                return ValidationResult.Success;
            }
            else
            {
                return new ValidationResult($"please provide file");
            }
        }
    }
}
