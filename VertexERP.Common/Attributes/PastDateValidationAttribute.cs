using System;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.Common.Attributes
{
    public class PastDateValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateOnly date)
            {
                if (date < DateOnly.FromDateTime(DateTime.Now))
                {
                    return new ValidationResult(ErrorMessage ?? "The date cannot be in the past.");
                }
            }

            return ValidationResult.Success;
        }
    }
}
