using Microsoft.AspNetCore.Identity;

namespace ServiClose.Services;

public sealed class IdentitySeeder
{
    private const string AdminRoleName = "Admin";
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IConfiguration _configuration;

    public IdentitySeeder(
        RoleManager<IdentityRole> roleManager,
        UserManager<IdentityUser> userManager,
        IConfiguration configuration)
    {
        _roleManager = roleManager;
        _userManager = userManager;
        _configuration = configuration;
    }

    public async Task SeedAdminAsync()
    {
        var email = _configuration["AdminSeed:Email"];
        var password = _configuration["AdminSeed:Password"];

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new InvalidOperationException("Configuration value 'AdminSeed:Email' is required.");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException("Configuration value 'AdminSeed:Password' is required.");
        }

        if (!await _roleManager.RoleExistsAsync(AdminRoleName))
        {
            EnsureSucceeded(
                await _roleManager.CreateAsync(new IdentityRole(AdminRoleName)),
                "create the Admin role");
        }

        var admin = await _userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new IdentityUser
            {
                UserName = email,
                Email = email
            };

            EnsureSucceeded(
                await _userManager.CreateAsync(admin, password),
                "create the administrator user");
        }

        if (!await _userManager.IsInRoleAsync(admin, AdminRoleName))
        {
            EnsureSucceeded(
                await _userManager.AddToRoleAsync(admin, AdminRoleName),
                "assign the Admin role to the administrator user");
        }
    }

    private static void EnsureSucceeded(IdentityResult result, string operation)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join(
                "; ",
                result.Errors.Select(error => $"{error.Code}: {error.Description}"));

            throw new InvalidOperationException($"Could not {operation}. Identity errors: {errors}");
        }
    }
}
