using System;

using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace EventPlanner.Validation;
public class StrongPasswordAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var password = value as string;
        if (string.IsNullOrEmpty(password))
            return ValidationResult.Success; // Let [Required] handle empty

        if (password.Length < 8 || password.Length > 20)
            return new ValidationResult("Password must be 8-20 characters.");

        if (!Regex.IsMatch(password, @"[A-Z]"))
            return new ValidationResult("Password must contain an uppercase letter.");

        if (!Regex.IsMatch(password, @"[a-z]"))
            return new ValidationResult("Password must contain a lowercase letter.");

        if (!Regex.IsMatch(password, @"\d"))
            return new ValidationResult("Password must contain a number.");

        if (!Regex.IsMatch(password, @"[@$!%*?&]"))
            return new ValidationResult("Password must contain a special character (@$!%*?&).");

        return ValidationResult.Success;
    }
}