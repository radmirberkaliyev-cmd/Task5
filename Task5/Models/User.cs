using Microsoft.AspNetCore.Identity;

namespace Task5.Models;

public sealed class User : IdentityUser
{
    public string? Name { get; set; }
    
    public AccountStatus AccountStatus { get; set; }

    public DateTime? LastLogin { get; set; }
    
    public DateTime? LastActivity { get; set; }
    
    public User(string email , string name)
    {
        UserName = email;
        Email = email;
        Name = name;
    }

    public User() 
    {}
}