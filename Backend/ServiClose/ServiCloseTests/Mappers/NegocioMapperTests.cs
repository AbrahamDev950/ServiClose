using Microsoft.AspNetCore.Http;
using ServiClose.DTOs.Categoria;
using ServiClose.DTOs.Negocio;
using ServiClose.Entidades;
using ServiClose.Mappers;

namespace ServiCloseTests.Mappers;

[TestClass]
public class NegocioMapperTests
{
    private NegocioMapper _mapper = null!;

    [TestInitialize]
    public void Setup()
    {
        _mapper = new NegocioMapper();
    }

    // ---------- Entidad -> DTO ----------

    /// <summary>
    /// Prueba que verifica que el método ToDto del mapper convierte
    /// correctamente una entidad Negocio en un DTO NegocioDto.
    /// </summary>
    [TestMethod]
    public void ToDto_NegocioValido_MapeaTodasLasPropiedades()
    {
        var negocio = new Negocio
        {
            Id = 1,
            Nombre = "Limpieza",
            Descripcion = "Servicios de limpieza",
            Email = "limpieza@example.com",
            Telefono = "1234567890",
            Activo = true,
            Website = "https://limpieza.example.com",
            CoverImagenUrl = "https://example.com/cover.jpg",
            FechaCreacion = DateTimeOffset.UtcNow,
            FechaActualizacion = DateTimeOffset.UtcNow.AddDays(-1)
        };

        var dto = _mapper.ToDto(negocio);

        Assert.AreEqual(1, dto.Id);
        Assert.AreEqual("Limpieza", dto.Nombre);
        Assert.AreEqual("Servicios de limpieza", dto.Descripcion);
        Assert.AreEqual("limpieza@example.com", dto.Email);
        Assert.AreEqual("1234567890", dto.Telefono);
        Assert.IsTrue(dto.Activo);
        Assert.AreEqual("https://limpieza.example.com", dto.Website);
        Assert.AreEqual("https://example.com/cover.jpg", dto.CoverImagenUrl);
        Assert.AreEqual(DateTimeOffset.UtcNow.Date, dto.FechaCreacion.Date);
        Assert.AreEqual(DateTimeOffset.UtcNow.AddDays(-1).Date, dto.FechaActualizacion?.Date);
    }

    /// <summary>
    /// Prueba que verifica que el método ToDto del mapper maneja correctamente una entidad negocio con Descripcion nula.
    /// </summary>
    [TestMethod]
    public void ToDto_DescripcionNula_MapeaNulo()
    {
        var negocio = new Negocio { Id = 2, Nombre = "Plomería", Descripcion = null };

        var dto = _mapper.ToDto(negocio);

        Assert.IsNull(dto.Descripcion);
    }

    /// <summary>
    /// Prueba que verifica que el método ToDto del mapper maneja correctamente una entidad Negocio
    /// con una lista de NegocioCategorias no vacía.
    /// </summary>
    [TestMethod]
    public void ToDto_ConNegocioCategorias_MapeaSinProblemas()
    {
        var negocio = new Negocio
        {
            Id = 1,
            Nombre = "Limpieza",
            Descripcion = "Servicios de limpieza",
            Email = "limpieza@example.com",
            Telefono = "1234567890",
            Activo = true,
            Website = "https://limpieza.example.com",
            CoverImagenUrl = "https://example.com/cover.jpg",
            FechaCreacion = DateTimeOffset.UtcNow,
            FechaActualizacion = DateTimeOffset.UtcNow.AddDays(-1),
            NegocioCategorias = new List<NegocioCategoria>
            {
                new()
                {
                    Categoria = new Categoria { Id = 7, Nombre = "Hogar" }
                }
            }
        };
    
        var dto = _mapper.ToDto(negocio);
    
        Assert.AreEqual(1, dto.Id);
        Assert.AreEqual("Limpieza", dto.Nombre);
        Assert.HasCount(1, dto.Categorias);
        Assert.AreEqual(7, dto.Categorias[0].Id);
        Assert.AreEqual("Hogar", dto.Categorias[0].Nombre);
    }
    
    /// <summary>
    /// Verifica que el método ToDto del mapper convierte correctamente una lista
    /// de entidades Negocio en una lista de DTOs NegocioDto.
    /// </summary>
    [TestMethod]
    public void ToDto_ListaDeNegocios_MapeaTodosLosElementos()
    {
        var negocios = new List<Negocio>
        {
            new() { Id = 1, Nombre = "Limpieza", Descripcion = "Servicios de limpieza", Email = "limpieza@example.com", Activo = true, FechaCreacion = DateTimeOffset.UtcNow },
            new() { Id = 2, Nombre = "Plomería", Descripcion = "Servicios de plomería", Email = "plomeria@example.com", Activo = false, FechaCreacion = DateTimeOffset.UtcNow }
        };
    
        var dtos = _mapper.ToDto(negocios);
    
        Assert.HasCount(2, dtos);
        Assert.AreEqual("Limpieza", dtos[0].Nombre);
        Assert.AreEqual("Servicios de limpieza", dtos[0].Descripcion);
        Assert.AreEqual("limpieza@example.com", dtos[0].Email);
        Assert.AreEqual(DateTimeOffset.UtcNow.Date, dtos[0].FechaCreacion.Date);
        Assert.IsTrue(dtos[0].Activo);
        Assert.AreEqual("Plomería", dtos[1].Nombre);
        Assert.AreEqual("Servicios de plomería", dtos[1].Descripcion);
        Assert.AreEqual("plomeria@example.com", dtos[1].Email);
        Assert.AreEqual(DateTimeOffset.UtcNow.Date, dtos[1].FechaCreacion.Date);
        Assert.IsFalse(dtos[1].Activo);
    }
    
    /// <summary>
    /// Verifica que el método ToDto del mapper maneja correctamente una lista vacía de entidades negocio
    /// </summary>
    [TestMethod]
    public void ToDto_ListaVacia_RetornaListaVacia()
    {
        var dtos = _mapper.ToDto(new List<Negocio>());
    
        Assert.HasCount(0, dtos);
    }
    
    // ---------- DTO de creación -> Entidad ----------
    
    
    /// <summary>
    /// Prueba que verifica que el método ToEntity del mapper convierte
    /// correctamente un DTO CreacionNegocioDto en una entidad Negocio.
    /// </summary>
    [TestMethod]
    public void ToEntity_CreacionNegocioDto_MapeaNombreYDescripcion()
    {
        var dto = new CreacionNegocioDto
        {
            Nombre = "Electricidad",
            Descripcion = "Instalaciones eléctricas",
            Email = "electricidad@example.com",
            Telefono = "9876543210"
        };
    
        var entidad = _mapper.ToEntity(dto);
    
        Assert.AreEqual("Electricidad", entidad.Nombre);
        Assert.AreEqual("Instalaciones eléctricas", entidad.Descripcion);
        Assert.AreEqual("electricidad@example.com", entidad.Email);
        Assert.AreEqual("9876543210", entidad.Telefono);
    }
    
    /// <summary>
    /// Verifica que el método ToEntity del mapper ignora los campos activo, id y negocioCategorias, y conserva sus valores por defecto en la entidad Negocio.
    /// </summary>
    [TestMethod]
    public void ToEntity_IgnoraIdActivoYNegocioCategorias_ConservaValoresPorDefecto()
    {
        var dto = new CreacionNegocioDto()
        {
            Nombre = "Electricidad",
            Descripcion = "Instalaciones eléctricas",
            Email = "electricidad@example.com",
            Telefono = "9876543210"
            
        };
    
        var entidad = _mapper.ToEntity(dto);
    
        Assert.AreEqual(0, entidad.Id);
        Assert.IsTrue(entidad.Activo); // valor por defecto de la entidad
        Assert.IsNotNull(entidad.NegocioCategorias);
        Assert.HasCount(0, entidad.NegocioCategorias);
        Assert.IsNull(entidad.CoverImagenUrl);
        Assert.IsNull(entidad.CoverImagenKey);
    }
    
    // ---------- Actualizar entidad existente ----------
    
    /// <summary>
    /// Verifica que el método UpdateEntity del mapper actualiza correctamente los campos:
    /// Nombre, Descripcion, Activo, Email, Telefono, Website y CoverImagenUrl
    /// de una entidad Negocio existente con los valores de un DTO ActualizarNegocioDto.
    /// </summary>
    [TestMethod]
    public void UpdateEntity_ActualizaNombreDescripcionYActivo()
    {
        var entidad = new Negocio
        {
            Id = 5,
            Nombre = "Nombre viejo",
            Descripcion = "Descripción vieja",
            Email = "viejo@example.com",
            Telefono = "1234567890",
            Website = "https://viejo.example.com",
            CoverImagenUrl = null,
            Activo = false,
            FechaCreacion = DateTimeOffset.UtcNow.AddDays(-10),
            FechaActualizacion = DateTimeOffset.UtcNow.AddDays(-5)
        };
    
        var dto = new ActualizarNegocioDto
        {
            Nombre = "Nombre nuevo",
            Descripcion = "Descripción nueva",
            Email = "nuevo@example.com",
            Telefono = "0987654321",
            Website = "https://nuevo.example.com",
            CoverImagenUrl = new FormFile(null!, 0, 0, null, "cover.jpg"),
            Activo = false
            
        };
    
        _mapper.UpdateEntity(dto, entidad);
    
        Assert.AreEqual("Nombre nuevo", entidad.Nombre);
        Assert.AreEqual("Descripción nueva", entidad.Descripcion);
        Assert.AreEqual("nuevo@example.com", entidad.Email);
        Assert.AreEqual("0987654321", entidad.Telefono);
        Assert.AreEqual("https://nuevo.example.com", entidad.Website); 
        Assert.IsFalse(entidad.Activo);
    }
    
    /// <summary>
    /// Verifica que el método UpdateEntity del mapper reactiva un negocio inactivo cuando el DTO tiene Activo = true.
    /// </summary>
    [TestMethod]
    public void UpdateEntity_ReactivaNegocioInactivo()
    {
        var entidad = new Negocio { Id = 6, Nombre = "Vieja", Activo = false };
        var dto = new ActualizarNegocioDto
        {
            Nombre = "Nueva",
            Descripcion = "Descripción nueva",
            Activo = true
        };
    
        _mapper.UpdateEntity(dto, entidad);
        Assert.IsTrue(entidad.Activo);
    }
    
    /// <summary>
    /// Verifica que el método UpdateEntity del mapper no modifica el Id
    /// de la entidad Negocio al actualizarla con un DTO ActualizarNegocioDto.
    /// </summary>
    [TestMethod]
    public void UpdateEntity_NoModificaId()
    {
        var entidad = new Negocio(){ Id = 5, Nombre = "Original" };
        var dto = new ActualizarNegocioDto()
        {
            Nombre = "Cambiado",
            Descripcion = "Descripción nueva",
            Activo = true
        };
    
        _mapper.UpdateEntity(dto, entidad);
    
        Assert.AreEqual(5, entidad.Id);
    }
    
    /// <summary>
    /// Verifica que el método UpdateEntity del mapper no modifica la lista de NegocioCategorias
    /// </summary>
    [TestMethod]
    public void UpdateEntity_NoModificaNegocioCategorias()
    {
        var relacion = new NegocioCategoria();
        var entidad = new Negocio()
        {
            Id = 7,
            Nombre = "Original",
            NegocioCategorias = new List<NegocioCategoria> { relacion }
        };
        var dto = new ActualizarNegocioDto
        {
            Nombre = "Cambiado",
            Descripcion = "Descripción nueva",
            Activo = true
        };
    
        _mapper.UpdateEntity(dto, entidad);
    
        Assert.HasCount(1, entidad.NegocioCategorias);
        Assert.AreSame(relacion, entidad.NegocioCategorias.First());
    }
}