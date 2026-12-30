using ServiClose.DTOs.Categoria;
using ServiClose.DTOs.Negocio;

namespace ServiCloseTests.DTOs.Negocio;

[TestClass]
public class NegocioDtoTests
{
    /// <summary>
    /// Prueba que verifica que al crear una instancia de NegocioDto,
    /// las propiedades se inicializan con los valores por defecto esperados.
    /// </summary>
    [TestMethod]
    public void Constructor_ValoresPorDefecto_InicializaActivoEnTrue()
    {
        // Arrange & Act
        var dto = new NegocioDto();

        // Assert
        Assert.AreEqual(0, dto.Id);
        Assert.IsNull(dto.Nombre);
        Assert.IsNull(dto.Email);
        Assert.IsNull(dto.Descripcion);
        Assert.IsTrue(dto.Activo);
        Assert.IsNull(dto.Telefono);
        Assert.IsNull(dto.Website);
        Assert.IsNull(dto.CoverImagenUrl);
    }

    /// <summary>
    /// Prueba que verifica que al asignar valores a las propiedades de NegocioDto, estos se conservan correctamente.
    /// </summary>
    [TestMethod]
    public void Propiedades_AsignacionCompleta_ConservaValores()
    {
        // Arrange & Act
        var dto = new NegocioDto()
        {
            Id = 2,
            Nombre = "Hogar y Limpieza",
            Descripcion = "Productos y servicios para el hogar",
            Email = "info@hogar.com",
            Telefono = "1234567890",
            Website = "https://www.hogar.com",
            CoverImagenUrl = "https://www.hogar.com/cover.jpg",
            Activo = false
        };

        // Assert
        Assert.AreEqual(2, dto.Id);
        Assert.AreEqual("Hogar y Limpieza", dto.Nombre);
        Assert.AreEqual("Productos y servicios para el hogar", dto.Descripcion);
        Assert.AreEqual("info@hogar.com", dto.Email);
        Assert.AreEqual("1234567890", dto.Telefono);
        Assert.AreEqual("https://www.hogar.com", dto.Website);
        Assert.AreEqual("https://www.hogar.com/cover.jpg", dto.CoverImagenUrl);
        Assert.IsFalse(dto.Activo);
    }
}