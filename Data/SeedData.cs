using HelpDeskPro.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskPro.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await db.Database.MigrateAsync();
        foreach (var role in new[] { "Admin", "User" })
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));

        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new Category { Name = "Hardware" }, new Category { Name = "Software" },
                new Category { Name = "Network" }, new Category { Name = "Account" });
            await db.SaveChangesAsync();
        }

        const string adminEmail = "admin@mail.local";
        if (await users.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, FullName = "System Administrator", EmailConfirmed = true };
            var result = await users.CreateAsync(admin, "Pass@123456");
            if (result.Succeeded)
                await users.AddToRoleAsync(admin, "Admin");
        }

        const string userEmail = "user@mail.local";
        if (await users.FindByEmailAsync(userEmail) is null)
        {
            var user = new ApplicationUser { UserName = userEmail, Email = userEmail, FullName = "Test User", EmailConfirmed = true };
            var result = await users.CreateAsync(user, "Pass@123456");
            if (result.Succeeded)
                await users.AddToRoleAsync(user, "User");
        }
    }
}