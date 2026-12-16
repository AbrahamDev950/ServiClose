using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiClose.Controllers;
using ServiClose.Data;
using ServiClose.Entidades;

namespace ServiClose.Tests;

/// <summary>
/// Clase de pruebas unitarias para el controlador CategoriaController.
/// </summary>
[TestClass]
public class CategoriaControllerTests
{
    private ApplicationDbContext CrearContexto()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            // Utiliza una base de datos en memoria para las pruebas unitarias.
            // Evitando la necesidad de una base de datos real y permitiendo pruebas más rápidas y aisladas.
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    /// <summary>
    /// Prueba unitaria para verificar que el método GetCategoria devuelve un resultado Ok con la lista de categorías.
    /// </summary>
    [TestMethod]
    public async Task GetCategoria_DevuelveOkConLasCategorias()
    {
        // Arrange
        using var context = CrearContexto();
        context.Categorias.Add(new Categoria { Nombre = "Restaurantes" });
        context.Categorias.Add(new Categoria { Nombre = "Farmacias" });
        await context.SaveChangesAsync();

        var controller = new CategoriaController(context);

        // Act
        var resultado = await controller.GetCategoria();

        // Assert
        var ok = resultado.Result as OkObjectResult;
        Assert.IsNotNull(ok);
        var lista = ok.Value as List<Categoria>;
        Assert.IsNotNull(lista);
        Assert.AreEqual(2, lista.Count);
    }

    /// <summary>
    /// Verifica que el método PostCategoria guarda
    /// correctamente una nueva categoría y devuelve un resultado Created.
    /// </summary>
    [TestMethod]
    public async Task PostCategoria_GuardaYDevuelveCreated()
    {
        // Arrange
        using var context = CrearContexto();
        var controller = new CategoriaController(context);
        var nueva = new Categoria { Nombre = "Papelerías" };

        // Act
        var resultado = await controller.PostCategoria(nueva);

        // Assert
        var created = resultado.Result as CreatedAtActionResult;
        Assert.IsNotNull(created);
        Assert.AreEqual(1, await context.Categorias.CountAsync());
    }
}