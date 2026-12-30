using ServiClose.DTOs.Negocio;
using ServiClose.Entidades;

namespace ServiClose.Services;

/// <summary>
/// Interfaz para el servicio de negocios, proporciona
/// métodos para manejar operaciones relacionadas con la entidad Negocio.
/// </summary>
public interface INegocioServicio
{
    Task<IEnumerable<NegocioDto>> ObtenerNegocios();
    Task<NegocioDto> ObtenerNegocioPorId(int id);
    Task<NegocioDto> CrearNegocio(CreacionNegocioDto requestCreacionDto);
    Task<NegocioDto> ActualizarNegocio(int id, ActualizarNegocioDto requestActualizarDto);
    Task<NegocioDto> ParchearNegocio(int id, PatchNegocioDto requestPatchDto);
    Task EliminarNegocio(int id);
    
    
}