using HelpDeskPro.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace HelpDeskPro.Controllers;

public class AccountController(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> users) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return LocalRedirect(returnUrl ?? Url.Action("Index", "Dashboard")!);
        ViewBag.ReturnUrl = returnUrl; return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginInput input, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(input);

        var user = await users.FindByEmailAsync(input.Email);
        if (user is null || !user.IsActive)
        {
            ModelState.AddModelError("", "Invalid login or inactive account.");
            return View(input);
        }

        var result = await signIn.PasswordSignInAsync(user, input.Password, input.RememberMe, true);
        if (result.Succeeded)
            return LocalRedirect(returnUrl ?? Url.Action("Index", "Dashboard")!);

        ModelState.AddModelError("", "Invalid login attempt.");
        return View(input);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    public IActionResult AccessDenied() => View();
}

public class LoginInput
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public bool RememberMe { get; set; }
}