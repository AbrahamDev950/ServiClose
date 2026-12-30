using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Moq;
using ServiClose.Data;
using ServiClose.DTOs.Negocio;
using ServiClose.Entidades;
using ServiClose.Excepciones;
using ServiClose.Mappers;
using ServiClose.Services;
using ServiClose.Services.Almacenamiento;
using ServiClose.Servicios.Almacenamiento;
using ServiClose.Validaciones;

namespace ServiCloseTests.Servicios;

/// <summary>
/// Clase de pruebas unitarias para el servicio de negocios (NegocioServicio).
/// </summary>
[TestClass]
public class NegocioServicioTests
{
    private const string ClaveAnterior = "covers/anterior.jpg";
    private const string ClaveNueva = "covers/nueva.jpg";


    private ApplicationDbContext _context = null!;
    private Mock<IImageStorageService> _storage = null!;
    private FallaAlGuardar _falla = null!;
    private NegocioServicio _servicio = null!;

    /// <summary>
    /// Inicializa el contexto de la base de datos en memoria,
    /// el servicio de almacenamiento simulado y el servicio de negocios antes de cada prueba.
    /// </summary>
    [TestInitialize]
    public void Inicializar()
    {
        _falla = new FallaAlGuardar();

        var opciones = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .AddInterceptors(_falla)
            .Options;

        _context = new ApplicationDbContext(opciones);
        _storage = new Mock<IImageStorageService>();
        
        _storage
            .Setup(s => s.UploadAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(new ImageUploadResult
            {
                Url = "https://img/nueva.jpg",
                Key = ClaveNueva
            });

        _servicio = new NegocioServicio(
            _context,
            new NegocioMapper(),
            _storage.Object,
            new ImageValidator(),
            Mock.Of<ILogger<NegocioServicio>>());
    }

    [TestCleanup]
    public void Limpiar() => _context.Dispose();

    /// <summary>
    /// Caso limite especifico para probar la validación de longitud de los campos del negocio.
    /// </summary>
    /// <param name="nombre"></param>
    /// <param name="descripcion"></param>
    /// <param name="email"></param>
    /// <param name="telefono"></param>
    [TestMethod]
    [DynamicData(nameof(DatosInvalidos))]
    public async Task CrearNegocio_LimiteCaracteres_LanzaArgumentException(
        string nombre, string descripcion, string email, string telefono)
    {
        var dto = DtoCreacion(nombre, descripcion, email, telefono);

        await Assert.ThrowsExactlyAsync<ArgumentException>(() => _servicio.CrearNegocio(dto));

        Assert.AreEqual(0, await _context.Negocios.CountAsync());
    }

    /// <summary>
    /// Verifica que el método ObtenerNegocios del servicio devuelve la cantidad correcta de negocios
    /// </summary>
    /// <param name="cantidad"></param>
    [TestMethod]
    [DataRow(0, DisplayName = "Sin negocios")]
    [DataRow(1, DisplayName = "Un negocio")]
    [DataRow(3, DisplayName = "Tres negocios")]
    public async Task ObtenerNegocios_DevuelveTodos(int cantidad)
    {
        for (var i = 1; i <= cantidad; i++)
            await SembrarNegocio(i);

        var resultado = await _servicio.ObtenerNegocios();

        Assert.AreEqual(cantidad, resultado.Count());
    }

    /// <summary>
    /// Verifica que el método ObtenerNegocioPorId del servicio devuelve el negocio correcto cuando existe
    /// </summary>
    [TestMethod]
    public async Task ObtenerNegocioPorId_Existente_DevuelveDto()
    {
        var negocio = await SembrarNegocio(1);

        var resultado = await _servicio.ObtenerNegocioPorId(negocio.Id);

        Assert.AreEqual(negocio.Nombre, resultado.Nombre);
    }

    /// <summary>
    /// Verifica que el método ObtenerNegocioPorId del servicio lanza una excepción NotFoundException cuando el negocio no existe
    /// </summary>
    /// <param name="id"></param>
    [TestMethod]
    [DataRow(0, DisplayName = "Id cero")]
    [DataRow(-1, DisplayName = "Id negativo")]
    [DataRow(-999, DisplayName = "Id negativo que no existe")]
    [DataRow(500, DisplayName = "Id positivo que no existe")]
    [DataRow(999, DisplayName = "Id que no existe")]
    public async Task ObtenerNegocioPorId_Inexistente_LanzaNotFound(int id)
    {
        await Assert.ThrowsExactlyAsync<NotFoundException>(
            () => _servicio.ObtenerNegocioPorId(id));
    }

    /// <summary>
    /// Verifica que el método CrearNegocio del servicio guarda los datos correctamente recortando los espacios en blanco.
    /// </summary>
    [TestMethod]
    public async Task CrearNegocio_DatosConEspacios_GuardaRecortado()
    {
        var categoria = await SembrarCategoria();
        var dto = DtoCreacion("  Tacos Juan  ", " Deliciosos tacos "," juan@correo.com ", " 4771234567 ");
        dto.CategoriaIds = [categoria.Id];

        await _servicio.CrearNegocio(dto);

        var guardado = await _context.Negocios.SingleAsync();
        Assert.AreEqual("Tacos Juan", guardado.Nombre);
        Assert.AreEqual("Deliciosos tacos", guardado.Descripcion);
        Assert.AreEqual("juan@correo.com", guardado.Email);
        Assert.AreEqual("4771234567", guardado.Telefono);
    }

    [TestMethod]
    public async Task CrearNegocio_ConVariasCategorias_DevuelveCategoriasYDatosDelNegocio()
    {
        var categorias = new[]
        {
            new Categoria { Nombre = "Restaurantes" },
            new Categoria { Nombre = "Comida rápida" }
        };
        _context.Categorias.AddRange(categorias);
        await _context.SaveChangesAsync();

        var dto = DtoCreacion(
            "Tacos Juan",
            "Deliciosos tacos",
            "juan@correo.com",
            "4771234567");
        dto.CategoriaIds = categorias.Select(c => c.Id).ToList();

        var resultado = await _servicio.CrearNegocio(dto);

        Assert.AreEqual("Tacos Juan", resultado.Nombre);
        Assert.AreEqual("Deliciosos tacos", resultado.Descripcion);
        Assert.AreEqual("juan@correo.com", resultado.Email);
        Assert.AreEqual("4771234567", resultado.Telefono);
        Assert.HasCount(2, resultado.Categorias);
        CollectionAssert.AreEquivalent(
            categorias.Select(c => c.Id).ToList(),
            resultado.Categorias.Select(c => c.Id).ToList());
    }

    [TestMethod]
    public async Task CrearNegocio_SinCategoria_LanzaArgumentException()
    {
        var dto = DtoCreacion("Tacos Juan", "Deliciosos tacos", "juan@correo.com", "4771234567");

        await Assert.ThrowsExactlyAsync<ArgumentException>(() => _servicio.CrearNegocio(dto));

        Assert.AreEqual(0, await _context.Negocios.CountAsync());
    }

    [TestMethod]
    [DataRow(false, DisplayName = "La categoría no existe")]
    [DataRow(true, DisplayName = "La categoría está inactiva")]
    public async Task CrearNegocio_CategoriaNoDisponible_LanzaNotFound(bool inactiva)
    {
        var categoriaActiva = new Categoria { Nombre = "Activa" };
        _context.Categorias.Add(categoriaActiva);
        await _context.SaveChangesAsync();

        var categoriaNoDisponibleId = 999;
        if (inactiva)
        {
            var categoria = new Categoria { Nombre = "Inactiva", Activo = false };
            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();
            categoriaNoDisponibleId = categoria.Id;
        }

        var dto = DtoCreacion("Tacos Juan", "Deliciosos tacos", "juan@correo.com", "4771234567");
        dto.CategoriaIds = [categoriaActiva.Id, categoriaNoDisponibleId];

        await Assert.ThrowsExactlyAsync<NotFoundException>(() => _servicio.CrearNegocio(dto));

        Assert.AreEqual(0, await _context.Negocios.CountAsync());
    }

    /// <summary>
    /// Verifica que el método CrearNegocio del servicio lanza una excepción ArgumentException cuando los datos son inválidos.
    /// </summary>
    /// <param name="nombre"></param>
    /// <param name="descripcion"></param>
    /// <param name="email"></param>
    /// <param name="telefono"></param>
    [TestMethod]
    [DataRow("   ", "Deliciosos tacos", "a@correo.com", "4771234567", DisplayName = "Nombre en blanco")]
    [DataRow("Tacos <b>", "Deliciosos tacos", "a@correo.com", "4771234567", DisplayName = "Nombre con símbolos")]
    [DataRow("Tacos", "", "a@correo.com", "12345678901", DisplayName = "Sin descripción")]
    [DataRow("Tacos", "        ", "a@correo.com", "12345678901", DisplayName = "Descripción en blanco")]
    [DataRow("Tacos", "Deliciosos tacos", "sinarroba.com", "4771234567", DisplayName = "Email sin arroba")]
    [DataRow("Tacos", "Deliciosos tacos", "a b@correo.com", "4771234567", DisplayName = "Email con espacio")]
    [DataRow("Tacos", "Deliciosos tacos", "a@correo.com", "abcdefgh", DisplayName = "Teléfono con letras")]
    [DataRow("Tacos", "Deliciosos tacos", "a@correo.com", "123", DisplayName = "Teléfono muy corto")]
    [DataRow("Tacos", "Deliciosos tacos", "a@correo.com", "12345678901", DisplayName = "Teléfono muy largo")]
    public async Task CrearNegocio_DatoInvalido_LanzaArgumentException(
        string nombre, string descripcion, string email, string telefono)
    {
        var dto = DtoCreacion(nombre, descripcion, email, telefono);

        await Assert.ThrowsExactlyAsync<ArgumentException>(() => _servicio.CrearNegocio(dto));

        Assert.AreEqual(0, await _context.Negocios.CountAsync());
    }

    /// <summary>
    /// Prueba que verifica que el método CrearNegocio del servicio lanza una excepción ConflictException
    /// cuando se intenta crear un negocio con un nombre, email o teléfono que ya existe en la base de datos.
    /// </summary>
    /// <param name="nombre"></param>
    /// <param name="descripcion"></param>
    /// <param name="email"></param>
    /// <param name="telefono"></param>
    [TestMethod]
    [DataRow("Negocio 1", "Descripción del negocio 1", "otro@correo.com", "4770000099", DisplayName = "Nombre repetido")]
    [DataRow("Otro", "Descripción del negocio 2", "negocio1@correo.com", "4770000099", DisplayName = "Email repetido")]
    [DataRow("Otro", "Descripción del negocio 3", "otro@correo.com", "4770000001", DisplayName = "Teléfono repetido")]
    public async Task CrearNegocio_DatoDuplicado_LanzaConflict(
        string nombre, string descripcion, string email, string telefono)
    {
        await SembrarNegocio(1);
        var dto = DtoCreacion(nombre, descripcion, email, telefono);

        await Assert.ThrowsExactlyAsync<ConflictException>(() => _servicio.CrearNegocio(dto));
    }

    [TestMethod]
    public async Task CrearNegocio_FallaAlGuardar_BorraImagenSubida()
    {
        var categoria = await SembrarCategoria();
        _falla.Activa = true;
        var dto = DtoCreacion("Tacos", "Descripción del negocio", "a@correo.com", "4771234567", CrearJpeg());
        dto.CategoriaIds = [categoria.Id];

        await Assert.ThrowsExactlyAsync<DbUpdateException>(() => _servicio.CrearNegocio(dto));

        _storage.Verify(s => s.DeleteAsync(ClaveNueva), Times.Once);
    }

    // ----- Actualización y parcheo -----

    [TestMethod]
    public async Task ActualizarNegocio_ImagenNueva_BorraLaAnterior()
    {
        var negocio = await SembrarNegocio(1);
        var categoria = await SembrarCategoria();
        var dto = new ActualizarNegocioDto
        {
            Nombre = "Nuevo nombre",
            Email = "nuevo@correo.com",
            Descripcion = "Nueva descripción",
            Telefono = "4779999999",
            CoverImagenUrl = CrearJpeg(),
            CategoriaIds = [categoria.Id]
        };

        await _servicio.ActualizarNegocio(negocio.Id, dto);

        _storage.Verify(s => s.DeleteAsync(ClaveAnterior), Times.Once);
    }

    [TestMethod]
    public async Task ActualizarNegocio_ReemplazaCategorias()
    {
        var negocio = await SembrarNegocio(1);
        var categoriaAnterior = new Categoria { Nombre = "Anterior" };
        var categoriaNueva = new Categoria { Nombre = "Nueva" };
        _context.Categorias.AddRange(categoriaAnterior, categoriaNueva);
        await _context.SaveChangesAsync();

        _context.NegocioCategorias.Add(new NegocioCategoria
        {
            NegocioId = negocio.Id,
            CategoriaId = categoriaAnterior.Id
        });
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var dto = new ActualizarNegocioDto
        {
            Nombre = "Nuevo nombre",
            Email = "nuevo@correo.com",
            Descripcion = "Nueva descripción",
            Telefono = "4779999999",
            CategoriaIds = [categoriaNueva.Id]
        };

        var resultado = await _servicio.ActualizarNegocio(negocio.Id, dto);

        CollectionAssert.AreEqual(
            new[] { categoriaNueva.Id },
            resultado.Categorias.Select(c => c.Id).ToArray());
    }

    [TestMethod]
    [DataRow("  ", "Nueva descripción", "nuevo@correo.com", "4779999999", true, DisplayName = "Nombre con espacios en blanco")]
    [DataRow("Tacos el Primo <0-", "  Nueva descripción  ", "nuevo@correo.com", "4779999999", true, DisplayName = "Nombre con símbolos")]
    [DataRow("Tacos El Primo", "Nueva   descripción", "nuevo@correo.com", "4779999999", true, DisplayName = "Descripción con espacios")]
    [DataRow("Tacos El Primo", "Nuev4 descripción <0> ?!:!{}", "nuevo@correo.com", "4779999999", true, DisplayName = "Descripción con simbolos")]
    [DataRow("Tacos El Primo", "Nueva descripción", "nue vo@correo.com", "4779999999", true, DisplayName = "Email con espacios")]
    [DataRow("Tacos El Primo", "Nueva descripción", "nuevo@correo.com", "  4779  999999  ", true, DisplayName = "Teléfono con espacios")]
    public async Task ActualizarNegocio_DatosErrones_DevuelveArgumentException(string nombre, string descripcion, string email, string telefono, bool activo)
    {
        var negocio = await SembrarNegocio(1);
        var dto = new ActualizarNegocioDto
        {
            Nombre = nombre,
            Descripcion = descripcion,
            Email = email,
            Telefono = telefono,
            Activo = activo
        };

        await Assert.ThrowsExactlyAsync<ArgumentException>(
            () => _servicio.ActualizarNegocio(negocio.Id, dto));

        var guardado = await _context.Negocios.AsNoTracking().SingleAsync(n => n.Id == negocio.Id);
        Assert.AreEqual(negocio.Nombre, guardado.Nombre);
        Assert.AreEqual(negocio.Email, guardado.Email);
        Assert.AreEqual(negocio.Descripcion, guardado.Descripcion);
        Assert.AreEqual(negocio.Telefono, guardado.Telefono);
    }
    [TestMethod]
    public async Task ParchearNegocio_ActualizarCamposPrincipales_DevuelveDtoActualizado()
    {
        // Arrange
        var negocio = await SembrarNegocio(1);
        var dto = new PatchNegocioDto
        {
            Nombre = "Nuevo nombre",
            Email = "nuevo@correo.com",
            Descripcion = "Nueva descripción",
            Telefono = "4779999999"
        };
        
        // Act
        var resultado = await _servicio.ParchearNegocio(negocio.Id, dto);

        // Assert
        Assert.AreEqual(dto.Nombre, resultado.Nombre);
        Assert.AreEqual(dto.Email, resultado.Email);
        Assert.AreEqual(dto.Descripcion, resultado.Descripcion);
        Assert.AreEqual(dto.Telefono, resultado.Telefono);
    }

    [TestMethod]
    [DataRow("  Tacos El Primo  ", null, null, null, DisplayName = "Nombre válido con espacios")]
    [DataRow(null, "  Nueva descripción válida  ", null, null, DisplayName = "Descripción válida con espacios")]
    [DataRow(null, null, "  primo@correo.com  ", null, DisplayName = "Email válido con espacios")]
    [DataRow(null, null, null, "  4775551234  ", DisplayName = "Teléfono válido con espacios")]
    public async Task ParchearNegocio_CampoValido_ActualizaYRecorta(
        string? nombre, string? descripcion, string? email, string? telefono)
    {
        var negocio = await SembrarNegocio(1);
        var dto = new PatchNegocioDto
        {
            Nombre = nombre,
            Descripcion = descripcion,
            Email = email,
            Telefono = telefono
        };

        var resultado = await _servicio.ParchearNegocio(negocio.Id, dto);
        var guardado = await _context.Negocios.AsNoTracking().SingleAsync(n => n.Id == negocio.Id);

        var nombreEsperado = nombre?.Trim() ?? negocio.Nombre;
        var descripcionEsperada = descripcion?.Trim() ?? negocio.Descripcion;
        var emailEsperado = email?.Trim() ?? negocio.Email;
        var telefonoEsperado = telefono?.Trim() ?? negocio.Telefono;

        Assert.AreEqual(nombreEsperado, resultado.Nombre);
        Assert.AreEqual(descripcionEsperada, resultado.Descripcion);
        Assert.AreEqual(emailEsperado, resultado.Email);
        Assert.AreEqual(telefonoEsperado, resultado.Telefono);

        Assert.AreEqual(nombreEsperado, guardado.Nombre);
        Assert.AreEqual(descripcionEsperada, guardado.Descripcion);
        Assert.AreEqual(emailEsperado, guardado.Email);
        Assert.AreEqual(telefonoEsperado, guardado.Telefono);
    }
    
    [TestMethod]
    [DataRow("", null, null, null, DisplayName = "Nombre vacío")]
    [DataRow("   ", null, null, null, DisplayName = "Nombre solo espacios")]
    [DataRow("Negocio <script>", null, null, null, DisplayName = "Nombre con símbolos inválidos")]
    [DataRow(null, "", null, null, DisplayName = "Descripción vacía")]
    [DataRow(null, "   ", null, null, DisplayName = "Descripción solo espacios")]
    [DataRow(null, "Descripción con <script>", null, null, DisplayName = "Descripción con símbolos inválidos")]
    [DataRow(null, null, "correo-invalido", null, DisplayName = "Email sin arroba ni dominio")]
    [DataRow(null, null, "correo @dominio.com", null, DisplayName = "Email con espacio")]
    [DataRow(null, null, null, "abc1234567", DisplayName = "Teléfono con letras")]
    [DataRow(null, null, null, "123456", DisplayName = "Teléfono menor a 7 dígitos")]
    [DataRow(null, null, null, "12345678901", DisplayName = "Teléfono mayor a 10 dígitos")]
    public async Task ParchearNegocio_CampoInvalido_LanzaArgumentException(
        string? nombre, string? descripcion, string? email, string? telefono)
    {
        var negocio = await SembrarNegocio(1);
        var dto = new PatchNegocioDto
        {
            Nombre = nombre,
            Descripcion = descripcion,
            Email = email,
            Telefono = telefono
        };

        await Assert.ThrowsExactlyAsync<ArgumentException>(
            () => _servicio.ParchearNegocio(negocio.Id, dto));

        var sinCambios = await _context.Negocios.AsNoTracking().SingleAsync(n => n.Id == negocio.Id);
        Assert.AreEqual(negocio.Nombre, sinCambios.Nombre);
        Assert.AreEqual(negocio.Descripcion, sinCambios.Descripcion);
        Assert.AreEqual(negocio.Email, sinCambios.Email);
        Assert.AreEqual(negocio.Telefono, sinCambios.Telefono);
    }
    
    [TestMethod]
    public async Task ParchearNegocio_ImagenNueva_BorraLaAnterior()
    {
        var negocio = await SembrarNegocio(1);
        var dto = new PatchNegocioDto { CoverImagenUrl = CrearJpeg() };

        await _servicio.ParchearNegocio(negocio.Id, dto);

        _storage.Verify(s => s.DeleteAsync(ClaveAnterior), Times.Once);
    }

    [TestMethod]
    public async Task ParchearNegocio_SinImagen_NoTocaElAlmacenamiento()
    {
        var negocio = await SembrarNegocio(1);

        await _servicio.ParchearNegocio(negocio.Id, new PatchNegocioDto { Nombre = "Otro" });

        _storage.VerifyNoOtherCalls();
    }
    
    

    [TestMethod]
    [DataRow(false, DisplayName = "El almacenamiento responde bien")]
    [DataRow(true, DisplayName = "El almacenamiento falla")]
    public async Task EliminarNegocio_SiempreEliminaElRegistro(bool fallaStorage)
    {
        var negocio = await SembrarNegocio(1);
        if (fallaStorage)
            _storage.Setup(s => s.DeleteAsync(ClaveAnterior)).ThrowsAsync(new IOException());

        await _servicio.EliminarNegocio(negocio.Id);

        Assert.AreEqual(0, await _context.Negocios.CountAsync());
        _storage.Verify(s => s.DeleteAsync(ClaveAnterior), Times.Once);
    }

    // ----- Ayudas -----
    public static IEnumerable<object[]> DatosInvalidos()
    {
        yield return ["Tacos", "Deliciosos tacos", "a@correo.com", new string('1', 11)];
        yield return ["Tacos", "Deliciosos tacos", "a@correo.com", new string('1', 6)];
        yield return ["Tacos", new string('a', 501), "a@correo.com", "4771234567"];
        yield return ["Tacos", new string('a', 6), "a@correo.com", "4771234567"];
        yield return [new string('a', 101), "Deliciosos tacos", "a@correo.com", "4771234567"];
    }

    private async Task<Negocio> SembrarNegocio(int numero)
    {
        var negocio = new Negocio
        {
            Nombre = $"Negocio {numero}",
            Descripcion = $"Descripción del negocio {numero}",
            Email = $"negocio{numero}@correo.com",
            Telefono = $"477000000{numero}",
            CoverImagenKey = ClaveAnterior
        };

        _context.Negocios.Add(negocio);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();
        return negocio;
    }

    private async Task<Categoria> SembrarCategoria()
    {
        var categoria = new Categoria { Nombre = "Restaurantes" };
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();
        return categoria;
    }

    private static CreacionNegocioDto DtoCreacion(
        string nombre, string descripcion, string email, string telefono, IFormFile? imagen = null) =>
        new()
        {
            Nombre = nombre,
            Descripcion = descripcion,
            Email = email,
            Telefono = telefono,
            CoverImagen = imagen
        };

    private static IFormFile CrearJpeg()
    {
        byte[] bytes = [0xFF, 0xD8, 0xFF, 0xE0, 0, 0, 0, 0, 0, 0, 0, 0];
        return new FormFile(new MemoryStream(bytes), 0, bytes.Length, "file", "cover.jpg");
    }

    private sealed class FallaAlGuardar : SaveChangesInterceptor
    {
        public bool Activa { get; set; }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (Activa)
                throw new DbUpdateException("Falla simulada");

            return ValueTask.FromResult(result);
        }
    }
}