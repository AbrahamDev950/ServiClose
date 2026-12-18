
using System.ComponentModel.DataAnnotations;
using ServiClose.Validaciones;

namespace ServiCloseTests.Validaciones;

[TestClass]
public class LongitudNormalizadaAttributeTests
{
    private readonly LongitudNormalizadaAttribute _attribute =
        new LongitudNormalizadaAttribute(3, 50);

    private ValidationResult? Validar(object? value)
    {
        var context = new ValidationContext(new TestModel())
        {
            MemberName = nameof(TestModel.Nombre),
            DisplayName = "Nombre"
        };

        return _attribute.GetValidationResult(value, context);
    }

    [TestMethod]
    public void IsValid_LongitudDentroDelRango_ReturnsSuccess()
    {
        var result = Validar("Servicio");

        Assert.IsNull(result);
    }

    [TestMethod]
    public void IsValid_LongitudIgualAlMinimo_ReturnsSuccess()
    {
        var result = Validar("ABC");

        Assert.IsNull(result);

    }

    [TestMethod]
    public void IsValid_LongitudIgualAlMaximo_ReturnsSuccess()
    {
        var result = Validar("ABCDEFGHIJ");

        Assert.IsNull(result);
    }

    [TestMethod]
    public void IsValid_LongitudMenorAlMinimo_ReturnsError()
    {
        var result = Validar("AB");

        Assert.IsNotNull(result);
        Assert.AreEqual(
            "Nombre debe tener entre 3 y 50 caracteres (sin contar espacios sobrantes).",
            result.ErrorMessage);
    }

    [TestMethod]
    public void IsValid_LongitudMayorAlMaximo_ReturnsError()
    {
        var result = Validar("ABCDEFGHIJKLMNOPQRSTUVWXYZABCDEFGHIJKLMNOPQRSTUVWXYZABC");

        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void IsValid_EspaciosAlInicioYFinal_NormalizesText()
    {
        var result = Validar("  ABC  ");

        Assert.IsNull(result);
    }

    [TestMethod]
    public void IsValid_EspaciosInternosMultiples_NormalizesText()
    {
        var result = Validar("AB   CD");

        Assert.IsNull(result);
    }

    [TestMethod]
    public void IsValid_SoloEspacios_ReturnsError()
    {
        var result = Validar("   ");

        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void IsValid_NullValue_ReturnsSuccess()
    {
        var result = Validar(null);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void IsValid_NonStringValue_ReturnsSuccess()
    {
        var result = Validar(123);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void IsValid_CustomErrorMessage_ReturnsCustomMessage()
    {
        var attribute = new LongitudNormalizadaAttribute(3, 10)
        {
            ErrorMessage = "La longitud del nombre no es válida."
        };

        var context = new ValidationContext(new TestModel())
        {
            MemberName = nameof(TestModel.Nombre),
            DisplayName = "Nombre"
        };

        var result = attribute.GetValidationResult("AB", context);

        Assert.IsNotNull(result);
        Assert.AreEqual(
            "La longitud del nombre no es válida.",
            result.ErrorMessage);
    }

    private class TestModel
    {
        public string? Nombre { get; set; }
    }
}
