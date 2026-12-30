using ServiClose.DTOs.Categoria;
using ServiClose.DTOs.Negocio;

namespace ServiClose.Services;

/// <summary>
/// Interfaz para el servicio de categorías, proporciona
/// métodos para manejar operaciones relacionadas con la entidad Categoria.
/// </summary>
public interface ICategoriaServicio
{
    Task<IEnumerable<CategoriaDto>> ObtenerTodas();
    Task<CategoriaDetalleDto> ObtenerCategoriaPorId(int id);
    Task<CategoriaDto> CrearCategoria(CreacionCategoriaDto requestCreacionDto);
    Task<CategoriaDto> ActualizarCategoria(int id, ActualizarCategoriaDto requestActualizarDto);
    Task<CategoriaDto> ParchearCategoria(int id, PatchCategoriaDto requestPatchDto);
    Task EliminarCategoria(int id);
}