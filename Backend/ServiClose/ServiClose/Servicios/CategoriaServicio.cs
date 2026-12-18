using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using ServiClose.Data;
using ServiClose.DTOs;
using ServiClose.Mappers;
using ServiClose.Services;

namespace ServiClose.Servicios;

/// <summary>
/// Implementación del servicio para manejar operaciones relacionadas con la entidad Categoria.
/// </summary>
public class CategoriaServicio : ICategoriaService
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
    /// Obtiene todas las categorías de negocios activas desde la base de datos y las convierte a DTOs utilizando el mapeador.
    /// </summary>
    public async Task<IEnumerable<CategoriaDto>> ObtenerTodas()
    {
        return await _context.Categorias
            .AsNoTracking()
            .Select(c => _categoriaMapper.ToDto(c))
            .ToListAsync();
    }

    /// <summary>
    /// Crea una nueva categoría de negocio en la base de datos a partir del DTO de creación proporcionado.
    /// Antes de crear la categoría, se valida.
    /// </summary>
    /// <param name="requestCreacionDto"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="InvalidOperationException"></exception>
    public async Task<CategoriaDto> CrearCategoria(CreacionCategoriaDto requestCreacionDto)
    {
        if (string.IsNullOrWhiteSpace(requestCreacionDto.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(requestCreacionDto.Descripcion))
            throw new ArgumentException("La descripción es obligatoria.");        
        var nombre = requestCreacionDto.Nombre;
        var descripcion = requestCreacionDto.Descripcion;

        var existeNombre = await _context.Categorias
            .AnyAsync(c => c.Nombre.ToLower() == nombre.ToLower());

        if (existeNombre)
            throw new InvalidOperationException($"Ya existe una categoría con el nombre '{nombre}'.");

        var entidad = _categoriaMapper.ToEntity(requestCreacionDto);
        entidad.Nombre = nombre;
        entidad.Descripcion = descripcion;

        await _context.Categorias.AddAsync(entidad);
        await _context.SaveChangesAsync();

        return _categoriaMapper.ToDto(entidad);
    }

    /// <summary>
    /// Actualiza una categoría de negocio existente en la base de datos.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="requestActualizarDto"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="InvalidOperationException"></exception>
    public async Task<CategoriaDto> ActualizarCategoria(int id, ActualizarCategoriaDto requestActualizarDto)
    {
        if (string.IsNullOrWhiteSpace(requestActualizarDto.Nombre))
        {
            throw new ArgumentException("El nombre es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(requestActualizarDto.Descripcion))
        {
            throw new ArgumentException("La descripción es obligatoria.");
        }

        var nombre = requestActualizarDto.Nombre;
        
        var descripcion = requestActualizarDto.Descripcion;

        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria == null)
            throw new NotFoundException($"No se encontró la categoría con Id {id}.");

        if (await _context.Categorias.AnyAsync(c => c.Id != id && c.Nombre.ToLower() == nombre.ToLower()))
            throw new InvalidOperationException($"Ya existe una categoría con el nombre '{nombre}'.");

        _categoriaMapper.UpdateEntity(requestActualizarDto, categoria);
        categoria.Nombre = nombre;
        categoria.Descripcion = descripcion;

        await _context.SaveChangesAsync();

        return _categoriaMapper.ToDto(categoria);
    }
    /// <summary>
    /// Excepción personalizada para indicar que una categoría no fue encontrada en la base de datos.
    /// </summary>
    public class NotFoundException : Exception
    {
        public NotFoundException(string mensaje) : base(mensaje) { }
    }
}