using System;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.Common.Attributes
{
    public class DateGreaterThanAttribute : ValidationAttribute
    {
        private readonly string _comparisonProperty;

        public DateGreaterThanAttribute(string comparisonProperty)
        {
            _comparisonProperty = comparisonProperty;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var currentValue = (DateOnly?)value;

            var comparisonProperty = validationContext.ObjectType.GetProperty(_comparisonProperty);

            if (comparisonProperty == null)
            {
                return new ValidationResult($"Unknown property: {_comparisonProperty}");
            }

            var comparisonValue = (DateOnly?)comparisonProperty.GetValue(validationContext.ObjectInstance);

            if (comparisonValue.HasValue && currentValue.HasValue)
            {
                if (currentValue.Value < comparisonValue.Value)
                {
                    return new ValidationResult(ErrorMessage ?? $"The {validationContext.MemberName} must be greater than or equal to {_comparisonProperty}.");
                }
            }

            return ValidationResult.Success;
        }
    }
}
