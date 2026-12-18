using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiClose.Data;
using ServiClose.DTOs;
using ServiClose.Mappers;
using ServiClose.Services;
using ServiClose.Servicios;

namespace ServiClose.Controllers;

/// <summary>
/// Controlador para manejar las operaciones relacionadas con las categorías de negocios.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CategoriaController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    /// <summary>
    /// Inicializa una nueva instancia del controlador CategoriaController con el servicio de categorías proporcionado.
    /// </summary>
    /// <param name="categoriaService"></param>
    public CategoriaController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    /// <summary>
    /// Obtiene todas las categorías de negocios.
    /// </summary>
    /// <returns>Una lista de todas las categorías de negocios.</returns>
    /// <response code="200">Devuelve la lista de categorías de negocios.</response>
    [HttpGet]
    public async Task<ActionResult<List<CategoriaDto>>> ObtenerTodas()
    {
        var categorias = await _categoriaService.ObtenerTodas();
        return Ok(categorias);
    }

    /// <summary>
    /// Crea una nueva categoría de negocio.
    /// </summary>
    /// <param name="categoria"></param>
    /// <response code="201">Devuelve la categoría de negocio recién creada.</response>
    [HttpPost]
    public async Task<ActionResult<CategoriaDto>> CrearCategoria(CreacionCategoriaDto categoria)
    {
        try
        {
            var nuevaCategoria = await _categoriaService.CrearCategoria(categoria);
            return CreatedAtAction(nameof(ObtenerTodas), new { id = nuevaCategoria.Id }, nuevaCategoria);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }
    /// <summary>
    /// Actualiza una categoria en base a su id.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="categoria"></param>
    /// <response code="200">Devuelve la categoría de negocio recién actualizada.</response>
    /// <response code="404">Devuelve un error si la categoría no se encuentra.</response>
    /// <response code="400">Devuelve un error si los datos de la categoría son inválidos.</response>
    /// <response code="409">Devuelve un error si ya existe una categoría con el mismo nombre.</response>

    [HttpPut("{id}")]
    public async Task<ActionResult<CategoriaDto>> ActualizarCategoria(int id, ActualizarCategoriaDto categoria)
    {
        try
        {
            var categoriaActualizada = await _categoriaService.ActualizarCategoria(id, categoria);
            return Ok(categoriaActualizada);
        }
        catch (CategoriaServicio.NotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }
}