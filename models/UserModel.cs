using System;
using System.ComponentModel.DataAnnotations;
using EventPlanner.Validation;

namespace EventPlanner.models;

public class UserModel
{
    [Required(ErrorMessage = "Name is required.")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
    [StrongPassword]
    public string Password { get; set; }
}
