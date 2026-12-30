using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using ServiClose.Data;
using ServiClose.DTOs.Negocio;
using ServiClose.Entidades;
using ServiClose.Excepciones;
using ServiClose.Mappers;
using ServiClose.Servicios.Almacenamiento;
using ServiClose.Validaciones;

namespace ServiClose.Services;

/// <summary>
/// Implementación del servicio de negocios, proporciona
/// métodos para manejar operaciones relacionadas con la entidad Negocio.
/// </summary>
public class NegocioServicio : INegocioServicio
{
    private readonly IImageStorageService _imageStorageService;
    private readonly ImageValidator _imageValidator;
    private readonly ApplicationDbContext _context;
    private readonly NegocioMapper _negocioMapper;
    private readonly ILogger<NegocioServicio> _logger;

    public NegocioServicio(
        ApplicationDbContext context,
        NegocioMapper negocioMapper,
        IImageStorageService imageStorageService,
        ImageValidator imageValidator, ILogger<NegocioServicio> logger)
    {
        _context = context;
        _negocioMapper = negocioMapper;
        _imageStorageService = imageStorageService;
        _imageValidator = imageValidator;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todos los negocios de la base de datos y los convierte a DTOs para su retorno.
    /// </summary>
    /// <returns></returns>
    public async Task<IEnumerable<NegocioDto>> ObtenerNegocios()
    {
        return await _negocioMapper.ProjectToDto(_context.Negocios).ToListAsync();
    }

    /// <summary>
    /// Obtiene un negocio específico por su Id y lo convierte a DTO para su retorno.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<NegocioDto> ObtenerNegocioPorId(int id)
    {
        return await ObtenerDtoOLanzar(id);
    }

    /// <summary>
    /// Crea un nuevo negocio en la base de datos a partir de los datos proporcionados en el DTO de creación.
    /// </summary>
    /// <param name="requestCreacionDto"></param>
    /// <returns></returns>
    public async Task<NegocioDto> CrearNegocio(
        CreacionNegocioDto requestCreacionDto)
    {
        await ValidarNombreUnico(requestCreacionDto.Nombre.Trim());
        await ValidarEmailUnico(requestCreacionDto.Email.Trim());
        await ValidarTelefonoUnico(requestCreacionDto.Telefono.Trim());
        await ValidarDescripcion(requestCreacionDto.Descripcion.Trim());

        if (requestCreacionDto.CategoriaIds is null || requestCreacionDto.CategoriaIds.Count == 0)
            throw new ArgumentException("Debe seleccionar al menos una categoría.");

        var negocio = _negocioMapper.ToEntity(requestCreacionDto);

        RecortarCampos(negocio);
        negocio.FechaCreacion = DateTime.UtcNow;

        await AsignarCategorias(negocio, requestCreacionDto.CategoriaIds);

        await AsignarCover(negocio, requestCreacionDto.CoverImagen);

        _context.Negocios.Add(negocio);

        await GuardarConCover(negocio, claveAnterior: null);

        return await ObtenerDtoOLanzar(negocio.Id);
    }

    /// <summary>
    /// Actualiza un negocio existente en la base de datos a partir de los datos proporcionados en el DTO de actualización.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="requestActualizarDto"></param>
    /// <returns></returns>
    public async Task<NegocioDto> ActualizarNegocio(int id, ActualizarNegocioDto requestActualizarDto)
    {
        var negocio = await ObtenerOLanzar(id);

        await ValidarNombreUnico(requestActualizarDto.Nombre.Trim(), id);
        await ValidarEmailUnico(requestActualizarDto.Email.Trim(), id);
        await ValidarTelefonoUnico(requestActualizarDto.Telefono.Trim(), id);
        await ValidarDescripcion(requestActualizarDto.Descripcion.Trim());

        if (requestActualizarDto.CategoriaIds is null || requestActualizarDto.CategoriaIds.Count == 0)
            throw new ArgumentException("Debe seleccionar al menos una categoría.");

        var claveAnterior = negocio.CoverImagenKey;

        _negocioMapper.UpdateEntity(requestActualizarDto, negocio);
        RecortarCampos(negocio);
        negocio.FechaActualizacion = DateTime.UtcNow;

        await AsignarCategorias(negocio, requestActualizarDto.CategoriaIds);
        await AsignarCover(negocio, requestActualizarDto.CoverImagenUrl);
        await GuardarConCover(negocio, claveAnterior);

        return await ObtenerDtoOLanzar(negocio.Id);
    }

    /// <summary>
    /// Actualiza parcialmente un negocio existente en la base de datos a partir de los datos proporcionados en el DTO de parcheo.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="requestPatchDto"></param>
    /// <returns></returns>
    public async Task<NegocioDto> ParchearNegocio(int id, PatchNegocioDto requestPatchDto)
    {
        var negocio = await ObtenerOLanzar(id);

        if (requestPatchDto.Nombre is not null)
            await ValidarNombreUnico(requestPatchDto.Nombre.Trim(), id);

        if (requestPatchDto.Email is not null)
            await ValidarEmailUnico(requestPatchDto.Email.Trim(), id);

        if (requestPatchDto.Telefono is not null)
            await ValidarTelefonoUnico(requestPatchDto.Telefono.Trim(), id);

        if (requestPatchDto.Descripcion is not null)
        {
            await ValidarDescripcion(requestPatchDto.Descripcion.Trim());
        }

        var claveAnterior = negocio.CoverImagenKey;

        _negocioMapper.UpdateEntity(requestPatchDto, negocio);
        RecortarCampos(negocio);
        negocio.FechaActualizacion = DateTime.UtcNow;

        await AsignarCover(negocio, requestPatchDto.CoverImagenUrl);
        await GuardarConCover(negocio, claveAnterior);

        return await ObtenerDtoOLanzar(negocio.Id);
    }

    /// <summary>
    /// Elimina un negocio existente de la base de datos por su Id.
    /// </summary>
    /// <param name="id"></param>
    
    public async Task EliminarNegocio(int id)
    {
        var negocio = await ObtenerOLanzar(id);
        _context.Negocios.Remove(negocio);
        await _context.SaveChangesAsync();
        await BorrarImagen(negocio.CoverImagenKey);
    }
    
    /// <summary>
    /// Obtiene un negocio por su Id o lanza una excepción si no se encuentra.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="NotFoundException"></exception>
    private async Task<Negocio> ObtenerOLanzar(int id) =>
        await _context.Negocios
            .Include(n => n.NegocioCategorias)
            .ThenInclude(nc => nc.Categoria)
            .FirstOrDefaultAsync(n => n.Id == id)
        ?? throw new NotFoundException($"No se encontró el negocio con Id {id}.");

    private async Task<NegocioDto> ObtenerDtoOLanzar(int id) =>
        await _negocioMapper.ProjectToDto(_context.Negocios.Where(n => n.Id == id))
            .FirstOrDefaultAsync()
        ?? throw new NotFoundException($"No se encontró el negocio con Id {id}.");

    /// <summary>
    /// Valida que el nombre del negocio sea único en la base de datos.
    /// </summary>
    /// <param name="nombre"></param>
    /// <param name="idExcluir"></param>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="ConflictException"></exception>
    private async Task ValidarNombreUnico(string nombre, int? idExcluir = null)
    {
        if (!Regex.IsMatch(nombre, @"^[\p{L}\p{N}\s.',&-]+$") || nombre.Length < 1 || nombre.Length > 100)
            throw new ArgumentException("El nombre del negocio contiene caracteres no permitidos.");

        if (await _context.Negocios.AnyAsync(n => n.Nombre == nombre && (idExcluir == null || n.Id != idExcluir)))
            throw new ConflictException($"Ya existe un negocio con el nombre '{nombre}'.");
    }

    /// <summary>
    /// Valida que el correo electrónico del negocio sea único en la base de datos y tenga un formato válido.
    /// </summary>
    /// <param name="email"></param>
    /// <param name="idExcluir"></param>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="ConflictException"></exception>
    private async Task ValidarEmailUnico(string email, int? idExcluir = null)
    {
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new ArgumentException("El correo electrónico no es válido.");

        if (await _context.Negocios.AnyAsync(n => n.Email == email && (idExcluir == null || n.Id != idExcluir)))
            throw new ConflictException($"Ya existe un negocio con el correo electrónico '{email}'.");
    }

    /// <summary>
    /// Valida que el número de teléfono del negocio sea único en la base de datos y tenga un formato válido.
    /// </summary>
    /// <param name="telefono"></param>
    /// <param name="idExcluir"></param>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="ConflictException"></exception>
    private async Task ValidarTelefonoUnico(string telefono, int? idExcluir = null)
    {
        if (!Regex.IsMatch(telefono, @"^\+?\d{1,3}?[- .]?\(?\d{1,4}?\)?[- .]?\d{1,4}[- .]?\d{1,9}$") 
            || telefono.Length < 7 || telefono.Length > 10)
            throw new ArgumentException("El número de teléfono no es válido.");

        if (await _context.Negocios.AnyAsync(n => n.Telefono == telefono && (idExcluir == null || n.Id != idExcluir)))
            throw new ConflictException($"Ya existe un negocio con el número de teléfono '{telefono}'.");
    }
    
    // Permitir caracteres alfanuméricos, espacios, apóstrofes, guiones y puntos en la descripción
    // No permitir dobles espacios consecutivos, ni espacios al inicio o al final
    private async Task ValidarDescripcion(string descripcion)
    {
        if (!Regex.IsMatch(descripcion, @"^[\p{L}\p{N}\s.',&-]+$") ||
            Regex.IsMatch(descripcion, @"\s{2,}") ||
            descripcion.StartsWith(' ') || 
            descripcion.EndsWith(' ') ||
            descripcion.Length < 10 ||
            descripcion.Length > 500)
            throw new ArgumentException("La descripción del negocio contiene caracteres no permitidos.");
    }
    
    /// <summary>
    /// Recorta los campos de texto del negocio para eliminar espacios al inicio y al final.
    /// </summary>
    /// <param name="negocio"></param>
    private static void RecortarCampos(Negocio negocio)
    {
        negocio.Nombre = negocio.Nombre.Trim();
        negocio.Email = negocio.Email.Trim();
        negocio.Telefono = negocio.Telefono.Trim();
        negocio.Descripcion = negocio.Descripcion.Trim();
    }
    
    private async Task AsignarCategorias(
        Negocio negocio,
        List<int> categoriaIds)
    {
        var idsUnicos = categoriaIds.Distinct().ToList();
        var categorias = await _context.Categorias
            .Where(c => idsUnicos.Contains(c.Id) && c.Activo)
            .ToListAsync();

        if (categorias.Count != idsUnicos.Count)
            throw new NotFoundException("Una o varias categorías no existen o están inactivas.");

        negocio.NegocioCategorias.Clear();

        foreach (var categoria in categorias)
        {
            negocio.NegocioCategorias.Add(new NegocioCategoria
            {
                CategoriaId = categoria.Id,
                Categoria = categoria
            });
        }
    }

// ----- Imágenes -----

    /// <summary>
    /// Asigna la imagen de portada al negocio.
    /// </summary>
    /// <param name="negocio"></param>
    /// <param name="imagen"></param>
    /// <returns></returns>
    private async Task AsignarCover(Negocio negocio, IFormFile? imagen)
    {
        if (imagen is null)
            return;

        var validacion = await _imageValidator.ValidateAsync(imagen);

        if (!validacion.IsValid)
            throw new ArgumentException(validacion.Error);

        await using var stream = imagen.OpenReadStream();

        var resultado = await _imageStorageService.UploadAsync(
            stream,
            $"cover{validacion.Extension}",
            validacion.ContentType!);

        negocio.CoverImagenUrl = resultado.Url;
        negocio.CoverImagenKey = resultado.Key;
    }
    
    private async Task GuardarConCover(Negocio negocio, string? claveAnterior)
    {
        var claveNueva = negocio.CoverImagenKey;
        var cambioCover = claveNueva != claveAnterior;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch
        {
            if (cambioCover)
                await BorrarImagen(claveNueva);
            throw;
        }

        if (cambioCover)
            await BorrarImagen(claveAnterior);
    }

    private async Task BorrarImagen(string? key)
    {
        if (string.IsNullOrEmpty(key))
            return;

        try
        {
            await _imageStorageService.DeleteAsync(key);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo borrar la imagen {Key}", key);
        }
    }
}