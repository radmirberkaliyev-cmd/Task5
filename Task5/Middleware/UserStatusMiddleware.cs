using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Task5.Models;

namespace Task5.Middleware;

public class UserStatusMiddleware
{
    private readonly RequestDelegate _next;

    public UserStatusMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, UserManager<User> userManager, SignInManager<User> signInManager)
    {
        if (context.User.Identity?.IsAuthenticated ?? false)
        {
            var user = await userManager.GetUserAsync(context.User);

            if (user == null || user.AccountStatus == AccountStatus.Blocked)
            {
                await signInManager.SignOutAsync();
                context.Response.Redirect("/Account/Login");
                return;
            }   
            
            await userManager.Users.Where(u => u.Id == user.Id).ExecuteUpdateAsync(p => p.SetProperty(u => u.LastActivity, DateTime.UtcNow));
        }
        
        await _next(context);
    }
}