using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiClose.Controllers;
using ServiClose.Data;
using ServiClose.DTOs;

namespace ServiCloseTests.Controllers;

[TestClass]
public class CuentasControllerTests
{
    [TestMethod]
    public async Task CrearRol_CuandoEsNuevo_CreaRolConIdentityEFYDevuelveCreated()
    {
        await using var serviceProvider = CrearProveedor();
        await using var scope = serviceProvider.CreateAsyncScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var controller = CrearControlador(scope.ServiceProvider);

        var resultado = await controller.CrearRol(new CrearRolDTO { NombreRol = "Manager" });

        var created = resultado as ObjectResult;
        Assert.IsNotNull(created);
        Assert.AreEqual(StatusCodes.Status201Created, created.StatusCode);
        Assert.IsTrue(await roleManager.RoleExistsAsync("Manager"));
    }

    [TestMethod]
    public async Task CrearRol_CuandoYaExiste_DevuelveConflict()
    {
        await using var serviceProvider = CrearProveedor();
        await using var scope = serviceProvider.CreateAsyncScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var controller = CrearControlador(scope.ServiceProvider);
        await roleManager.CreateAsync(new IdentityRole("Manager"));

        var resultado = await controller.CrearRol(new CrearRolDTO { NombreRol = "Manager" });

        Assert.IsInstanceOfType<ConflictObjectResult>(resultado);
    }

    [TestMethod]
    public void CrearRol_RequiereEsquemaJwtYRolAdmin()
    {
        var method = typeof(CuentasController).GetMethod(nameof(CuentasController.CrearRol));
        Assert.IsNotNull(method);

        var authorize = method.GetCustomAttribute<AuthorizeAttribute>();

        Assert.IsNotNull(authorize);
        Assert.AreEqual(JwtBearerDefaults.AuthenticationScheme, authorize.AuthenticationSchemes);
        Assert.AreEqual("Admin", authorize.Roles);
    }

    [TestMethod]
    public async Task CreateUser_CuandoExisteRolRegistrado_AsignaRolDeIdentityYLoIncluyeEnToken()
    {
        await using var serviceProvider = CrearProveedor();
        await using var scope = serviceProvider.CreateAsyncScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var controller = CrearControlador(scope.ServiceProvider);
        await roleManager.CreateAsync(new IdentityRole("UsuarioRegistrado"));

        var resultado = await controller.CreateUser(new UserInfo
        {
            Email = "user@example.com",
            Password = "StrongPass123!"
        });

        var userToken = resultado.Value;
        Assert.IsNotNull(userToken);
        var token = new JwtSecurityTokenHandler().ReadJwtToken(userToken.Token);
        Assert.IsTrue(token.Claims.Any(claim =>
            claim.Type == ClaimTypes.Role && claim.Value == "UsuarioRegistrado"));

        var user = await userManager.FindByEmailAsync("user@example.com");
        Assert.IsNotNull(user);
        Assert.IsTrue(await userManager.IsInRoleAsync(user, "UsuarioRegistrado"));
    }

    [TestMethod]
    public async Task CreateUser_CuandoNoExisteRolRegistrado_FallaSinCrearUsuario()
    {
        await using var serviceProvider = CrearProveedor();
        await using var scope = serviceProvider.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var controller = CrearControlador(scope.ServiceProvider);

        var resultado = await controller.CreateUser(new UserInfo
        {
            Email = "user@example.com",
            Password = "StrongPass123!"
        });

        var error = resultado.Result as ObjectResult;
        Assert.IsNotNull(error);
        Assert.AreEqual(StatusCodes.Status500InternalServerError, error.StatusCode);
        Assert.IsNull(await userManager.FindByEmailAsync("user@example.com"));
    }

    private static ServiceProvider CrearProveedor()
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
                ["Jwt:Key"] = "test-signing-key-that-is-at-least-32-characters",
                ["Jwt:Issuer"] = "ServiCloseTests",
                ["Jwt:Audience"] = "ServiCloseTests"
            })
            .Build());

        return services.BuildServiceProvider();
    }

    private static CuentasController CrearControlador(IServiceProvider serviceProvider)
    {
        return new CuentasController(
            serviceProvider.GetRequiredService<UserManager<IdentityUser>>(),
            serviceProvider.GetRequiredService<SignInManager<IdentityUser>>(),
            serviceProvider.GetRequiredService<IConfiguration>(),
            serviceProvider.GetRequiredService<ApplicationDbContext>(),
            serviceProvider.GetRequiredService<RoleManager<IdentityRole>>());
    }
}
