using System;
using System.ComponentModel.DataAnnotations;

public static class ValidationExtensions
{
    public static ValidationResult? ValidatePastDate(this string? dateOfBirth)
    {
      

        if (!System.Text.RegularExpressions.Regex.IsMatch(dateOfBirth, @"^\d{4}-\d{2}-\d{2}$"))
        {
            return new ValidationResult("Date of birth must be in the format YYYY-MM-DD.");
        }
        if (DateTime.TryParse(dateOfBirth, out DateTime parsedDate))
        {
            if (parsedDate > DateTime.Now)
            {
                return new ValidationResult("Date of birth cannot be in the future.");
            }
            return ValidationResult.Success;
        }

        return new ValidationResult("Invalid date.");
    }
}
