using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp2526.Models;

namespace AspCoreFirstApp2526.Data;

public static class IdentitySeeder
{
    public static readonly string[] Roles = { "Admin", "Customer" };

    public static async Task SeedAsync(IServiceProvider services)
    {
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeder");
        var config = services.GetRequiredService<IConfiguration>();

        // 1. Apply pending Identity migrations first
        var db = services.GetRequiredService<AppIdentityDbContext>();
        await db.Database.MigrateAsync();

        // 2. Roles
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // 3. Admin account. Email: appsettings.json. Password: ONLY from configuration
        //    (User Secrets in development, environment variable in production).
        var email = config["AdminSeed:Email"];
        var password = config["AdminSeed:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Admin seed skipped: AdminSeed:Email and/or AdminSeed:Password not configured. " +
                              "Set the password with: dotnet user-secrets set \"AdminSeed:Password\" \"<password>\"");
            return;
        }

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var admin = await userManager.FindByEmailAsync(email);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                City = "Tunis"
            };
            var created = await userManager.CreateAsync(admin, password);
            if (!created.Succeeded)
            {
                logger.LogError("Admin seed failed: {Errors}",
                    string.Join("; ", created.Errors.Select(e => e.Description)));
                return;
            }
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
            await userManager.AddToRoleAsync(admin, "Admin");
    }
}
