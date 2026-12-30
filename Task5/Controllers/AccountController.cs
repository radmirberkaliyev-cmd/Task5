using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Task5.Models;
using Task5.Services;
using Task5.ViewModels;

namespace Task5.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<Models.User> _userManager;
    private readonly SignInManager<Models.User> _signInManager;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AccountController> _logger;
    private const string _confirmationMessage = "To confirm your email, please follow the link \n\n";

    public AccountController(UserManager<Models.User> userManager,
        SignInManager<Models.User> signInManager,
        IConfiguration configuration,
        ILogger<AccountController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
        _logger = logger;
    }

    public IActionResult Index() => View();
    
    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVm register)
    {
        if (ModelState.IsValid)
        {
            var user = new Models.User(register.Email, register.Name);
            var result = await _userManager.CreateAsync(user, register.Password);

            if (result.Succeeded)
            {
                await SendConfirmationEmail(register, user);
                TempData["Success"] = "Registration successful. We sent you a confirmation link to your email";
                return RedirectToAction("Index", "User");
            }

            foreach (var item in result.Errors)
            {
                ModelState.AddModelError(string.Empty, item.Description);
            }
        }

        return View(register);
    }

    private async Task SendConfirmationEmail(RegisterVm register, Models.User user)
    {
        await _signInManager.SignInAsync(user, isPersistent: false);
        user.LastLogin = DateTime.UtcNow;
        _ = await _userManager.UpdateAsync(user);
        var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        _ = EmailService.SendMessage(_configuration, _logger, register.Email.ToLower(), "Please confirm your email address", $"{_confirmationMessage} {baseUrl}/Account/ConfirmEmail?userId={user.Id}&token={Uri.EscapeDataString(token)}");
    }

    [HttpGet]
    public IActionResult Login() => View();
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm vm, [FromQuery] string? returnUrl)
    {

        if (ModelState.IsValid)
        {
            var user = await _userManager.FindByEmailAsync(vm.Email);

            if(user is null)
            {
                user = await _userManager.FindByNameAsync(vm.Email);
            }
            if (user is not null)
            {
                if (user.AccountStatus == AccountStatus.Blocked)
                {
                    ModelState.AddModelError(string.Empty, "Account is blocked");
                    return View(vm);
                }
                
                var result = await _signInManager.PasswordSignInAsync(
                    user,
                    vm.Password,
                    isPersistent: vm.RememberMe,
                    false);
                if (result.Succeeded)
                {
                    user.LastLogin = DateTime.UtcNow;
                    await _userManager.UpdateAsync(user);
                    return RedirectToAction("Index", "User");
                }
            }
            ModelState.AddModelError(string.Empty, "Wrong password or login");
        }
        
        if (Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        
        return View(vm);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LogOut()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "User");
    }

    [HttpGet]
    public async Task<IActionResult> ConfirmEmail([FromQuery] string? userId, [FromQuery]  string? token)
    {
        if (string.IsNullOrWhiteSpace(userId) || token is null)
        {
            return RedirectToAction("Index", "User");
        }
        
        var user = await _userManager.FindByIdAsync(userId);
        
        if (user is not null && user.AccountStatus == AccountStatus.Unverified)
        {
            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                user.LastLogin = DateTime.UtcNow;
                user.EmailConfirmed = true;
                user.AccountStatus = AccountStatus.Active;
                _ = await _userManager.UpdateAsync(user);
                TempData["Success"] = "Your email has been verified";
            }
            else
            {
                TempData["Error"] = result.Errors.First().Description;
            }
        }
        
        return RedirectToAction("Index", "User");
    }
}