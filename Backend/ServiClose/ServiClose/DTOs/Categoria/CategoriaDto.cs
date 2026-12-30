using System.ComponentModel.DataAnnotations;

namespace ServiClose.DTOs.Categoria;

/// <summary>
/// Representa un DTO para "Categoría" de negocio.
/// </summary>
public class CategoriaDto
{
    public int Id { get; set; }
    public string Nombre  { get; set; } = null!;

    public string? Descripcion { get; set; }
    
    public bool Activo { get; set; } = true;

}