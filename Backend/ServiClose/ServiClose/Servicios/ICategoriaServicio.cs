using ServiClose.DTOs;

namespace ServiClose.Services;

/// <summary>
/// Interfaz para el servicio de categorías, proporciona
/// métodos para manejar operaciones relacionadas con la entidad Categoria.
/// </summary>
public interface ICategoriaService
{
    Task<IEnumerable<CategoriaDto>> ObtenerTodas();
    // Task<CategoriaDTO?> ObtenerPorIdAsync(int id);
    Task<CategoriaDto> CrearCategoria(CreacionCategoriaDto requestCreacionDto);
    Task<CategoriaDto> ActualizarCategoria(int id, ActualizarCategoriaDto requestActualizarDto);
    // Task<bool> EliminarAsync(int id);
}