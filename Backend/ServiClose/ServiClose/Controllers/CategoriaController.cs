using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiClose.Data;
using ServiClose.Entidades;

namespace ServiClose.Controllers;

/// <summary>
/// Controlador para manejar las operaciones relacionadas con las categorías de negocios.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CategoriaController : Controller
{
    private readonly ApplicationDbContext _context;

    public CategoriaController(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todas las categorías de negocios.
    /// </summary>
    /// <returns>Una lista de todas las categorías de negocios.</returns>
    /// <response code="200">Devuelve la lista de categorías de negocios.</response>
    [HttpGet]
    public async Task<ActionResult<Categoria>> GetCategoria()
    {
        var categorias = await _context.Categorias.ToListAsync();
        return Ok(categorias);
    }
    /// <summary>
    /// Crea una nueva categoría de negocio.
    /// </summary>
    /// <param name="categoria"></param>
    /// <response code="201">Devuelve la categoría de negocio recién creada.</response>
    [HttpPost]
    public async Task<ActionResult<Categoria>> PostCategoria(Categoria categoria)
    {
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetCategoria), new { id = categoria.Id }, categoria);
    }
}