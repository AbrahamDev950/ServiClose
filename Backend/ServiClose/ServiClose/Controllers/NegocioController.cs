using Microsoft.AspNetCore.Mvc;
using ServiClose.DTOs;
using ServiClose.Services;

namespace ServiClose.Controllers;

/// <summary>
/// Controlador para manejar las operaciones relacionadas con los negocios.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class NegocioController : ControllerBase
{
    private readonly INegocioServicio _negocioServicio;

    public NegocioController(INegocioServicio negocioServicio)
    {
        _negocioServicio = negocioServicio;
    }
    
    /// <summary>
    /// Obtiene todos los negocios.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<NegocioDto>>> ObtenerNegocios()
    {
        var negocios = await _negocioServicio.ObtenerNegocios();
        return Ok(negocios);
    }

    /// <summary>
    /// Obtiene un negocio específico por su Id.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<NegocioDto>> ObtenerNegocioPorId(int id)
    {
        var negocio = await _negocioServicio.ObtenerNegocioPorId(id);
        return Ok(negocio);
    }
    
    /// <summary>
    /// Crea un nuevo negocio.
    /// </summary>
    /// <param name="requestCreacionDto"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult<NegocioDto>> CrearNegocio([FromForm] CreacionNegocioDto requestCreacionDto)
    {
        var nuevoNegocio = await _negocioServicio.CrearNegocio(requestCreacionDto);
        return CreatedAtAction(nameof(ObtenerNegocioPorId), new { id = nuevoNegocio.Id }, nuevoNegocio);
    }
    
    /// <summary>
    /// Actualiza un negocio existente.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="requestActualizarDto"></param>
    /// <returns></returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<NegocioDto>> ActualizarNegocio(int id, [FromForm] ActualizarNegocioDto requestActualizarDto)
    {
        var negocioActualizado = await _negocioServicio.ActualizarNegocio(id, requestActualizarDto);
        return Ok(negocioActualizado);
    }

    /// <summary>
    /// Parchea un negocio existente.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="requestPatchDto"></param>
    /// <returns></returns>
    [HttpPatch("{id}")]
    public async Task<ActionResult<NegocioDto>> ParchearNegocio(int id, [FromForm] PatchNegocioDto requestPatchDto)
    {
        var negocioParcheado = await _negocioServicio.ParchearNegocio(id, requestPatchDto);
        return Ok(negocioParcheado);
    }
    
    /// <summary>
    /// Elimina un negocio existente.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> EliminarNegocio(int id)
    {
        await _negocioServicio.EliminarNegocio(id);
        return NoContent();
    }
}