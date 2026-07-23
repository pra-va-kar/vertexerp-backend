using System.ComponentModel.DataAnnotations;

namespace VertexERP.Common.Extension
{
    public class EnumValueAttribute : ValidationAttribute
    {
        private readonly Type _enumType;

        public EnumValueAttribute(Type enumType)
        {
            if (!enumType.IsEnum)
            {
                throw new ArgumentException("The provided type is not an enum type.", nameof(enumType));
            }

            _enumType = enumType;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return new ValidationResult($"{_enumType.Name} is required.");
            }
            if (Enum.IsDefined(_enumType, value))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult($"Value '{value}' is not a valid {_enumType.Name}.");
        }
    }
}
