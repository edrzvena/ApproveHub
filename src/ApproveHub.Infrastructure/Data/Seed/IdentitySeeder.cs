using ApproveHub.Core.Constants;
using ApproveHub.Infrastructure.Identity;
using ApproveHub.Infrastructure.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ApproveHub.Infrastructure.Data.Seed;

public class IdentitySeeder(
    RoleManager<IdentityRole> roleManager,
    UserManager<ApplicationUser> userManager,
    IOptions<SeedOptions> options)
{
    private readonly SeedOptions _seed = options.Value;

    public async Task SeedAsync()
    {
        await SeedRolesAsync();
        await SeedAdminAsync();
    }

    private async Task SeedRolesAsync()
    {
        foreach (var role in RoleNames.All)
        {
            if (await roleManager.RoleExistsAsync(role))
                continue;

            var result = await roleManager.CreateAsync(new IdentityRole(role));
            EnsureSucceeded(result, $"membuat peran {role}");
        }
    }

    private async Task SeedAdminAsync()
    {
        if (string.IsNullOrWhiteSpace(_seed.AdminEmail))
            throw new InvalidOperationException("Seed:AdminEmail belum diisi di appsettings.json.");

        if (await userManager.FindByEmailAsync(_seed.AdminEmail) is not null)
            return;

        if (string.IsNullOrWhiteSpace(_seed.AdminPassword))
            throw new InvalidOperationException(
                "Seed:AdminPassword belum diisi. Jalankan: dotnet user-secrets set \"Seed:AdminPassword\" \"...\" --project src/ApproveHub.Web");

        var admin = new ApplicationUser
        {
            UserName = _seed.AdminEmail,
            Email = _seed.AdminEmail,
            EmailConfirmed = true
        };

        EnsureSucceeded(await userManager.CreateAsync(admin, _seed.AdminPassword), "membuat akun admin");
        EnsureSucceeded(await userManager.AddToRoleAsync(admin, RoleNames.Admin), "memberi peran Admin");
    }

    private static void EnsureSucceeded(IdentityResult result, string action)
    {
        if (result.Succeeded)
            return;

        var errors = string.Join("; ", result.Errors.Select(e => e.Description));
        throw new InvalidOperationException($"Gagal {action}: {errors}");
    }
}