using HelpDeskPro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HelpDeskPro.Controllers;

[Authorize(Roles = "Admin")]
public class AdministrationController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var users = await userManager.Users.OrderByDescending(x => x.CreatedAt).ToListAsync();
        var model = new List<UserModel>();
        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            model.Add(new UserModel
            {
                Id = user.Id,
                FullName = user.FullName,
                UserName = user.UserName,
                Email = user.Email,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                Role = string.Join(", ", roles)
            });
        }
        ViewBag.Roles = await roleManager.Roles.Where(x => x.Name != null).Select(x => x.Name!).ToListAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UserModel model)
    {
        if (string.IsNullOrWhiteSpace(model.FullName))
        {
            TempData["Message"] = "Full name is required.";
            return RedirectToAction(nameof(Index));
        }
        var user = await userManager.FindByIdAsync(model.Id);

        if (user == null)
            return NotFound();

        user.FullName = model.FullName.Trim();
        user.IsActive = model.IsActive;
        var result = await userManager.UpdateAsync(user);

        TempData["Message"] = result.Succeeded
            ? "User updated successfully!"
            : string.Join(", ", result.Errors.Select(x => x.Description));

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound();

        if (user.Id == userManager.GetUserId(User))
        {
            TempData["Message"] = "You cannot deactivate your own account.";
            return RedirectToAction(nameof(Index));
        }

        if (await userManager.IsInRoleAsync(user, "Admin"))
        {
            var admins = await userManager.GetUsersInRoleAsync("Admin");
            var activeAdmins = admins.Count(x => x.IsActive);
            if (activeAdmins <= 1 && user.IsActive)
            {
                TempData["Message"] = "Cannot deactivate the last active administrator.";
                return RedirectToAction(nameof(Index));
            }
        }

        user.IsActive = false;
        var result = await userManager.UpdateAsync(user);

        TempData["Message"] = result.Succeeded
            ? "User deactivated successfully!"
            : string.Join(", ", result.Errors.Select(x => x.Description));

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(PasswordModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Message"] = "Please enter a valid password.";
            return RedirectToAction(nameof(Index));
        }
        var user = await userManager.FindByIdAsync(model.UserId);

        if (user == null)
            return NotFound();

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(
            user,
            token,
            model.NewPassword
        );

        TempData["Message"] = result.Succeeded
            ? "Password changed successfully!"
            : string.Join(", ", result.Errors.Select(x => x.Description));

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Message"] = "Please enter valid user information.";
            return RedirectToAction(nameof(Index));
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            var role = await roleManager.RoleExistsAsync("User") ? "User" : null;
            if (role != null)
                await userManager.AddToRoleAsync(user, role);
            TempData["Message"] = "User created successfully!";
        }
        else
        {
            TempData["Message"] = string.Join(", ", result.Errors.Select(x => x.Description));
        }

        return RedirectToAction(nameof(Index));
    }
}

public class UserModel
{
    public string Id { get; set; } = "";

    [Required]
    public string? FullName { get; set; }

    public string? UserName { get; set; }

    public string? Email { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? Role { get; set; }
}

public class PasswordModel
{
    [Required]
    public string UserId { get; set; } = "";

    [Required]
    [MinLength(6)]
    public string NewPassword { get; set; } = "";
}

public class RoleModel
{
    [Required]
    public string UserId { get; set; } = "";

    [Required]
    public string Role { get; set; } = "";
}

public class CreateUserModel
{
    [Required]
    public string FullName { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = "";
}