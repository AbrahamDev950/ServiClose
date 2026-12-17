using System.ComponentModel.DataAnnotations;

namespace ServiClose.DTOs;

/// <summary>
/// Representa un Data Transfer Object (DTO) para la creación de una nueva categoría de negocio.
/// No incluye el Id ni el estado Activo, ya que estos se gestionan automáticamente en la entidad Categoria.
/// </summary>
public class CreacionCategoriaDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 80 caracteres.")]
    public string Nombre  { get; set; } = null!;

    [StringLength(300, MinimumLength = 10, ErrorMessage = "La descripción debe tener entre 10 y 300 caracteres.")]
    public string? Descripcion { get; set; }
}