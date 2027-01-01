using System.ComponentModel.DataAnnotations;

namespace CommBank.Models;

interface ILoginInput
{
    string Email { get; set; }
    string Password { get; set; }
}

public class LoginInput : ILoginInput
{
    public LoginInput(string email, string password)
    {
        Email = email;
        Password = password;
    }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; }
}