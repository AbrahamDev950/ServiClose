using System.ComponentModel.DataAnnotations;
using ServiClose.DTOs.Negocio;

namespace ServiCloseTests.DTOs.Negocio;


[TestClass]
public class NegocioCategoriaDtoTests
{
    [TestMethod]
    public void Constructor_ValoresPorDefecto_InicializaPropiedadesEsperadas()
    {
        var dto = new NegocioCategoriaDto();

        Assert.AreEqual(0, dto.Id);
        Assert.IsNull(dto.Nombre);
        Assert.IsNull(dto.Descripcion);
        Assert.IsNull(dto.CoverImagenUrl);
        Assert.IsTrue(dto.Activo);
    }

    [TestMethod]
    public void Propiedades_AsignacionCompleta_ConservaValores()
    {
        var dto = new NegocioCategoriaDto
        {
            Id = 7,
            Nombre = "Taller Mecánico",
            Descripcion = "Reparación y mantenimiento",
            CoverImagenUrl = "https://cdn.example.com/taller.jpg",
            Activo = false
        };

        Assert.AreEqual(7, dto.Id);
        Assert.AreEqual("Taller Mecánico", dto.Nombre);
        Assert.AreEqual("Reparación y mantenimiento", dto.Descripcion);
        Assert.AreEqual("https://cdn.example.com/taller.jpg", dto.CoverImagenUrl);
        Assert.IsFalse(dto.Activo);
    }

    [TestMethod]
    public void Propiedades_CoverImagenUrlNula_SeConservaComoNulo()
    {
        var dto = new NegocioCategoriaDto
        {
            Nombre = "Farmacia",
            Descripcion = "Medicamentos",
            CoverImagenUrl = null
        };

        Assert.IsNull(dto.CoverImagenUrl);
    }
}