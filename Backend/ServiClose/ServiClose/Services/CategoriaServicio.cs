using Microsoft.EntityFrameworkCore;
using ServiClose.Data;
using ServiClose.DTOs.Categoria;
using ServiClose.DTOs.Negocio;
using ServiClose.Entidades;
using ServiClose.Excepciones;
using ServiClose.Mappers;

namespace ServiClose.Services;
/// <summary>
/// Implementación del servicio de categorías, proporciona
/// métodos para manejar operaciones relacionadas con la entidad Categoria.
/// </summary>
public class CategoriaServicio : ICategoriaServicio
{
    private readonly ApplicationDbContext _context;
    private readonly CategoriaMapper _categoriaMapper;

    /// <summary>
    /// Inicializa una nueva instancia de la clase CategoriaServicio.
    /// </summary>
    /// <param name="context"></param>
    /// <param name="categoriaMapper"></param>
    public CategoriaServicio(ApplicationDbContext context, CategoriaMapper categoriaMapper)
    {
        _context = context;
        _categoriaMapper = categoriaMapper;
    }

    /// <summary>
    /// Obtiene todas las categorías de negocios.
    /// </summary>
    /// <returns></returns>
    public async Task<IEnumerable<CategoriaDto>> ObtenerTodas()
    {
        var categorias = await _context.Categorias
            
            .AsNoTracking()
            .ToListAsync();
        return categorias.Select(_categoriaMapper.ToDto);
    }

    /// <summary>
    /// Obtiene una categoría de negocio por su Id.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<CategoriaDetalleDto> ObtenerCategoriaPorId(int id)
    {
        var categoria = await ObtenerOLanzar(id);

        var negocios = await _context.NegocioCategorias
            .Where(nc => nc.CategoriaId == id)
            .AsNoTracking()
            .Select(nc => new NegocioCategoriaDto
            {
                Id = nc.Negocio.Id,
                Nombre = nc.Negocio.Nombre,
                Descripcion = nc.Negocio.Descripcion,
                CoverImagenUrl = nc.Negocio.CoverImagenUrl,
                Activo = nc.Negocio.Activo
            })
            .ToListAsync();

        return new CategoriaDetalleDto
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
            Descripcion = categoria.Descripcion,
            Activo = categoria.Activo,
            Negocios = negocios
        };
    }

    /// <summary>
    /// Crea una nueva categoría de negocio.
    /// </summary>
    /// <param name="requestCreacionDto"></param>
    /// <returns></returns>
    public async Task<CategoriaDto> CrearCategoria(CreacionCategoriaDto requestCreacionDto)
    {
        var nombre = requestCreacionDto.Nombre.Trim().ToLowerInvariant();
        nombre = await ValidarNombreUnico(nombre);

        var entidad = _categoriaMapper.ToEntity(requestCreacionDto);
        entidad.Nombre = nombre;
        entidad.Descripcion = requestCreacionDto.Descripcion!.Trim().ToLowerInvariant();

        _context.Categorias.Add(entidad);
        await _context.SaveChangesAsync();

        return _categoriaMapper.ToDto(entidad);
    }

    /// <summary>
    /// Actualiza una categoría de negocio existente.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="requestActualizarDto"></param>
    /// <returns></returns>
    public async Task<CategoriaDto> ActualizarCategoria(int id, ActualizarCategoriaDto requestActualizarDto)
    {
        var categoria = await ObtenerOLanzar(id);
        var nombre = requestActualizarDto.Nombre.Trim().ToLowerInvariant();
        nombre = await ValidarNombreUnico(nombre, id);

        _categoriaMapper.UpdateEntity(requestActualizarDto, categoria);
        categoria.Nombre = nombre;
        categoria.Descripcion = requestActualizarDto.Descripcion!.Trim().ToLowerInvariant();

        await _context.SaveChangesAsync();

        return _categoriaMapper.ToDto(categoria);
    }
    
    /// <summary>
    /// Actualiza parcialmente una categoría de negocio existente.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="requestPatchDto"></param>
    /// <returns></returns>
    public async Task<CategoriaDto> ParchearCategoria(int id, PatchCategoriaDto requestPatchDto)
    {
        var categoria = await ObtenerOLanzar(id);

        if (requestPatchDto.Nombre is not null)
        {
            // Validar y normalizar el nombre
            var nombre = ValidarTexto(requestPatchDto.Nombre, "El nombre");
            nombre = await ValidarNombreUnico(nombre, id);
            categoria.Nombre = nombre;
        }

        if (requestPatchDto.Descripcion is not null)
            categoria.Descripcion = ValidarTexto(requestPatchDto.Descripcion, "La descripción").ToLowerInvariant();

        if (requestPatchDto.Activo.HasValue)
            categoria.Activo = requestPatchDto.Activo.Value;

        await _context.SaveChangesAsync();

        return _categoriaMapper.ToDto(categoria);
    }

    /// <summary>
    /// Elimina una categoría de negocio existente.
    /// </summary>
    /// <param name="id"></param>
    public async Task EliminarCategoria(int id)
    {
        var categoria = await ObtenerOLanzar(id);
        _context.Categorias.Remove(categoria);
        await _context.SaveChangesAsync();
    }

    // ---------- Helpers privados ----------
    /// <summary>
    /// Obtiene una categoría por su Id o lanza una excepción si no se encuentra.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="NotFoundException"></exception>
    private async Task<Categoria> ObtenerOLanzar(int id) =>
        await _context.Categorias.FindAsync(id)
            ?? throw new NotFoundException($"No se encontró la categoría con Id {id}.");
    
    /// <summary>
    /// Valida que el nombre de la categoría sea único en la base de datos.
    /// </summary>
    /// <param name="nombre"></param>
    /// <param name="excluirId"></param>
    /// <exception cref="InvalidOperationException"></exception>
    private async Task<string> ValidarNombreUnico(string nombre, int? excluirId = null)
    {
        var existe = await _context.Categorias
            .AnyAsync(c => c.Id != excluirId && c.Nombre.ToLower() == nombre.ToLower());

        if (existe)
            throw new ConflictException($"Ya existe una categoría con el nombre '{nombre}'.");
        return nombre;
    }
    
    /// <summary>
    /// Valida que un texto no esté vacío y lo normaliza eliminando espacios al inicio y al final.
    /// </summary>
    /// <param name="valor"></param>
    /// <param name="campo"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    private static string ValidarTexto(string valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException($"{campo} no puede estar vacío.");

        return valor.Trim();
    }
    
}