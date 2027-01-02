using System.ComponentModel.DataAnnotations;

namespace CommBank.Models;

public class UserUpdateRequest
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2)]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string? Email { get; set; }

    [StringLength(100, MinimumLength = 8)]
    public string? Password { get; set; }
}