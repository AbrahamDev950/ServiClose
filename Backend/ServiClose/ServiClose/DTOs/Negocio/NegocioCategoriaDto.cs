namespace ServiClose.DTOs.Negocio;

/// <summary>
/// DTO para representar un negocio dentro de una categoría. Contiene información básica sobre el negocio, incluyendo su nombre, descripción, contacto y estado.
/// </summary>
public class NegocioCategoriaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public string? CoverImagenUrl { get; set; }
    public bool Activo { get; set; } = true;
}