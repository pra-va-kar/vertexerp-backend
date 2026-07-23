using System;
using System.ComponentModel.DataAnnotations;

public class DateOfBirthAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        if(value != null)
        {
            var dateOfBirth = value as string;

            return dateOfBirth.ValidatePastDate();

        }
        return null;
       
    }
}
