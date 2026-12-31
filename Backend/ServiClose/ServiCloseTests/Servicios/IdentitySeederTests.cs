using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiClose.Data;
using ServiClose.Services;

namespace ServiCloseTests.Servicios;

[TestClass]
public class IdentitySeederTests
{
    [TestMethod]
    public async Task SeedAdminAsync_CreatesAdminRoleAndUser_AndIsIdempotent()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddIdentity<IdentityUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["AdminSeed:Email"] = "admin@example.com",
                ["AdminSeed:Password"] = "StrongPass123!"
            })
            .Build());
        services.AddScoped<IdentitySeeder>();

        await using var serviceProvider = services.BuildServiceProvider();
        await using var scope = serviceProvider.CreateAsyncScope();
        var seeder = scope.ServiceProvider.GetRequiredService<IdentitySeeder>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await seeder.SeedAdminAsync();
        await seeder.SeedAdminAsync();

        var admin = await userManager.FindByEmailAsync("admin@example.com");
        Assert.IsNotNull(admin);
        Assert.IsTrue(await roleManager.RoleExistsAsync("Admin"));
        Assert.IsTrue(await roleManager.RoleExistsAsync("UsuarioRegistrado"));
        Assert.IsTrue(await userManager.IsInRoleAsync(admin, "Admin"));
        Assert.AreEqual(1, await dbContext.Users.CountAsync());
        Assert.AreEqual(2, await dbContext.Roles.CountAsync());
        Assert.IsTrue(await userManager.CheckPasswordAsync(admin, "StrongPass123!"));
    }
}
