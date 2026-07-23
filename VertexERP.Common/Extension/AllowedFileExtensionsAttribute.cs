using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace VertexERP.Common.Extension
{
    public class AllowedFileExtensionsAttribute : ValidationAttribute
    {
        private readonly string[] _extensions;

        public AllowedFileExtensionsAttribute(params string[] extensions)
        {
            _extensions = extensions;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var file = value as IFormFile;

            if (file == null)
            {
                return ValidationResult.Success;
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!_extensions.Contains(extension))
            {
                var propertyName = validationContext.MemberName;
                var displayNameAttribute = validationContext.ObjectType.GetMember(propertyName)[0]
                    .GetCustomAttribute<DisplayAttribute>();

                var displayName = displayNameAttribute?.Name ?? propertyName;

                return new ValidationResult($"The file '{displayName}' must have one of the following extensions: {string.Join(", ", _extensions)}.");
            }

            return ValidationResult.Success;
        }
    }
}
