using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Primitives;
using ServiClose.DTOs.Categoria;
using ServiClose.DTOs.Negocio;
using ServiClose.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ServiCloseTests.DTOs.Negocio;
[TestClass]
public class CreacionNegocioDtoTests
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
    [DataRow("Vulcanizadora", "Reparación de llantas", "Vulcanizadora@gmail.com", "1234567890", "https://www.vulcanizadora.com", null!)]
    [DataRow("Farmacia Generica", "Medicamentos y servicios médicos", "farma@gmail.com", "1234567892", "https://www.farmacia.com", null!)]
    public void Validar_ConTodosLosCampos_NoDevuelveErrores(string nombre, string descripcion, string email, string telefono, string website, IFormFile coverimagen)
    {

        var dto = new CreacionNegocioDto()
        {
            Nombre = nombre,
            Descripcion = descripcion,
            Email = email,
            Telefono = telefono,
            Website = website,
            CoverImagen = coverimagen,
            
        };
        var errores = Validar(dto);

        Assert.IsEmpty(errores);
        Assert.AreEqual(dto.Nombre, nombre);
        Assert.AreEqual(dto.Descripcion, descripcion);
        Assert.AreEqual(dto.Email, email);
        Assert.AreEqual(dto.Telefono, telefono);
        Assert.AreEqual(dto.Website, website);
        Assert.AreEqual(dto.CoverImagen, coverimagen);
    }

    // --------------   Nombre  ----------
    
    [TestMethod]
    [DataRow("", "Restaurantes locales",  "restaurante@gmail.com", "1234567890")]
    [DataRow("   ", "Restaurantes locales",  "restaurante@gmail.com", "1234567890")]
    [DataRow(null!, "Restaurantes locales",  "restaurante@gmail.com", "1234567890")]
    [DataRow("  Comida", "Restaurantes locales",  "restaurante@gmail.com", "1234567890")]
    [DataRow("Comida  ", "Restaurantes locales",  "restaurante@gmail.com", "1234567890")]
    [DataRow("  Comida  ", "Restaurantes locales",  "restaurante@gmail.com", "1234567890")]
    [DataRow("Com    ida ", "Restaurantes locales",  "restaurante@gmail.com", "1234567890")]
    public void Validar_NombreErrores_DevuelveErrorEnNombre(string nombre, string descripcion, string email, string telefono)
    {
        var dto = new CreacionNegocioDto { Nombre = nombre, Descripcion = descripcion, Email = email, Telefono = telefono };
        var errores = Validar(dto);

        Assert.IsTrue(errores.Any(e => e.MemberNames.Contains(nameof(CreacionNegocioDto.Nombre))));
    }
    
    [TestMethod]
    [DataRow(1, false)] // límite válido
    [DataRow(101, true)]  // excede el máximo
    [DataRow(0, true)]   // menor al mínimo
    [DataRow(100, false)]  // límite válido
    public void Validar_LongitudDeNombre(int longitud, bool esperaError)
    {
        var errores = Validar(new CreacionNegocioDto { Nombre = new string('a', longitud) });
        Assert.AreEqual(esperaError, TieneErrorEn(errores, nameof(CreacionNegocioDto.Nombre)));
    }
    
    // --------------   Descripción  ----------
    [TestMethod]
    [DataRow("Restaurante", null!, "restaurante@gmail.com", "1234567890")]
    [DataRow("Restaurante", "   ", "restaurante@gmail.com", "1234567890")]
    [DataRow("Restaurante", "", "restaurante@gmail.com", "1234567890")]
    [DataRow("Restaurante", "      locales", "restaurante@gmail.com", "1234567890")]
    [DataRow("Restaurante", "      x", "restaurante@gmail.com", "1234567890")]
    [DataRow("Restaurante", "Restaurantes locales     ", "restaurante@gmail.com", "1234567890")]

    public void Validar_DescripcionConErrores_DevuelveErrorEnDescripcion(string nombre, string descripcion, string email, string telefono)
    {
        var dto = new CreacionNegocioDto()
        {
            Nombre = nombre,
            Descripcion = descripcion,
            Email = email,
            Telefono = telefono
        };
        var errores = Validar(dto);

        Assert.IsTrue(errores.Any(e => e.MemberNames.Contains(nameof(CreacionNegocioDto.Descripcion))));
    }
 

    /// <summary>
    /// Valida la longitud de la propiedad Descripcion en CreacionNegocioDto.
    /// Se espera que la longitud mínima sea 10 y la máxima sea 500.
    /// </summary>
    /// <param name="longitud"></param>
    /// <param name="esperaError"></param>
    [TestMethod]
    [DataRow(9, true)]    // menor al mínimo
    [DataRow(500, false)]  // límite válido
    [DataRow(10, false)] // límite válido
    [DataRow(501, true)]  // excede el máximo
    public void Validar_LongitudDeDescripcion(int longitud, bool esperaError)
    {
        var errores = Validar(new CreacionNegocioDto() { Descripcion = new string('a', longitud) });
        Assert.AreEqual(esperaError, TieneErrorEn(errores, nameof(CreacionNegocioDto.Descripcion)));
    }
    
    // -------------   Email  ----------
    [TestMethod]
    [DataRow("correo_invalido")]
    [DataRow("correo@invalido")]
    [DataRow("correo@invalido.")]
    [DataRow("correo@invalido.c")]
    public void Validar_EmailInvalido_DevuelveErrorEnEmail(string email)
    {
        var errores = Validar(new CreacionNegocioDto { Email = email });

        Assert.IsTrue(TieneErrorEn(errores, nameof(CreacionNegocioDto.Email)));
    }
    
    // -------------   Telefono  ----------
    [TestMethod]
    [DataRow("123456")] // menos de 7 dígitos
    [DataRow("12345678901")] // más de 10 dígitos
    [DataRow("123-456-7890")] // formato inválido
    [DataRow("123 456 7890")] // formato inválido
    [DataRow("123.456.7890")] // formato inválido
    public void Validar_TelefonoInvalido_DevuelveErrorEnTelefono(string telefono)
    {
        var errores = Validar(new CreacionNegocioDto { Telefono = telefono });

        Assert.IsTrue(TieneErrorEn(errores, nameof(CreacionNegocioDto.Telefono)));
    }
    
    // -------------   CategoriasId  ----------
    [TestMethod]
    public void Validar_CategoriaIdsNulo_DevuelveErrorEnCategoriaIds()
    {
        var errores = Validar(new CreacionNegocioDto { CategoriaIds = null! });

        Assert.IsTrue(TieneErrorEn(errores, nameof(CreacionNegocioDto.CategoriaIds)));
    }

    [TestMethod]
    public void Validar_CategoriaIdsVacio_NoDevuelveErrorEnCategoriaIds()
    {
        var errores = Validar(new CreacionNegocioDto { CategoriaIds = new List<int>() });

        Assert.IsFalse(TieneErrorEn(errores, nameof(CreacionNegocioDto.CategoriaIds)));
    }

    [TestMethod]
    public async Task TypeBinder_CategoriaIdsEnFormatoJson_BindeaListaDeEnteros()
    {
        var valueProvider = new QueryStringValueProvider(
            BindingSource.Query,
            new QueryCollection(new Dictionary<string, StringValues>
            {
                [nameof(CreacionNegocioDto.CategoriaIds)] = new StringValues("[1,2,3]")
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
            modelName: nameof(CreacionNegocioDto.CategoriaIds));

        await new TypeBinder().BindModelAsync(bindingContext);

        Assert.IsTrue(bindingContext.Result.IsModelSet);
        var categoriaIds = bindingContext.Result.Model as List<int>;
        Assert.IsNotNull(categoriaIds);
        CollectionAssert.AreEqual(new[] { 1, 2, 3 }, categoriaIds);
    }
}