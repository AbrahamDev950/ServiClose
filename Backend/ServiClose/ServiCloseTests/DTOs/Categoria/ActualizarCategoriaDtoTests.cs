using System.ComponentModel.DataAnnotations;
using ServiClose.DTOs.Categoria;

namespace ServiCloseTests.DTOs.Categoria;

[TestClass]
public class ActualizarCategoriaDtoTests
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
    [DataRow("Comida", "Restaurantes", true)]
    [DataRow("Transporte", "Servicios de transporte", true)]
    [DataRow("Salud", "Servicios médicos", false)]
    [DataRow("Comida Gourmet", "Alta calidad de comida", false)]
    public void Validar_ConTodosLosCampos_NoDevuelveErrores(string nombre, string descripcion, bool activo)
    {
        var dto = new ActualizarCategoriaDto { Nombre = nombre, Descripcion = descripcion, Activo = true };
        var errores = Validar(dto);

        Assert.IsEmpty(errores);
        Assert.AreEqual(dto.Nombre, nombre);
        Assert.AreEqual(dto.Descripcion, descripcion);
    }

    // --------------   Descripción  ----------
    [TestMethod]
    [DataRow("Comida", null!, true)]
    [DataRow("Transporte", "   ", false)]
    [DataRow("Salud", "", true)]
    public void Validar_SinDescripcion_DevuelveErrorEnDescripcion(string nombre, string descripcion, bool activo)
    {
        var dto = new ActualizarCategoriaDto { Nombre = nombre, Descripcion = descripcion, Activo = activo };
        var errores = Validar(dto);

        Assert.IsTrue(errores.Any(e => e.MemberNames.Contains(nameof(ActualizarCategoriaDto.Descripcion))));
    }

    [TestMethod]
    [DataRow("Comida", "     Restaurantes locales", true)]
    [DataRow("Comida", "Restaurantes locales     ", false)]
    [DataRow("Salud", "     Servicios médicos     ", true)]
    [DataRow("Salud", "Servicios     médicos", false)]
    [DataRow("Salud", "Servicios médicos ", true)]
    [DataRow("Salud", " Servicios médicos", false)]
    public void Validar_DescripcionConEspacios_DevuelveErrorEnDescripcion(string nombre, string descripcion,
        bool activo)
    {
        var dto = new ActualizarCategoriaDto { Nombre = nombre, Descripcion = descripcion, Activo = activo };
        var errores = Validar(dto);
        Assert.IsTrue(errores.Any(e => e.MemberNames.Contains(nameof(ActualizarCategoriaDto.Descripcion))));
    }
    
    
    [TestMethod]
    [DataRow(9, true)]    // menor al mínimo
    [DataRow(10, false)]  // límite válido
    [DataRow(300, false)] // límite válido
    [DataRow(301, true)]  // excede el máximo
    public void Validar_LongitudDeDescripcion(int longitud, bool esperaError)
    {
        var errores = Validar(new ActualizarCategoriaDto { Descripcion = new string('a', longitud) });
        Assert.AreEqual(esperaError, TieneErrorEn(errores, nameof(ActualizarCategoriaDto.Descripcion)));
    }
    
    
    // --------------   Nombre  ----------
    
    [TestMethod]
    [DataRow("", "Restaurantes locales", true)]
    [DataRow("   ", "Restaurantes locales", false)]
    [DataRow(null!, "Restaurantes locales", true)]
    [DataRow("Comida ", "Restaurantes locales", true)]
    [DataRow(" Comida", "Restaurantes locales", false)]
    [DataRow("  Comida  ", "Restaurantes locales", true)]
    [DataRow("Com   ida", "Restaurantes locales", true)]
    public void Validar_NombreConEspaciosOVacio_DevuelveErrorEnNombre(string nombre, string descripcion, bool activo)
    {
        var dto = new ActualizarCategoriaDto { Nombre = nombre, Descripcion = descripcion, Activo = activo };
        var errores = Validar(dto);
        Assert.IsTrue(errores.Any(e => e.MemberNames.Contains(nameof(ActualizarCategoriaDto.Nombre))));
    }
    
    [TestMethod]
    [DataRow(50, false)] // límite válido
    [DataRow(51, true)]  // excede el máximo
    [DataRow(3, false)]  // límite válido
    [DataRow(2, true)]   // menor al mínimo
    public void Validar_NombreEnLimiteSuperior(int longitud, bool esperaError)
    {
        var errores = Validar(new ActualizarCategoriaDto { Nombre = new string('a', longitud) });

        Assert.AreEqual(esperaError, TieneErrorEn(errores, nameof(ActualizarCategoriaDto.Nombre)));
    }
}