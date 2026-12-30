using Task5.Models;

namespace Task5.ViewModels;

public class UserListVm
{
    public List<UserVm> Users { get; set; }

    public UserListVm(List<UserVm> users)
    {
        Users = users;
    }
}