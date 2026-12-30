using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task5.Models;
using Task5.ViewModels;

namespace Task5.Controllers;

[Authorize]
public class User : Controller
{
    private readonly UserManager<Models.User> _userManager;

    public User(UserManager<Models.User> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.AsNoTracking().Select(u => new UserVm()
        {
            Email =  u.Email!,
            AccountStatus =  u.AccountStatus,
            LastLogin = u.LastLogin,
            LastActivity = u.LastActivity,
            Name =  u.Name!
        }).OrderByDescending(u => u.LastActivity).ToListAsync();
        
        return View(new UserListVm(users));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(List<string>? emails)
    {
        if (emails == null || emails.Count == 0)
        {
            TempData["Error"] = "No users selected";
        }
        else
        {
            var isDeleted = await _userManager.Users.Where(u => emails.Contains(u.Email!)).ExecuteDeleteAsync<Models.User>();
            
            if (isDeleted > 0)
            {
                TempData["Success"] = $"{isDeleted} users deleted";
            }
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Block(List<string>? emails)
    {
        if (emails == null || emails.Count == 0)
        {
            TempData["Error"] = "No users selected";
        }
        else
        {
            var isBlocked = await _userManager.Users.Where(u => emails.Contains(u.Email!)).ExecuteUpdateAsync(p => p.SetProperty(u => u.AccountStatus, AccountStatus.Blocked));

            if (isBlocked > 0)
            {
                TempData["Success"] = $"{isBlocked} users blocked";
            }
        }
        
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Unblock(List<string>? emails)
    {
        if (emails == null || emails.Count == 0)
        {
            TempData["Error"] = "No users selected";
        }
        else
        {
            var isUnblocked = await _userManager.Users.Where(u => emails.Contains(u.Email!) && u.AccountStatus == AccountStatus.Blocked).ExecuteUpdateAsync(p => 
                p.SetProperty(u => u.AccountStatus, u => u.EmailConfirmed ? AccountStatus.Active : AccountStatus.Unverified));

            if (isUnblocked > 0)
            {
                TempData["Success"] = $"{isUnblocked} users unblocked";
            }
        }
        
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteUnverified()
    {
        var isDeleted = await _userManager.Users.Where(u => u.AccountStatus == AccountStatus.Unverified).ExecuteDeleteAsync<Models.User>();

        if (isDeleted > 0)
        {
            TempData["Success"] = $"{isDeleted} users deleted";
        }

        return RedirectToAction("Index");
    }
    
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}