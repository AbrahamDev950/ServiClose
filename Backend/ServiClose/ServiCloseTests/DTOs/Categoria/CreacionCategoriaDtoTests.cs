using System.ComponentModel.DataAnnotations;
using ServiClose.DTOs.Categoria;
namespace ServiCloseTests.DTOs.Categoria;

[TestClass]
public class CreacionCategoriaDtoTests
{
    /// <summary>
    /// Valida un objeto DTO utilizando las anotaciones de validación de datos.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    private static List<ValidationResult> Validar(object dto)
    {
        var resultados = new List<ValidationResult>();
        Validator.TryValidateObject(dto, new ValidationContext(dto), resultados, validateAllProperties: true);
        return resultados;
    }
    private static bool TieneErrorEn(List<ValidationResult> errores, string propiedad) =>
        errores.Any(e => e.MemberNames.Contains(propiedad));

    // ---------------- Happy Path ----------------
    [TestMethod]
    [DataRow("Comida", "Restaurantes")]
    [DataRow("Transporte", "Servicios de transporte")]
    [DataRow("Salud", "Servicios médicos")]
    public void Validar_ConTodosLosCampos_NoDevuelveErrores(string nombre, string descripcion)
    {
        var dto = new CreacionCategoriaDto{ Nombre = nombre, Descripcion = descripcion };
        var errores = Validar(dto);

        Assert.IsEmpty(errores);
        Assert.AreEqual(dto.Nombre, nombre);
        Assert.AreEqual(dto.Descripcion, descripcion);
    }

    // --------------   Descripción  ----------
    [TestMethod]
    [DataRow("Comida", null!)]
    [DataRow("Transporte", "   ")]
    [DataRow("Salud", "")]
    [DataRow("Comida", "     Restaurantes locales")]
    [DataRow("Comida", "Restaurantes locales     ")]
    [DataRow("Salud", "     Servicios médicos     ")]
    [DataRow("Salud", "Servicios     médicos")]
    [DataRow("Salud", "Servicios médicos ")]
    [DataRow("Salud", " Servicios médicos")]
    public void Validar_DescripcionConEspaciosOVacia_DevuelveErrorEnDescripcion(string nombre, string descripcion)
    {
        var dto = new CreacionCategoriaDto { Nombre = nombre, Descripcion = descripcion };
        var errores = Validar(dto);

        Assert.IsTrue(errores.Any(e => e.MemberNames.Contains(nameof(CreacionCategoriaDto.Descripcion))));
    }

    [TestMethod]
    [DataRow(9, true)]    // menor al mínimo
    [DataRow(300, false)]  // límite válido
    [DataRow(10, false)] // límite válido
    [DataRow(301, true)]  // excede el máximo
    public void Validar_LongitudDeDescripcion(int longitud, bool esperaError)
    {
        var errores = Validar(new CreacionCategoriaDto { Descripcion = new string('a', longitud) });
        Assert.AreEqual(esperaError, TieneErrorEn(errores, nameof(CreacionCategoriaDto.Descripcion)));
    }

    [TestMethod]
    [DataRow("", "Restaurantes locales")]
    [DataRow("   ", "Restaurantes locales")]
    [DataRow(null!, "Restaurantes locales")]
    [DataRow("  Comida", "Restaurantes locales")]
    [DataRow("Comida  ", "Restaurantes locales")]
    [DataRow("  Comida  ", "Restaurantes locales")]
    [DataRow("Com    ida ", "Restaurantes locales")]
    public void Validar_NombreConEspaciosOVacio_DevuelveErrorEnNombre(string nombre, string descripcion)
    {
        var dto = new CreacionCategoriaDto { Nombre = nombre, Descripcion = descripcion };
        var errores = Validar(dto);

        Assert.IsTrue(errores.Any(e => e.MemberNames.Contains(nameof(CreacionCategoriaDto.Nombre))));
    }
    
    [TestMethod]
    [DataRow(50, false)] // límite válido
    [DataRow(51, true)]  // excede el máximo
    [DataRow(0, true)]   // menor al mínimo
    [DataRow(3, false)]  // límite válido
    public void Validar_LongitudDeNombre(int longitud, bool esperaError)
    {
        var errores = Validar(new CreacionCategoriaDto { Nombre = new string('a', longitud) });
        Assert.AreEqual(esperaError, TieneErrorEn(errores, nameof(CreacionCategoriaDto.Nombre)));
    }
}