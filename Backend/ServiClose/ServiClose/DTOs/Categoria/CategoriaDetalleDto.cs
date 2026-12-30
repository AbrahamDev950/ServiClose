using ServiClose.DTOs.Negocio;

namespace ServiClose.DTOs.Categoria;

/// <summary>
/// Representa una categoría con los negocios asociados.
/// </summary>
public class CategoriaDetalleDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
    public List<NegocioCategoriaDto> Negocios { get; set; } = new();
}
