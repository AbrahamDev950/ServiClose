using Microsoft.AspNetCore.Mvc;
using ServiClose.DTOs.Categoria;
using ServiClose.Services;

namespace ServiClose.Controllers;

/// <summary>
/// Controlador para manejar las operaciones relacionadas con las categorías de negocios.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CategoriaController : ControllerBase
{
    private readonly ICategoriaServicio _categoriaService;

    public CategoriaController(ICategoriaServicio categoriaService)
    {
        _categoriaService = categoriaService;
    }

    /// <summary>
    /// Obtiene todas las categorías de negocios.
    /// </summary>
    /// <response code="200">Devuelve la lista de categorías de negocios.</response>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> ObtenerTodas()
    {
        var categorias = await _categoriaService.ObtenerTodas();
        return Ok(categorias);
    }

    /// <summary>
    /// Obtiene una categoría de negocio por su Id.
    /// </summary>
    /// <response code="200">Devuelve la categoría solicitada.</response>
    /// <response code="404">Devuelve un error si la categoría no se encuentra.</response>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaDetalleDto>> ObtenerCategoriaPorId(int id)
    {
        var categoria = await _categoriaService.ObtenerCategoriaPorId(id);
        return categoria is null
            ? NotFound(new { mensaje = $"No se encontró la categoría con Id {id}." })
            : Ok(categoria);
    }
    
    /// <summary>
    /// Crea una nueva categoría de negocio.
    /// </summary>
    /// <response code="201">Devuelve la categoría de negocio recién creada.</response>
    /// <response code="400">Devuelve un error si los datos son inválidos.</response>
    /// <response code="409">Devuelve un error si ya existe una categoría con el mismo nombre.</response>
    [HttpPost]
    public async Task<ActionResult<CategoriaDto>> CrearCategoria(CreacionCategoriaDto categoria)
    {
        var nuevaCategoria = await _categoriaService.CrearCategoria(categoria);
        return CreatedAtAction(
            nameof(ObtenerCategoriaPorId),
            new { id = nuevaCategoria.Id },
            nuevaCategoria);
    }

    /// <summary>
    /// Actualiza una categoría en base a su id.
    /// </summary>
    /// <response code="200">Devuelve la categoría de negocio recién actualizada.</response>
    /// <response code="404">Devuelve un error si la categoría no se encuentra.</response>
    /// <response code="400">Devuelve un error si los datos de la categoría son inválidos.</response>
    /// <response code="409">Devuelve un error si ya existe una categoría con el mismo nombre.</response>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<CategoriaDto>> ActualizarCategoria(int id, ActualizarCategoriaDto categoria)
    {
        var categoriaActualizada = await _categoriaService.ActualizarCategoria(id, categoria);
        return Ok(categoriaActualizada);
    }

    /// <summary>
    /// Actualiza parcialmente una categoría de negocio.
    /// </summary>
    /// <response code="200">Devuelve la categoría actualizada.</response>
    /// <response code="404">Devuelve un error si la categoría no se encuentra.</response>
    /// <response code="400">Devuelve un error si los datos son inválidos.</response>
    /// <response code="409">Devuelve un error si ya existe una categoría con el mismo nombre.</response>
    [HttpPatch("{id:int}")]
    public async Task<ActionResult<CategoriaDto>> ActualizarParcialmenteCategoria(int id, PatchCategoriaDto categoria)
    {
        var categoriaActualizada = await _categoriaService.ParchearCategoria(id, categoria);
        return Ok(categoriaActualizada);
    }

    /// <summary>
    /// Elimina una categoría de negocio.
    /// </summary>
    /// <response code="204">La categoría se eliminó correctamente.</response>
    /// <response code="404">Devuelve un error si la categoría no se encuentra.</response>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarCategoria(int id)
    {
        await _categoriaService.EliminarCategoria(id);
        return NoContent();
    }
}