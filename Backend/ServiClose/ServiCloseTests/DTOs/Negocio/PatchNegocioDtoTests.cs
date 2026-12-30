using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Moq;
using ServiClose.DTOs.Negocio;

namespace ServiCloseTests.DTOs.Negocio;

[TestClass]
public class PatchNegocioDtoTests
{
    private static List<ValidationResult> Validar(PatchNegocioDto dto)
    {
        var resultados = new List<ValidationResult>();
        Validator.TryValidateObject(dto, new ValidationContext(dto), resultados, validateAllProperties: true);
        return resultados;
    }

    private static bool TieneErrorEn(List<ValidationResult> errores, string propiedad) =>
        errores.Any(e => e.MemberNames.Contains(propiedad));

    [TestMethod]
    public void Constructor_ValoresPorDefecto_TodasLasPropiedadesNulas()
    {
        var dto = new PatchNegocioDto();

        Assert.IsNull(dto.Nombre);
        Assert.IsNull(dto.Descripcion);
        Assert.IsNull(dto.Email);
        Assert.IsNull(dto.Telefono);
        Assert.IsNull(dto.Activo);
        Assert.IsNull(dto.Website);
        Assert.IsNull(dto.CoverImagenUrl);
    }

    [TestMethod]
    public void Propiedades_AsignacionCompleta_ConservaValores()
    {
        var cover = Mock.Of<IFormFile>();
        var dto = new PatchNegocioDto
        {
            Nombre = "Taller Express",
            Descripcion = "Reparación de vehículos",
            Email = "contacto@taller.com",
            Telefono = "+52 477 123 4567",
            Activo = false,
            Website = "https://taller.example.com",
            CoverImagenUrl = cover
        };

        Assert.AreEqual("Taller Express", dto.Nombre);
        Assert.AreEqual("Reparación de vehículos", dto.Descripcion);
        Assert.AreEqual("contacto@taller.com", dto.Email);
        Assert.AreEqual("+52 477 123 4567", dto.Telefono);
        Assert.IsFalse(dto.Activo);
        Assert.AreEqual("https://taller.example.com", dto.Website);
        Assert.AreSame(cover, dto.CoverImagenUrl);
    }

    [TestMethod]
    public void Validar_ConTodosLosCamposNulos_NoDevuelveErrores()
    {
        var errores = Validar(new PatchNegocioDto());

        Assert.IsEmpty(errores);
    }

    [TestMethod]
    [DataRow("Taller")]
    [DataRow("Taller Express")]
    [DataRow("Álvaro Gómez")]
    public void Validar_ConNombreValido_NoDevuelveErrores(string nombre)
    {
        var errores = Validar(new PatchNegocioDto { Nombre = nombre });

        Assert.IsFalse(TieneErrorEn(errores, nameof(PatchNegocioDto.Nombre)));
    }

    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow(" Taller")]
    [DataRow("Taller ")]
    [DataRow("Taller  Express")]
    [DataRow("Taller\tExpress")]
    public void Validar_ConNombreInvalido_DevuelveErrorEnNombre(string nombre)
    {
        var errores = Validar(new PatchNegocioDto { Nombre = nombre });

        Assert.IsTrue(TieneErrorEn(errores, nameof(PatchNegocioDto.Nombre)));
    }

    [TestMethod]
    [DataRow(1, false)]
    [DataRow(100, false)]
    [DataRow(101, true)]
    public void Validar_LongitudDeNombre(int longitud, bool esperaError)
    {
        var errores = Validar(new PatchNegocioDto { Nombre = new string('a', longitud) });

        Assert.AreEqual(esperaError, TieneErrorEn(errores, nameof(PatchNegocioDto.Nombre)));
    }

    [TestMethod]
    [DataRow("Reparación")]
    [DataRow("Reparación de vehículos 24 horas")]
    [DataRow("Taller 123")]
    public void Validar_ConDescripcionValida_NoDevuelveErrores(string descripcion)
    {
        var errores = Validar(new PatchNegocioDto { Descripcion = descripcion });

        Assert.IsFalse(TieneErrorEn(errores, nameof(PatchNegocioDto.Descripcion)));
    }

    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow(" Reparación")]
    [DataRow("Reparación ")]
    [DataRow("Reparación  de vehículos")]
    [DataRow("Reparación <especializada>")]
    public void Validar_ConDescripcionInvalida_DevuelveErrorEnDescripcion(string descripcion)
    {
        var errores = Validar(new PatchNegocioDto { Descripcion = descripcion });

        Assert.IsTrue(TieneErrorEn(errores, nameof(PatchNegocioDto.Descripcion)));
    }

    [TestMethod]
    [DataRow(1, false)]
    [DataRow(500, false)]
    [DataRow(501, true)]
    public void Validar_LongitudDeDescripcion(int longitud, bool esperaError)
    {
        var errores = Validar(new PatchNegocioDto { Descripcion = new string('a', longitud) });

        Assert.AreEqual(esperaError, TieneErrorEn(errores, nameof(PatchNegocioDto.Descripcion)));
    }

    [TestMethod]
    [DataRow("contacto@taller.com")]
    [DataRow("usuario.apellido+test@dominio.com.mx")]
    public void Validar_ConEmailValido_NoDevuelveErrores(string email)
    {
        var errores = Validar(new PatchNegocioDto { Email = email });

        Assert.IsFalse(TieneErrorEn(errores, nameof(PatchNegocioDto.Email)));
    }

    [TestMethod]
    [DataRow("correo-no-valido")]
    [DataRow("usuario@dominio")]
    [DataRow("usuario@dominio.c")]
    [DataRow("@dominio.com")]
    public void Validar_ConEmailInvalido_DevuelveErrorEnEmail(string email)
    {
        var errores = Validar(new PatchNegocioDto { Email = email });

        Assert.IsTrue(TieneErrorEn(errores, nameof(PatchNegocioDto.Email)));
    }

    [TestMethod]
    [DataRow("4771234567")]
    [DataRow("+52 477 123 4567")]
    [DataRow("(477) 123-4567")]
    [DataRow("+1.555.123.4567")]
    public void Validar_ConTelefonoValido_NoDevuelveErrores(string telefono)
    {
        var errores = Validar(new PatchNegocioDto { Telefono = telefono });

        Assert.IsFalse(TieneErrorEn(errores, nameof(PatchNegocioDto.Telefono)));
    }

    [TestMethod]
    [DataRow("123456")]
    [DataRow("1234567890123456")]
    [DataRow("abc1234567")]
    [DataRow("+")]
    public void Validar_ConTelefonoInvalido_DevuelveErrorEnTelefono(string telefono)
    {
        var errores = Validar(new PatchNegocioDto { Telefono = telefono });

        Assert.IsTrue(TieneErrorEn(errores, nameof(PatchNegocioDto.Telefono)));
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void Validar_ConActivoDefinido_NoDevuelveErrores(bool activo)
    {
        var errores = Validar(new PatchNegocioDto { Activo = activo });

        Assert.IsEmpty(errores);
    }

    [TestMethod]
    public void Validar_ConMultiplesCamposInvalidos_DevuelveErroresEnSusPropiedades()
    {
        var errores = Validar(new PatchNegocioDto
        {
            Nombre = " Taller",
            Descripcion = " Reparación",
            Email = "correo-invalido",
            Telefono = "123"
        });

        Assert.IsTrue(TieneErrorEn(errores, nameof(PatchNegocioDto.Nombre)));
        Assert.IsTrue(TieneErrorEn(errores, nameof(PatchNegocioDto.Descripcion)));
        Assert.IsTrue(TieneErrorEn(errores, nameof(PatchNegocioDto.Email)));
        Assert.IsTrue(TieneErrorEn(errores, nameof(PatchNegocioDto.Telefono)));
    }
}