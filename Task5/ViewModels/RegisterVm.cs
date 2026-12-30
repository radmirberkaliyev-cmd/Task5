using System.ComponentModel.DataAnnotations;

namespace Task5.ViewModels;

public class RegisterVm
{
    [EmailAddress]
    public required string Email { get; set; }

    public required string Name { get; set; }

    public required string Password { get; set; }

    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public required string ConfirmPassword { get; set; }

}