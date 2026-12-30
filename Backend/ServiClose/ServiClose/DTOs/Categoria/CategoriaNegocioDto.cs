namespace ServiClose.DTOs.Categoria;

/// <summary>
/// Representa un DTO para la relación entre una categoría y un negocio.
/// Contiene información básica sobre el negocio, incluyendo su nombre y id.
/// </summary>
public class CategoriaNegocioDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    
}