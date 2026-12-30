using Microsoft.VisualStudio.TestTools.UnitTesting;
using ServiClose.DTOs.Categoria;
using ServiClose.DTOs.Negocio;

namespace ServiCloseTests.DTOs.Categoria;

/// <summary>
/// Clase de pruebas unitarias para la clase CategoriaDetalleDto.
/// Se verifica que las propiedades se inicialicen correctamente y que los valores asignados se conserven adecuadamente.
/// </summary>
[TestClass]
public class CategoriaDetalleDtoTests
{
    /// <summary>
    /// Prueba que verifica que al crear una instancia de CategoriaDetalleDto, las propiedades se inicializan con los valores por defecto esperados.
    /// </summary>
    [TestMethod]
    public void Constructor_ValoresPorDefecto_InicializaColeccionYActivoEnTrue()
    {
        // Arrange & Act
        var dto = new CategoriaDetalleDto();

        // Assert
        Assert.AreEqual(0, dto.Id);
        Assert.IsNull(dto.Nombre);
        Assert.IsNull(dto.Descripcion);
        Assert.IsTrue(dto.Activo);
        Assert.IsNotNull(dto.Negocios);
        Assert.IsEmpty(dto.Negocios);
    }
    
    /// <summary>
    /// Prueba que verifica que al asignar valores a las propiedades de CategoriaDetalleDto, estos se conservan correctamente.
    /// </summary>
    [TestMethod]
    public void Propiedades_AsignacionCompleta_ConservaValoresYNegociosAsociados()
    {
        // Arrange
        var negocios = new List<NegocioCategoriaDto>
        {
            new() { Id = 1, Nombre = "Taller Mecánico", Descripcion = "Reparación de vehículos", Activo = true },
            new() { Id = 2, Nombre = "Vulcanizadora", Descripcion = "Servicios de llantas", Activo = false }
        };

        // Act
        var dto = new CategoriaDetalleDto
        {
            Id = 3,
            Nombre = "Automotriz",
            Descripcion = "Talleres, vulcanizadoras y refaccionarias",
            Activo = false,
            Negocios = negocios
        };

        // Assert
        Assert.AreEqual(3, dto.Id);
        Assert.AreEqual("Automotriz", dto.Nombre);
        Assert.AreEqual("Talleres, vulcanizadoras y refaccionarias", dto.Descripcion);
        Assert.IsFalse(dto.Activo);
        Assert.AreSame(negocios, dto.Negocios);
        Assert.HasCount(2, dto.Negocios);
    }
}