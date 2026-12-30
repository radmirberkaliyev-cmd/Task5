using System.ComponentModel.DataAnnotations;

namespace Task5.ViewModels;

public class LoginVm
{
    [Required]
    [EmailAddress]
    public required string Email { get; init; }
    
    [Required]
    [DataType(DataType.Password)]
    public required string Password { get; init; }

    public bool RememberMe { get; init; } = false;
}