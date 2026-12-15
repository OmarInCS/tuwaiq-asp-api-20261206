using System;
using Microsoft.AspNetCore.Identity;

namespace ClinicApp.Helpers;

public class AdminSeeder
{
    public static async Task SeedAdmin(WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        var adminEmail = app.Configuration["SeedAdmin:Email"];
        var adminPassword = app.Configuration["SeedAdmin:Password"];

        if (adminEmail == null || adminPassword == null)
        {
            throw new Exception("Admin seed data missing!!");
        }

        var user = await userManager.FindByEmailAsync(adminEmail);

        if (user != null) return;
        
        user = new IdentityUser
        {
            Email = adminEmail,
            UserName = adminEmail
        };

        var result = await userManager.CreateAsync(user, adminPassword);

        if (!result.Succeeded)
        {
            throw new Exception("Failed to seed admin!!");
        }

        result = await userManager.AddToRoleAsync(user, AppRoles.APP_ADMIN.ToString());

        if (!result.Succeeded)
        {
            throw new Exception("Failed to assign admin role!!");
        }
    }
}
