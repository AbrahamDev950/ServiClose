using ServiClose.DTOs.Categoria;
using ServiClose.Entidades;
using ServiClose.Mappers;

namespace ServiCloseTests.Mappers;

[TestClass]
public class CategoriaMapperTests
{
    private CategoriaMapper _mapper = null!;

    [TestInitialize]
    public void Setup()
    {
        _mapper = new CategoriaMapper();
    }

    // ---------- Entidad -> DTO ----------

    /// <summary>
    /// Prueba que verifica que el método ToDto del mapper convierte
    /// correctamente una entidad Categoria en un DTO CategoriaDto.
    /// </summary>
    [TestMethod]
    public void ToDto_CategoriaValida_MapeaTodasLasPropiedades()
    {
        var categoria = new Categoria
        {
            Id = 1,
            Nombre = "Limpieza",
            Descripcion = "Servicios de limpieza",
            Activo = false
        };

        var dto = _mapper.ToDto(categoria);

        Assert.AreEqual(1, dto.Id);
        Assert.AreEqual("Limpieza", dto.Nombre);
        Assert.AreEqual("Servicios de limpieza", dto.Descripcion);
        Assert.IsFalse(dto.Activo);
    }

    /// <summary>
    /// Prueba que verifica que el método ToDto del mapper maneja correctamente una entidad Categoria con Descripcion nula.
    /// </summary>
    [TestMethod]
    public void ToDto_DescripcionNula_MapeaNulo()
    {
        var categoria = new Categoria { Id = 2, Nombre = "Plomería", Descripcion = null };

        var dto = _mapper.ToDto(categoria);

        Assert.IsNull(dto.Descripcion);
    }

    /// <summary>
    /// Prueba que verifica que el método ToDto del mapper maneja correctamente una entidad Categoria
    /// con una lista de NegocioCategorias no vacía.
    /// </summary>
    [TestMethod]
    public void ToDto_ConNegocioCategorias_MapeaSinProblemas()
    {
        var categoria = new Categoria
        {
            Id = 3,
            Nombre = "Jardinería",
            NegocioCategorias = new List<NegocioCategoria> { new() }
        };

        var dto = _mapper.ToDto(categoria);

        Assert.AreEqual(3, dto.Id);
        Assert.AreEqual("Jardinería", dto.Nombre);
    }

    /// <summary>
    /// Verifica que el método ToDto del mapper convierte correctamente una lista
    /// de entidades Categoria en una lista de DTOs CategoriaDto.
    /// </summary>
    [TestMethod]
    public void ToDto_ListaDeCategorias_MapeaTodosLosElementos()
    {
        var categorias = new List<Categoria>
        {
            new() { Id = 1, Nombre = "Limpieza" },
            new() { Id = 2, Nombre = "Plomería", Activo = false }
        };

        var dtos = _mapper.ToDto(categorias);

        Assert.HasCount(2, dtos);
        Assert.AreEqual("Limpieza", dtos[0].Nombre);
        Assert.IsTrue(dtos[0].Activo);
        Assert.AreEqual("Plomería", dtos[1].Nombre);
        Assert.IsFalse(dtos[1].Activo);
    }

    /// <summary>
    /// Verifica que el método ToDto del mapper maneja correctamente una lista vacía de entidades Categoria,
    /// </summary>
    [TestMethod]
    public void ToDto_ListaVacia_RetornaListaVacia()
    {
        var dtos = _mapper.ToDto(new List<Categoria>());

        Assert.HasCount(0, dtos);
    }

    // ---------- DTO de creación -> Entidad ----------

    
    /// <summary>
    /// Prueba que verifica que el método ToEntity del mapper convierte
    /// correctamente un DTO CreacionCategoriaDto en una entidad Categoria.
    /// </summary>
    [TestMethod]
    public void ToEntity_CreacionCategoriaDto_MapeaNombreYDescripcion()
    {
        var dto = new CreacionCategoriaDto
        {
            Nombre = "Electricidad",
            Descripcion = "Instalaciones eléctricas"
        };

        var entidad = _mapper.ToEntity(dto);

        Assert.AreEqual("Electricidad", entidad.Nombre);
        Assert.AreEqual("Instalaciones eléctricas", entidad.Descripcion);
    }

    /// <summary>
    /// Verifica que el método ToEntity del mapper ignora los campos Id, Activo y NegocioCategorias
    /// </summary>
    [TestMethod]
    public void ToEntity_IgnoraIdActivoYNegocioCategorias_ConservaValoresPorDefecto()
    {
        var dto = new CreacionCategoriaDto
        {
            Nombre = "Electricidad",
            Descripcion = "Instalaciones eléctricas"
        };

        var entidad = _mapper.ToEntity(dto);

        Assert.AreEqual(0, entidad.Id);
        Assert.IsTrue(entidad.Activo); // valor por defecto de la entidad
        Assert.IsNotNull(entidad.NegocioCategorias);
        Assert.HasCount(0, entidad.NegocioCategorias);
    }

    // ---------- Actualizar entidad existente ----------

    /// <summary>
    /// Verifica que el método UpdateEntity del mapper actualiza correctamente los campos:
    /// Nombre
    /// Descripcion
    /// Activo
    /// de una entidad Categoria existente con los valores de un DTO ActualizarCategoriaDto.
    /// </summary>
    [TestMethod]
    public void UpdateEntity_ActualizaNombreDescripcionYActivo()
    {
        var entidad = new Categoria
        {
            Id = 5,
            Nombre = "Nombre viejo",
            Descripcion = "Descripción vieja",
            Activo = true
        };

        var dto = new ActualizarCategoriaDto
        {
            Nombre = "Nombre nuevo",
            Descripcion = "Descripción nueva",
            Activo = false
        };

        _mapper.UpdateEntity(dto, entidad);

        Assert.AreEqual("Nombre nuevo", entidad.Nombre);
        Assert.AreEqual("Descripción nueva", entidad.Descripcion);
        Assert.IsFalse(entidad.Activo);
    }

    /// <summary>
    /// Verifica que el método UpdateEntity del mapper reactiva una categoría inactiva cuando el DTO tiene Activo = true.
    /// </summary>
    [TestMethod]
    public void UpdateEntity_ReactivaCategoriaInactiva()
    {
        var entidad = new Categoria { Id = 6, Nombre = "Vieja", Activo = false };
        var dto = new ActualizarCategoriaDto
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
    /// de la entidad Categoria al actualizarla con un DTO ActualizarCategoriaDto.
    /// </summary>
    [TestMethod]
    public void UpdateEntity_NoModificaId()
    {
        var entidad = new Categoria { Id = 5, Nombre = "Original" };
        var dto = new ActualizarCategoriaDto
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
        var entidad = new Categoria
        {
            Id = 7,
            Nombre = "Original",
            NegocioCategorias = new List<NegocioCategoria> { relacion }
        };
        var dto = new ActualizarCategoriaDto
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