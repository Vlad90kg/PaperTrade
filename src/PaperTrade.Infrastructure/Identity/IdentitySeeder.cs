using Microsoft.AspNetCore.Identity;

namespace PaperTrade.Infrastructure.Identity;

public static class IdentitySeeder
{
    public static readonly string[] Roles = ["Admin", "User"];

    public static async Task SeedAsync(
        UserManager<AppUser> users,
        RoleManager<IdentityRole> roles,
        string adminEmail,
        string adminPassword)
    {
        foreach (var role in Roles)
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));

        if (await users.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new AppUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            var result = await users.CreateAsync(admin, adminPassword);
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    "Could not create admin: " + string.Join("; ", result.Errors.Select(e => e.Description)));

            await users.AddToRolesAsync(admin, Roles);
        }
    }
}