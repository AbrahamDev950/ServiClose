using System.ComponentModel.DataAnnotations;
using ServiClose.DTOs;

namespace ServiCloseTests.DTOs;

/// <summary>
/// Clase de pruebas unitarias para el DTO PatchCategoriaDto.
/// </summary>
[TestClass]
public class PatchCategoriaDtoTests
{
    private static List<ValidationResult> Validar(PatchCategoriaDto dto)
    {
        var resultados = new List<ValidationResult>();
        Validator.TryValidateObject(dto, new ValidationContext(dto), resultados, validateAllProperties: true);
        return resultados;
    }

    private static bool TieneErrorEn(List<ValidationResult> errores, string propiedad) =>
        errores.Any(e => e.MemberNames.Contains(propiedad));
    

    [TestMethod]
    public void Validar_ConTodoNulo_NoDevuelveErrores()
    {
        var errores = Validar(new PatchCategoriaDto());

        Assert.AreEqual(0, errores.Count);
    }

    [TestMethod]
    public void Validar_SoloConActivo_NoDevuelveErrores()
    {
        var errores = Validar(new PatchCategoriaDto { Activo = false });

        Assert.AreEqual(0, errores.Count);
    }

    [TestMethod]
    public void Validar_ConNombreValido_NoDevuelveErrores()
    {
        var errores = Validar(new PatchCategoriaDto { Nombre = "Comida rápida" });

        Assert.AreEqual(0, errores.Count);
    }

    [TestMethod]
    [DataRow(" Comida")]       // espacio al inicio
    [DataRow("Comida ")]       // espacio al final
    [DataRow("Comida  rápida")] // espacios consecutivos
    [DataRow("Comida\trápida")] // tabulador en lugar de espacio
    [DataRow("   ")]           // solo espacios
    public void Validar_ConNombreConEspaciosInvalidos_DevuelveErrorEnNombre(string nombre)
    {
        var errores = Validar(new PatchCategoriaDto { Nombre = nombre });

        Assert.IsTrue(TieneErrorEn(errores, nameof(PatchCategoriaDto.Nombre)));
    }

    [TestMethod]
    [DataRow("ab")]
    [DataRow("abc")] // 3 caracteres, límite válido
    public void Validar_NombreEnLimiteInferior(string nombre)
    {
        var errores = Validar(new PatchCategoriaDto { Nombre = nombre });

        Assert.AreEqual(nombre.Length < 3, TieneErrorEn(errores, nameof(PatchCategoriaDto.Nombre)));
    }

    [TestMethod]
    [DataRow(50, false)] // límite válido
    [DataRow(51, true)]  // excede el máximo
    [DataRow(2, true)]   // menor al mínimo
    [DataRow(3, false)]  // límite válido
    public void Validar_NombreEnLimiteSuperior(int longitud, bool esperaError)
    {
        var errores = Validar(new PatchCategoriaDto { Nombre = new string('a', longitud) });

        Assert.AreEqual(esperaError, TieneErrorEn(errores, nameof(PatchCategoriaDto.Nombre)));
    }
    

    [TestMethod]
    public void Validar_ConDescripcionValida_NoDevuelveErrores()
    {
        var errores = Validar(new PatchCategoriaDto { Descripcion = "Restaurantes y puestos de comida" });

        Assert.AreEqual(0, errores.Count);
    }

    [TestMethod]
    [DataRow(9, true)]    // menor al mínimo
    [DataRow(10, false)]  // límite válido
    [DataRow(300, false)] // límite válido
    [DataRow(301, true)]  // excede el máximo
    public void Validar_LongitudDeDescripcion(int longitud, bool esperaError)
    {
        var errores = Validar(new PatchCategoriaDto { Descripcion = new string('a', longitud) });

        Assert.AreEqual(esperaError, TieneErrorEn(errores, nameof(PatchCategoriaDto.Descripcion)));
    }

    [TestMethod]
    [DataRow(" Descripción larga")]
    [DataRow("Descripción larga ")]
    [DataRow("Descripción  larga")]
    public void Validar_ConDescripcionConEspaciosInvalidos_DevuelveErrorEnDescripcion(string descripcion)
    {
        var errores = Validar(new PatchCategoriaDto { Descripcion = descripcion });

        Assert.IsTrue(TieneErrorEn(errores, nameof(PatchCategoriaDto.Descripcion)));
    }


    [TestMethod]
    public void Validar_ConNombreInvalidoYDescripcionValida_SoloFallaNombre()
    {
        var errores = Validar(new PatchCategoriaDto
        {
            Nombre = " mal",
            Descripcion = "Descripción totalmente válida"
        });

        Assert.IsTrue(TieneErrorEn(errores, nameof(PatchCategoriaDto.Nombre)));
        Assert.IsFalse(TieneErrorEn(errores, nameof(PatchCategoriaDto.Descripcion)));
    }
}