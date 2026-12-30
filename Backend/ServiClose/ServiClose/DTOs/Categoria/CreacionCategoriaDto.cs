using System.ComponentModel.DataAnnotations;
using ServiClose.Validaciones;

namespace ServiClose.DTOs.Categoria;

/// <summary>
/// Representa un Data Transfer Object (DTO) para la creación de una nueva categoría de negocio.
/// No incluye el Id ni el estado Activo, ya que estos se gestionan automáticamente en la entidad Categoria.
/// </summary>
public class CreacionCategoriaDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [LongitudNormalizada(3, 50, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres.")]
    [RegularExpression(@"^\S+(?: \S+)*$",
        ErrorMessage = "El nombre no puede tener espacios al inicio, al final ni espacios consecutivos.")]
    public string Nombre  { get; set; } = null!;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [LongitudNormalizada(10, 300, ErrorMessage = "La descripción debe tener entre 10 y 300 caracteres.")]
    [RegularExpression(@"^\S+(?: \S+)*$",
        ErrorMessage = "La descripción no puede tener espacios al inicio, al final ni espacios consecutivos.")]
    public string? Descripcion { get; set; }
}