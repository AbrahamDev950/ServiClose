using ServiClose.DTOs.Categoria;

namespace ServiClose.DTOs.Negocio;

/// <summary>
/// DTO para representar un negocio. Contiene información básica sobre el negocio, incluyendo su nombre, descripción, contacto y estado.
/// </summary>
public class NegocioDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string? Website { get; set; }
    public string? CoverImagenUrl { get; set; }
    public bool Activo { get; set; } = true;
    public DateTimeOffset FechaCreacion { get; set; }
    public DateTimeOffset? FechaActualizacion { get; set; }
    public List<CategoriaNegocioDto> Categorias { get; set; } = new();
}