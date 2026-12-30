using Microsoft.EntityFrameworkCore;
using ServiClose.Data;
using ServiClose.DTOs.Categoria;
using ServiClose.DTOs.Negocio;
using ServiClose.Entidades;
using ServiClose.Excepciones;
using ServiClose.Mappers;
using ServiClose.Services;

    /*  Proximos cambios
     * Es necesario corregir la primer letra a mayúscula en los diferentes campos
     */
namespace ServiCloseTests.Servicios;

/// <summary>
/// Clase de pruebas unitarias para el servicio CategoriaServicio.
/// Se utilizan una base de datos en memoria para simular el comportamiento del servicio.
/// </summary>
[TestClass]
public class CategoriaServicioTests
{
    /// <summary>
    /// Crea un contexto de base de datos en memoria para las pruebas.
    /// </summary>
    /// <returns></returns>
    private ApplicationDbContext CrearContexto()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    /// <summary>
    /// Crea una instancia del servicio CategoriaServicio utilizando el contexto proporcionado.
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    private CategoriaServicio CrearServicio(ApplicationDbContext context)
    {
        return new CategoriaServicio(context, new CategoriaMapper());
    }

    /// <summary>
    /// Crea una categoría de prueba en la base de datos en memoria para las pruebas.
    /// </summary>
    /// <param name="context"></param>
    /// <param name="nombre"></param>
    /// <param name="descripcion"></param>
    /// <returns></returns>
    private async Task<Categoria> CrearCategoriaPrueba(
        ApplicationDbContext context,
        string nombre = "Tecnología",
        string? descripcion = "Productos tecnológicos")
    {
        var categoria = new Categoria
        {
            Nombre = nombre,
            Descripcion = descripcion
        };

        context.Categorias.Add(categoria);
        await context.SaveChangesAsync();

        return categoria;
    }

    // ---------- ObtenerTodas ----------

    [TestMethod]
    public async Task ObtenerTodas_ConCategoriasRegistradas_DevuelveTodas()
    {
        await using var context = CrearContexto();
        var servicio = CrearServicio(context);

        await CrearCategoriaPrueba(context, "Limpieza");
        await CrearCategoriaPrueba(context, "Hogar");

        var resultado = (await servicio.ObtenerTodas()).ToList();

        Assert.HasCount(2, resultado);
        Assert.IsTrue(resultado.Any(c => c.Nombre == "Limpieza"));
        Assert.IsTrue(resultado.Any(c => c.Nombre == "Hogar"));
    }

    [TestMethod]
    public async Task ObtenerTodas_SinCategorias_DevuelveListaVacia()
    {
        await using var context = CrearContexto();
        var servicio = CrearServicio(context);

        var resultado = await servicio.ObtenerTodas();

        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Count());
    }

    // ---------- ObtenerCategoriaPorId ----------

    [TestMethod]
    public async Task ObtenerCategoriaPorId_IdExistente_DevuelveCategoria()
    {
        await using var context = CrearContexto();
        var servicio = CrearServicio(context);

        var categoria = await CrearCategoriaPrueba(context);

        var resultado = await servicio.ObtenerCategoriaPorId(categoria.Id);

        Assert.AreEqual(categoria.Id, resultado.Id);
        Assert.AreEqual(categoria.Nombre, resultado.Nombre);
    }

    [TestMethod]
    public async Task ObtenerCategoriaPorId_ConNegociosAsociados_DevuelveNegocios()
    {
        await using var context = CrearContexto();
        var servicio = CrearServicio(context);

        var categoria = await CrearCategoriaPrueba(context);
        var negocio = new Negocio
        {
            Nombre = "Servicio Local",
            Descripcion = "Descripción del negocio",
            Email = "local@example.com",
            Telefono = "555123456",
            FechaCreacion = DateTimeOffset.UtcNow
        };
        context.Negocios.Add(negocio);
        context.NegocioCategorias.Add(new NegocioCategoria
        {
            Negocio = negocio,
            Categoria = categoria
        });
        await context.SaveChangesAsync();

        var resultado = await servicio.ObtenerCategoriaPorId(categoria.Id);

        Assert.HasCount(1, resultado.Negocios);
        Assert.AreEqual(negocio.Id, resultado.Negocios[0].Id);
        Assert.AreEqual("Servicio Local", resultado.Negocios[0].Nombre);
    }

    [TestMethod]
    public async Task ObtenerCategoriaPorId_IdInexistente_LanzaNotFoundException()
    {
        await using var context = CrearContexto();
        var servicio = CrearServicio(context);

        await Assert.ThrowsAsync<NotFoundException>(
            async () => await servicio.ObtenerCategoriaPorId(999));
    }
    // ---------- CrearCategoria ----------

    [TestMethod]
    public async Task CrearCategoria_DatosValidos_CreaCategoria()
    {
        using var context = CrearContexto();
        var servicio = CrearServicio(context);

        var request = new CreacionCategoriaDto
        {
            Nombre = "  Tecnología  ",
            Descripcion = "  Productos tecnológicos  "
        };

        var resultado = await servicio.CrearCategoria(request);

        Assert.IsGreaterThan(0, resultado.Id);
        Assert.AreEqual("tecnología", resultado.Nombre);
        Assert.AreEqual("productos tecnológicos", resultado.Descripcion);
        Assert.IsTrue(resultado.Activo);

        Assert.AreEqual(1, await context.Categorias.CountAsync());
    }

    [TestMethod]
    public async Task CrearCategoria_NombreDuplicado_LanzaConflictException()
    {
        await using var context = CrearContexto();
        var servicio = CrearServicio(context);

        await CrearCategoriaPrueba(context);

        var request = new CreacionCategoriaDto
        {
            Nombre = "tecnología",
            Descripcion = "Otra descripción de prueba"
        };

        await Assert.ThrowsAsync<ConflictException>(
            async () => await servicio.CrearCategoria(request));

        Assert.AreEqual(1, await context.Categorias.CountAsync());
    }

    // ---------- ActualizarCategoria ----------

    [TestMethod]
    public async Task ActualizarCategoria_DatosValidos_ActualizaCategoria()
    {
        using var context = CrearContexto();
        var servicio = CrearServicio(context);

        var categoria = await CrearCategoriaPrueba(context);

        var request = new ActualizarCategoriaDto
        {
            Nombre = "Electrónica",
            Descripcion = "Productos electrónicos",
            Activo = true
        };

        var resultado = await servicio.ActualizarCategoria(
            categoria.Id, request);

        Assert.AreEqual("electrónica", resultado.Nombre);
        Assert.AreEqual("productos electrónicos", resultado.Descripcion);

        var actualizada = await context.Categorias.FindAsync(categoria.Id);

        Assert.AreEqual("electrónica", actualizada!.Nombre);
    }

    [TestMethod]
    public async Task ActualizarCategoria_IdInexistente_LanzaNotFoundException()
    {
        await using var context = CrearContexto();
        var servicio = CrearServicio(context);

        var request = new ActualizarCategoriaDto
        {
            Nombre = "Electrónica",
            Descripcion = "Productos electrónicos",
            Activo = true
        };

        await Assert.ThrowsAsync<NotFoundException>(
            async () => await servicio.ActualizarCategoria(999, request));
    }

    [TestMethod]
    public async Task ActualizarCategoria_NombreDuplicado_LanzaConflictException()
    {
        using var context = CrearContexto();
        var servicio = CrearServicio(context);

        var categoria = await CrearCategoriaPrueba(context);
        await CrearCategoriaPrueba(context, "Hogar");

        var request = new ActualizarCategoriaDto
        {
            Nombre = "Hogar",
            Descripcion = "Descripción actualizada",
            Activo = true
        };

        await Assert.ThrowsAsync<ConflictException>(
            async () => await servicio.ActualizarCategoria(
                categoria.Id, request));
    }

    // ---------- ParchearCategoria ----------

    [TestMethod]
    public async Task ParchearCategoria_ActualizarNombre_ModificaNombre()
    {
        using var context = CrearContexto();
        var servicio = CrearServicio(context);

        var categoria = await CrearCategoriaPrueba(context);

        var request = new PatchCategoriaDto
        {
            Nombre = "  Electrónica  "
        };

        var resultado = await servicio.ParchearCategoria(
            categoria.Id, request);

        Assert.AreEqual("Electrónica", resultado.Nombre);
        Assert.AreEqual("Productos tecnológicos", resultado.Descripcion);
    }

    [TestMethod]
    public async Task ParchearCategoria_ActualizarDescripcion_ModificaDescripcion()
    {
        using var context = CrearContexto();
        var servicio = CrearServicio(context);

        var categoria = await CrearCategoriaPrueba(context);

        var request = new PatchCategoriaDto
        {
            Descripcion = "  Nueva descripción  "
        };

        var resultado = await servicio.ParchearCategoria(
            categoria.Id, request);


        Assert.AreEqual("Tecnología", resultado.Nombre);
        Assert.AreEqual("nueva descripción", resultado.Descripcion);
    }

    [TestMethod]
    public async Task ParchearCategoria_ActualizarEstado_ModificaEstado()
    {
        using var context = CrearContexto();
        var servicio = CrearServicio(context);

        var categoria = await CrearCategoriaPrueba(context);

        var request = new PatchCategoriaDto
        {
            Activo = false
        };

        var resultado = await servicio.ParchearCategoria(
            categoria.Id, request);

        Assert.IsFalse(resultado.Activo);
    }

    [TestMethod]
    public async Task ParchearCategoria_TodosLosCamposNulos_NoModificaCategoria()
    {
        await using var context = CrearContexto();
        var servicio = CrearServicio(context);

        var categoria = await CrearCategoriaPrueba(context);

        var request = new PatchCategoriaDto();

        var resultado = await servicio.ParchearCategoria(
            categoria.Id, request);

        Assert.AreEqual("Tecnología", resultado.Nombre);
        Assert.AreEqual("Productos tecnológicos", resultado.Descripcion);
        Assert.IsTrue(resultado.Activo);
    }

    [TestMethod]
    public async Task ParchearCategoria_TextoVacio_LanzaArgumentException()
    {
        using var context = CrearContexto();
        var servicio = CrearServicio(context);

        var categoria = await CrearCategoriaPrueba(context);

        var request = new PatchCategoriaDto
        {
            Nombre = "   "
        };

        await Assert.ThrowsAsync<ArgumentException>(
            async () => await servicio.ParchearCategoria(
                categoria.Id, request));
    }

    [TestMethod]
    public async Task ParchearCategoria_IdInexistente_LanzaNotFoundException()
    {
        using var context = CrearContexto();
        var servicio = CrearServicio(context);

        var request = new PatchCategoriaDto
        {
            Nombre = "Electrónica"
        };

        await Assert.ThrowsAsync<NotFoundException>(
            async () => await servicio.ParchearCategoria(999, request));
    }

    // ---------- EliminarCategoria ----------

    [TestMethod]
    public async Task EliminarCategoria_IdExistente_EliminaCategoria()
    {
        using var context = CrearContexto();
        var servicio = CrearServicio(context);

        var categoria = await CrearCategoriaPrueba(context);

        await servicio.EliminarCategoria(categoria.Id);

        Assert.AreEqual(0, await context.Categorias.CountAsync());
    }

    [TestMethod]
    public async Task EliminarCategoria_IdInexistente_LanzaNotFoundException()
    {
        using var context = CrearContexto();
        var servicio = CrearServicio(context);

        await Assert.ThrowsAsync<NotFoundException>(
            async () => await servicio.EliminarCategoria(999));
    }
}
