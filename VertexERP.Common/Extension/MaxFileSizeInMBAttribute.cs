using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace VertexERP.Common.Extension
{
    public class MaxFileSizeInMBAttribute : ValidationAttribute
    {
        private readonly int _maxFileSizeInBytes;

        public MaxFileSizeInMBAttribute(int maxFileSizeInMegabytes)
        {
            _maxFileSizeInBytes = maxFileSizeInMegabytes * 1024 * 1024;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var file = value as IFormFile;

            if (file == null)
            {
                return ValidationResult.Success;
            }

            if (file.Length > _maxFileSizeInBytes)
            {
                var propertyName = validationContext.MemberName;
                var displayNameAttribute = validationContext.ObjectType.GetMember(propertyName)[0]
                    .GetCustomAttribute<DisplayAttribute>();

                var displayName = displayNameAttribute?.Name ?? propertyName;

                return new ValidationResult($"The file '{displayName}' size should not exceed {_maxFileSizeInBytes / (1024 * 1024)} MB.");
            }

            return ValidationResult.Success;
        }
    }
}
