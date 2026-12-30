using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ServiClose.Controllers;
using ServiClose.DTOs.Categoria;
using ServiClose.DTOs.Negocio;
using ServiClose.Excepciones;
using ServiClose.Services;

namespace ServiCloseTests.Controllers;

/// <summary>
/// Clase de pruebas unitarias para el controlador NegocioController.
/// Se utilizan mocks para simular el comportamiento del servicio INegocioService.
/// </summary>
[TestClass]
public class NegocioControllerTests
{
    private Mock<INegocioServicio> _servicioMock = null!;
    private NegocioController _controller = null!;

    /// <summary>
    /// Inicializa los mocks y el controlador antes de cada prueba.
    /// </summary>
    [TestInitialize]
    public void Inicializar()
    {
        _servicioMock = new Mock<INegocioServicio>();
        _controller = new NegocioController(_servicioMock.Object);
    }

    // --------------- GET -----------------
    /// <summary>
    /// Prueba que verifica que el método ObtenerTodas del controlador devuelve un resultado Ok
    /// con la lista de categorías cuando hay categorías disponibles.
    /// </summary>
    [TestMethod]
    public async Task ObtenerTodos_CuandoHayNegocios_DevuelveOkConLaLista()
    {
        // Arrange
        IEnumerable<NegocioDto> negocios = new List<NegocioDto>
        {
           new() { Id = 1, Nombre = "Negocio 1", Descripcion = "Descripción del negocio 1", Activo = true },
              new() { Id = 2, Nombre = "Negocio 2", Descripcion = "Descripción del negocio 2", Activo = false }
        };
        _servicioMock.Setup(s => s.ObtenerNegocios()).ReturnsAsync(negocios);

        // Act
        var resultado = await _controller.ObtenerNegocios();

        // Assert
        var ok = resultado.Result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreSame(negocios, ok.Value);
    }
    
    /// <summary>
    /// Verifica que el controlador propaga la excepción cuando el negocio no existe.
    /// </summary>
    [TestMethod]
    public async Task ObtenerNegocioPorId_CuandoNoExiste_PropagaNotFoundException()
    {
        // Arrange
        _servicioMock.Setup(s => s.ObtenerNegocioPorId(99))
            .ThrowsAsync(new NotFoundException("No se encontró el negocio con Id 99."));

        // Act
        await Assert.ThrowsExactlyAsync<NotFoundException>(
            () => _controller.ObtenerNegocioPorId(99));
    }
    
    /// <summary>
    /// Verifica que el controlador devuelve un resultado Ok cuando el negocio si existe.
    /// </summary>
    [DataRow(1,"Negocio 1", "Descripción del negocio 1",  "minegocio1@gmail.com",true, DisplayName = "NegocioExistente")]
    [DataRow(2,"Negocio 2", "Descripción del negocio 2",  "minegocio2@gmail.com",false, DisplayName = "NegocioExistente")]
    [TestMethod]
    public async Task ObtenerNegocioPorId_CuandoExiste_DevuelveOk(int id, string nombre, string descripcion, string correo, bool activo)
    {
        // Arrange
        _servicioMock.Setup(s => s.ObtenerNegocioPorId(id))
            .ReturnsAsync(new NegocioDto
            {
                Id = id,
                Nombre = nombre,
                Descripcion = descripcion,
                Email = correo,
                Activo = activo
            });
        // Act
        var resultado = await _controller.ObtenerNegocioPorId(id);
        
        // Assert
        var ok = resultado.Result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
        var negocioDevuelto = ok.Value as NegocioDto;
        Assert.IsNotNull(negocioDevuelto);
        Assert.AreEqual(id, negocioDevuelto.Id);
        Assert.AreEqual(nombre, negocioDevuelto.Nombre);
        Assert.AreEqual(descripcion, negocioDevuelto.Descripcion);
        Assert.AreEqual(correo, negocioDevuelto.Email);
        Assert.AreEqual(activo, negocioDevuelto.Activo);
    }

    /// <summary>
    /// Prueba que verifica que el método CrearNegocio del controlador devuelve un resultado CreatedAtAction
    /// con el negocio recién creado cuando los datos son válidos.
    /// </summary>
    [DataRow("Vulcanizadora", "Reparación de llantas y servicios automotrices", "vulcanizadora@gmail.com", "1234567890", DisplayName = "CrearNegocio_Vulcanizadora")]
    [DataRow("Taller Mecánico", "Reparación y mantenimiento de vehículos", "tallermecanico@gmail.com", "0987654321", DisplayName = "CrearNegocio_TallerMecanico")]
    [DataRow("Limpieza", "Servicios de limpieza", "limpieza@gmail.com", "1111111111", DisplayName = "CrearNegocio_Limpieza")]
    [TestMethod]
    public async Task CrearNegocio_ConDatosValidos_DevuelveCreatedAtAction(string nombre, string descripcion, string correo, string telefono)
    {
        // Arrange
        var entrada = new CreacionNegocioDto
        {
            Nombre = nombre,
            Descripcion = descripcion,
            Email = correo,
            Telefono = telefono
        };

        var creada = new NegocioDto
        {
            Id = 5,
            Nombre = nombre,
            Descripcion = descripcion,
            Email = correo,
            Telefono = telefono,
            Activo = true
        };

        _servicioMock
            .Setup(s => s.CrearNegocio(It.Is<CreacionNegocioDto>(dto =>
                dto.Nombre == nombre &&
                dto.Descripcion == descripcion &&
                dto.Email == correo &&
                dto.Telefono == telefono)))
            .ReturnsAsync(creada);

        // Act
        var resultado = await _controller.CrearNegocio(entrada);

        // Assert
        var created = resultado.Result as CreatedAtActionResult;
        Assert.IsNotNull(created);
        Assert.AreEqual(201, created.StatusCode);
        Assert.AreEqual(nameof(NegocioController.ObtenerNegocioPorId), created.ActionName);
        Assert.IsNotNull(created.RouteValues);
        Assert.AreEqual(5, created.RouteValues["id"]);
        Assert.AreSame(creada, created.Value);

        _servicioMock.Verify(s => s.CrearNegocio(It.IsAny<CreacionNegocioDto>()), Times.Once);
    }

    // --------------- PUT -----------------

    [DataRow("Vulcanizadora", "Reparación de llantas y servicios automotrices", "vulcanizadora@gmail.com", "1234567890", DisplayName = "ActualizarNegocio_Vulcanizadora")]
    [DataRow("Taller Mecánico", "Reparación y mantenimiento de vehículos", "taller@gmail.com", "0987654321", DisplayName = "ActualizarNegocio_TallerMecanico")]
    [DataRow("Restaurante", "Comida y bebidas", "restaurante@gmail.com", "1111111111", DisplayName = "ActualizarNegocio_Restaurante")]
    [TestMethod]
    public async Task ActualizarNegocio_ConDatosValidos_DevuelveNoContent(string nombre, string descripcion, string correo, string telefono)
    {
        // Arrange
        var entrada = new ActualizarNegocioDto
        {
            Nombre = nombre,
            Descripcion = descripcion,
            Email = correo,
            Telefono = telefono
        };

        var actualizada = new NegocioDto
        {
            Id = 1,
            Nombre = nombre,
            Descripcion = descripcion,
            Email = correo,
            Telefono = telefono,
            Activo = true
        };

        _servicioMock
            .Setup(s => s.ActualizarNegocio(1, It.Is<ActualizarNegocioDto>(dto =>
                dto.Nombre == nombre &&
                dto.Descripcion == descripcion &&
                dto.Email == correo &&
                dto.Telefono == telefono)))
            .ReturnsAsync(actualizada);

        // Act
        var resultado = await _controller.ActualizarNegocio(1, entrada);

        // Assert
        var noContent = resultado as NoContentResult;
        Assert.IsNotNull(noContent);
        Assert.AreEqual(StatusCodes.Status204NoContent, noContent.StatusCode);

        _servicioMock.Verify(s => s.ActualizarNegocio(1, It.IsAny<ActualizarNegocioDto>()), Times.Once);
    }
    
    // --------------- PATCH -----------------
    /// <summary>
    /// Verifica que el controlador devuelve un resultado Ok cuando el negocio si existe y se actualiza parcialmente.
    /// </summary>
    [TestMethod]
    public async Task ParchearNegocio_SoloNombreValido_ActualizaYDevuelveNoContent()
    {
        // Arrange
        const int negocioId = 10;
        var patchDto = new PatchNegocioDto
        {
            Nombre = "  Nombre Nuevo  ",
            Descripcion = null,
            Email = null,
            Telefono = null,
            CoverImagenUrl = null
        };

        var dtoEsperado = new NegocioDto
        {
            Id = negocioId,
            Nombre = "Nombre Nuevo",
            Descripcion = "Descripción actual",
            Email = "actual@correo.com",
            Telefono = "4771112233",
            CoverImagenUrl = "covers/vieja.jpg"
        };

       
        _servicioMock
            .Setup(s => s.ParchearNegocio(negocioId, patchDto))
            .ReturnsAsync(dtoEsperado);

        // Act
        var resultado = await _controller.ParchearNegocio(negocioId, patchDto);

        // Assert
        var noContent = resultado as NoContentResult;
        Assert.IsNotNull(noContent);
        Assert.AreEqual(StatusCodes.Status204NoContent, noContent.StatusCode);
        _servicioMock.Verify(s => s.ParchearNegocio(negocioId, patchDto), Times.Once);
    }
    
    
        [TestMethod]
    public async Task ParchearNegocio_DatosValidos_ActualizaYDevuelveNoContent()
    {
        // Arrange
        const int negocioId = 10;
        var patchDto = new PatchNegocioDto
        {
            Nombre = "  Nombre Nuevo  ",
            Descripcion = "  Nueva descripción  ",
            Email = "nuevo@correo.com",
            Telefono = "4771112233",
        };

        var dtoEsperado = new NegocioDto
        {
            Id = negocioId,
            Nombre = "Nombre Nuevo",
            Descripcion = "Nueva descripción",
            Email = "nuevo@correo.com",
            Telefono = "4771112233",
        };
        
        _servicioMock
            .Setup(s => s.ParchearNegocio(negocioId, patchDto))
            .ReturnsAsync(dtoEsperado);

        // Act
        var resultado = await _controller.ParchearNegocio(negocioId, patchDto);

        // Assert
        var noContent = resultado as NoContentResult;
        Assert.IsNotNull(noContent);
        Assert.AreEqual(StatusCodes.Status204NoContent, noContent.StatusCode);
        // Verifica que el método ParchearNegocio fue llamado exactamente una vez con los parámetros correctos
        _servicioMock.Verify(s => s.ParchearNegocio(negocioId, patchDto), Times.Once);
    }
    
    [TestMethod]
    public async Task EliminarNegocio_CuandoSeElimina_DevuelveNoContent()
    {
        _servicioMock.Setup(s => s.EliminarNegocio(1)).Returns(Task.CompletedTask);

        var resultado = await _controller.EliminarNegocio(1);

        Assert.IsInstanceOfType<NoContentResult>(resultado);
        _servicioMock.Verify(s => s.EliminarNegocio(1), Times.Once);
    }
}