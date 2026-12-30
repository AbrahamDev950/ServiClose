using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Primitives;
using Moq;
using ServiClose.DTOs.Negocio;
using ServiClose.Helpers;

namespace ServiCloseTests.DTOs.Negocio;

[TestClass]
public class ActualizarNegocioDtoTests
{
    private static IList<ValidationResult> ValidarModelo(object modelo)
    {
        var resultados = new List<ValidationResult>();
        var contexto = new ValidationContext(modelo, serviceProvider: null, items: null);
        Validator.TryValidateObject(modelo, contexto, resultados, validateAllProperties: true);
        return resultados;
    }

    /// <summary>
    /// Crea un objeto ActualizarNegocioDto válido para las pruebas.
    /// </summary>
    /// <returns></returns>
    private static ActualizarNegocioDto CrearDtoValido() => new()
    {
        Nombre = "Vulcanizadora El Paso",
        Descripcion = "Reparación de llantas y alineación automotriz",
        Email = "contacto@vulcanizadora.com",
        Telefono = "+52 477 123 4567",
        Activo = true,
        Website = "https://vulcanizadora.example.com",
        CoverImagenUrl = Mock.Of<IFormFile>(),
        CategoriaIds = [1]
    };

    // ---------------- Happy Path ----------------
    [TestMethod]
    public void Validacion_ConDatosValidos_NoDevuelveErrores()
    {
        // Arrange
        var dto = CrearDtoValido();

        // Act
        var resultados = ValidarModelo(dto);

        // Assert
        Assert.HasCount(0, resultados);
    }

    [TestMethod]
    public void Validacion_ConCamposOpcionalesEnNull_NoDevuelveErrores()
    {
        // Arrange
        var dto = CrearDtoValido();
        dto.Website = null;
        dto.CoverImagenUrl = null;

        // Act
        var resultados = ValidarModelo(dto);

        // Assert
        Assert.HasCount(0, resultados);
    }

    [TestMethod]
    public void Validacion_CategoriaIdsVacio_DevuelveError()
    {
        var dto = CrearDtoValido();
        dto.CategoriaIds = [];

        var resultados = ValidarModelo(dto);

        Assert.IsTrue(resultados.Any(r =>
            r.MemberNames.Contains(nameof(ActualizarNegocioDto.CategoriaIds)) &&
            r.ErrorMessage == "Debe seleccionar al menos una categoría."));
    }

    [TestMethod]
    public void Validacion_CategoriaIdsNulo_DevuelveError()
    {
        var dto = CrearDtoValido();
        dto.CategoriaIds = null!;

        var resultados = ValidarModelo(dto);

        Assert.IsTrue(resultados.Any(r =>
            r.MemberNames.Contains(nameof(ActualizarNegocioDto.CategoriaIds))));
    }

    [TestMethod]
    public async Task TypeBinder_CategoriaIdsEnFormatoJson_BindeaListaDeEnteros()
    {
        var valueProvider = new QueryStringValueProvider(
            BindingSource.Query,
            new QueryCollection(new Dictionary<string, StringValues>
            {
                [nameof(ActualizarNegocioDto.CategoriaIds)] = new StringValues("[1,2,3]")
            }),
            CultureInfo.InvariantCulture);
        var actionContext = new ActionContext(
            new DefaultHttpContext(),
            new RouteData(),
            new ActionDescriptor(),
            new ModelStateDictionary());
        var metadata = new EmptyModelMetadataProvider().GetMetadataForType(typeof(List<int>));
        var bindingContext = DefaultModelBindingContext.CreateBindingContext(
            actionContext,
            valueProvider,
            metadata,
            bindingInfo: null,
            modelName: nameof(ActualizarNegocioDto.CategoriaIds));

        await new TypeBinder().BindModelAsync(bindingContext);

        Assert.IsTrue(bindingContext.Result.IsModelSet);
        var categoriaIds = bindingContext.Result.Model as List<int>;
        Assert.IsNotNull(categoriaIds);
        CollectionAssert.AreEqual(new[] { 1, 2, 3 }, categoriaIds);
    }

    [DataRow("  Vulcanizadora", DisplayName = "Nombre_EspacioAlInicio_Invalido")]
    [DataRow("Vulcanizadora  ", DisplayName = "Nombre_EspacioAlFinal_Invalido")]
    [DataRow("Vulcanizadora  Express", DisplayName = "Nombre_EspaciosConsecutivos_Invalido")]
    [DataRow("<Vulcanizadora  3xpre$s!.>;", DisplayName = "Nombre_CaracteresEspeciales_Invalido")]
    [TestMethod]
    public void Validacion_NombreConErrores_DevuelveErrorDeExpresionRegular(string nombreInvalido)
    {
        // Arrange
        var dto = CrearDtoValido();
        dto.Nombre = nombreInvalido;

        // Act
        var resultados = ValidarModelo(dto);

        // Assert
        Assert.HasCount(1, resultados);
        Assert.IsTrue(resultados.Any(r =>
            r.MemberNames.Contains(nameof(ActualizarNegocioDto.Nombre)) &&
            r.ErrorMessage == "El nombre no puede tener espacios al inicio, al final ni espacios consecutivos."));
    }

    [DataRow("correo-no-valido", DisplayName = "Email_SinFormatoValido_Invalido")]
    [DataRow("usuario@dominio", DisplayName = "Email_SinDominioCompleto_Invalido")]
    [DataRow("usuario.com", DisplayName = "Email_SinDominioCompleto_Invalido")]
    [DataRow("usuario", DisplayName = "Email_SinDominioCompleto_Invalido")]
    [TestMethod]
    public void Validacion_EmailInvalido_DevuelveErrorDeCorreo(string emailInvalido)
    {
        // Arrange
        var dto = CrearDtoValido();
        dto.Email = emailInvalido;

        // Act
        var resultados = ValidarModelo(dto);

        // Assert
        Assert.IsTrue(resultados.Any(r =>
            r.MemberNames.Contains(nameof(ActualizarNegocioDto.Email)) &&
            r.ErrorMessage == "El correo electrónico no es válido."));
    }

    [DataRow("abc123", DisplayName = "Telefono_ConLetras_Invalido")]
    [DataRow("12", DisplayName = "Telefono_DemasiadoCorto_Invalido")]
    [DataRow("12345678901234567890", DisplayName = "Telefono_DemasiadoLargo_Invalido")]
    [DataRow("<>!@#$%*()", DisplayName = "Telefono_ConCaracteresEspeciales_Invalido")]
    [TestMethod]
    public void Validacion_TelefonoInvalido_DevuelveErrorDeFormato(string telefonoInvalido)
    {
        // Arrange
        var dto = CrearDtoValido();
        dto.Telefono = telefonoInvalido;

        // Act
        var resultados = ValidarModelo(dto);

        // Assert
        Assert.IsTrue(resultados.Any(r =>
            r.MemberNames.Contains(nameof(ActualizarNegocioDto.Telefono)) &&
            r.ErrorMessage == "El número de teléfono no es válido."));
    }

    [DataRow("  Descripción", DisplayName = "Descripcion_EspacioAlInicio_Invalido")]
    [DataRow("Descripción  ", DisplayName = "Descripcion_EspacioAlFinal_Invalido")]
    [DataRow("Descripción   detallada", DisplayName = "Descripcion_EspaciosConsecutivos_Invalido")]
    [DataRow("<D3scr!pci()n detallada>", DisplayName = "Descripcion_CaracteresEspeciales_Invalido")]
    [DataRow("   ", DisplayName = "Descripcion_SoloEspacios_Invalido")]
    [DataRow("", DisplayName = "Descripcion_Vacia_Invalido")]
    [DataRow(null, DisplayName = "Descripcion_Nula_Invalido")]
    [TestMethod]
    public void Validacion_DescripcionExcedeLimite_DevuelveErrorDeLongitud(string descripcionInvalida)
    {
        // Arrange
        var dto = CrearDtoValido();
        dto.Descripcion = descripcionInvalida;
        // Act
        var resultados = ValidarModelo(dto);

        // Assert
        Assert.IsTrue(resultados.Any(r =>
            r.MemberNames.Contains(nameof(ActualizarNegocioDto.Descripcion)) &&
            r.ErrorMessage == "La descripción del negocio debe tener entre 1 y 500 caracteres."));
    }
    
}