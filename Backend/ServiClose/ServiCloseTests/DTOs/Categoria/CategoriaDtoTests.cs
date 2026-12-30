using Microsoft.VisualStudio.TestTools.UnitTesting;
using ServiClose.DTOs.Categoria;

namespace ServiCloseTests.DTOs.Categoria;

/// <summary>
/// Clase de pruebas unitarias para la clase CategoriaDto.
/// </summary>
[TestClass]
public class CategoriaDtoTests
{
    /// <summary>
    /// Prueba que verifica que al crear una instancia de CategoriaDto,
    /// las propiedades se inicializan con los valores por defecto esperados.
    /// </summary>
    [TestMethod]
    public void Constructor_ValoresPorDefecto_InicializaActivoEnTrue()
    {
        // Arrange & Act
        var dto = new CategoriaDto();

        // Assert
        Assert.AreEqual(0, dto.Id);
        Assert.IsNull(dto.Nombre);
        Assert.IsNull(dto.Descripcion);
        Assert.IsTrue(dto.Activo);
    }

    /// <summary>
    /// Prueba que verifica que al asignar valores a las propiedades de CategoriaDto, estos se conservan correctamente.
    /// </summary>
    [TestMethod]
    public void Propiedades_AsignacionCompleta_ConservaValores()
    {
        // Arrange & Act
        var dto = new CategoriaDto
        {
            Id = 2,
            Nombre = "Hogar y Limpieza",
            Descripcion = "Productos y servicios para el hogar",
            Activo = false
        };

        // Assert
        Assert.AreEqual(2, dto.Id);
        Assert.AreEqual("Hogar y Limpieza", dto.Nombre);
        Assert.AreEqual("Productos y servicios para el hogar", dto.Descripcion);
        Assert.IsFalse(dto.Activo);
    }
}