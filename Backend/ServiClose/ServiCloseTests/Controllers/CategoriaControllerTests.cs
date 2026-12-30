using Microsoft.AspNetCore.Mvc;
using Moq;
using ServiClose.Controllers;
using ServiClose.DTOs.Categoria;
using ServiClose.Excepciones;
using ServiClose.Services;

namespace ServiCloseTests.Controllers;

/// <summary>
/// Clase de pruebas unitarias para el controlador CategoriaController.
/// Se utilizan mocks para simular el comportamiento del servicio ICategoriaService.
/// </summary>
[TestClass]
public class CategoriaControllerTests
{
    private Mock<ICategoriaServicio> _servicioMock = null!;
    private CategoriaController _controller = null!;

    /// <summary>
    /// Inicializa los mocks y el controlador antes de cada prueba.
    /// </summary>
    [TestInitialize]
    public void Inicializar()
    {
        _servicioMock = new Mock<ICategoriaServicio>();
        _controller = new CategoriaController(_servicioMock.Object);
    }

    // --------------- GET -----------------
    /// <summary>
    /// Prueba que verifica que el método ObtenerTodas del controlador devuelve un resultado Ok
    /// con la lista de categorías cuando hay categorías disponibles.
    /// </summary>
    [TestMethod]
    public async Task ObtenerTodas_CuandoHayCategorias_DevuelveOkConLaLista()
    {
        // Arrange
        IEnumerable<CategoriaDto> categorias = new List<CategoriaDto>
        {
            new() { Id = 1, Nombre = "Comida", Descripcion = "Categoría de comida", Activo = true },
            new() { Id = 2, Nombre = "Bebidas", Descripcion = "Categoría de bebidas", Activo = false }
        };
        _servicioMock.Setup(s => s.ObtenerTodas()).ReturnsAsync(categorias);

        // Act
        var resultado = await _controller.ObtenerTodas();

        // Assert
        var ok = resultado.Result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreSame(categorias, ok.Value);
    }

    /// <summary>
    /// Prueba que verifica que el método ObtenerCategoriaPorId del controlador devuelve un resultado NotFound
    /// cuando la categoría solicitada no existe.
    /// </summary>
    [TestMethod]
    public async Task ObtenerCategoriaPorId_CuandoNoExiste_DevuelveNotFound()
    {
        IEnumerable<CategoriaDto> categorias = new List<CategoriaDto>
        {
            new() { Id = 1, Nombre = "Comida", Descripcion = "Categoría de comida", Activo = true },
            new() { Id = 2, Nombre = "Bebidas", Descripcion = "Categoría de bebidas", Activo = false }
        };
        _servicioMock.Setup(s => s.ObtenerTodas()).ReturnsAsync(categorias);

        // Act
        var resultado = await _controller.ObtenerCategoriaPorId(99);

        // Assert
        var notFound = resultado.Result as NotFoundObjectResult;
        Assert.IsNotNull(notFound);
        Assert.AreEqual(404, notFound.StatusCode);
    }

    
    /// <summary>
    /// Prueba que verifica que el método ObtenerCategoriaPorId del controlador devuelve un resultado Ok
    /// cuando la categoría solicitada existe.
    /// </summary>
    [TestMethod]
    public async Task ObtenerCategoriaPorId_CuandoExiste_DevuelveOk()
    {
        var dto = new CategoriaDetalleDto { Id = 1, Nombre = "Comida" };
        _servicioMock.Setup(s => s.ObtenerCategoriaPorId(1)).ReturnsAsync(dto);

        var resultado = await _controller.ObtenerCategoriaPorId(1);

        var ok = resultado.Result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreSame(dto, ok.Value);
    }

    // --------------- POST -----------------
    
    /// <summary>
    /// Prueba que verifica que el método CrearCategoria del controlador devuelve un resultado CreatedAtAction
    /// con la categoría recién creada cuando los datos son válidos.
    /// </summary>
    [TestMethod]
    public async Task CrearCategoria_ConDatosValidos_DevuelveCreatedAtAction()
    {
        var entrada = new CreacionCategoriaDto
        {
            Nombre = "Comida",
            Descripcion = "Restaurantes y puestos de comida"
        };
        var creada = new CategoriaDto { Id = 5, Nombre = "Comida", Descripcion = entrada.Descripcion };
        _servicioMock.Setup(s => s.CrearCategoria(entrada)).ReturnsAsync(creada);

        var resultado = await _controller.CrearCategoria(entrada);

        var created = resultado.Result as CreatedAtActionResult;
        Assert.IsNotNull(created);
        Assert.AreEqual(201, created.StatusCode);
        Assert.AreEqual(nameof(CategoriaController.ObtenerCategoriaPorId), created.ActionName);
        Assert.AreEqual(5, created.RouteValues!["id"]);
        Assert.AreSame(creada, created.Value);
    }

    // --------------- DELETE -----------------

    /// <summary>
    /// Prueba que verifica que el método EliminarCategoria del controlador devuelve un resultado NoContent
    /// cuando la categoría se elimina correctamente.
    /// </summary>
    [TestMethod]
    public async Task EliminarCategoria_CuandoSeElimina_DevuelveNoContent()
    {
        _servicioMock.Setup(s => s.EliminarCategoria(1)).Returns(Task.CompletedTask);

        var resultado = await _controller.EliminarCategoria(1);

        Assert.IsInstanceOfType<NoContentResult>(resultado);
        _servicioMock.Verify(s => s.EliminarCategoria(1), Times.Once);
    }
    
    // --------------- PUT -----------------

    [TestMethod]
    public async Task ActualizarCategoria_ConDatosValidos_DevuelveOk()
    {
        var dto = new ActualizarCategoriaDto { Nombre = "Comida", Descripcion = "Restaurantes y puestos de comida", Activo = true };
        var actualizada = new CategoriaDto { Id = 1, Nombre = "Comida Especial", Descripcion = dto.Descripcion, Activo = false };
        _servicioMock.Setup(s => s.ActualizarCategoria(1, dto)).ReturnsAsync(actualizada);

        var resultado = await _controller.ActualizarCategoria(1, dto);

        var ok = resultado.Result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreSame(expected: actualizada.Nombre, actual: ((CategoriaDto)ok.Value!).Nombre);
        Assert.AreSame(expected: actualizada.Descripcion, actual: ((CategoriaDto)ok.Value).Descripcion);
        Assert.AreEqual(expected: actualizada.Activo, actual: ((CategoriaDto)ok.Value).Activo);
        _servicioMock.Verify(s => s.ActualizarCategoria(1, dto), Times.Once);
    }
    
    // --------------- PATCH -----------------

    [TestMethod]
    public async Task ActualizarParcialmenteCategoria_ConDatosValidos_DevuelveOk()
    {
        var patch = new PatchCategoriaDto { Activo = false };
        var actualizada = new CategoriaDto { Id = 1, Nombre = "Comida", Activo = true };
        _servicioMock.Setup(s => s.ParchearCategoria(1, patch)).ReturnsAsync(actualizada);

        var resultado = await _controller.ActualizarParcialmenteCategoria(1, patch);

        var ok = resultado.Result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreSame(expected: actualizada.Nombre, actual: ((CategoriaDto)ok.Value!).Nombre);
        Assert.AreEqual(expected: actualizada.Activo, actual: ((CategoriaDto)ok.Value).Activo);
        _servicioMock.Verify(s => s.ParchearCategoria(1, patch), Times.Once);
    }
}