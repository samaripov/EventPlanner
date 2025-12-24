using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace EventPlanner.models;

public class UserModel
{
    [Required(ErrorMessage = "Name is required.")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
    public required string Password { get; set; }

    public bool isValidPassword(string password) => VerifyPassword(password);
    private bool VerifyPassword(string password)
    {
        if (password.Length < 8 || password.Length > 20)
            return false;

        if (!Regex.IsMatch(password, @"[A-Z]")) // At least one uppercase letter
            return false;

        if (!Regex.IsMatch(password, @"[a-z]")) // At least one lowercase letter
            return false;

        if (!Regex.IsMatch(password, @"\d")) // At least one number
            return false;

        if (!Regex.IsMatch(password, @"[@$!%*?&]")) // At least one special character
            return false;

        return true;
    }
}
