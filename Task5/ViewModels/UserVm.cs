using Task5.Models;

namespace Task5.ViewModels;

public class UserVm
{
    public int Id  { get; set; }
    
    public string Name { get; set; }
    
    public string Email { get; set; }
    
    public DateTime? LastLogin { get; set; }
    
    public DateTime? LastActivity { get; set; }
    
    public AccountStatus? AccountStatus { get; set; }
}