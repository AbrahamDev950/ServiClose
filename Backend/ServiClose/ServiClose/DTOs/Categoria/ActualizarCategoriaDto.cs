using System.ComponentModel.DataAnnotations;
using ServiClose.Validaciones;

namespace ServiClose.DTOs.Categoria;

/// <summary>
/// Representa un Data Transfer Object (DTO) para la actualización de una categoría de negocio.
/// No incluye el Id ni el estado Activo, ya que estos se gestionan automáticamente en la entidad Categoria.
/// </summary>
public class ActualizarCategoriaDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [RegularExpression(@"^\S+(?: \S+)*$",
        ErrorMessage = "El nombre no puede tener espacios al inicio, al final ni espacios consecutivos.")]
    [LongitudNormalizada(3, 50, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres.")]
    public string Nombre  { get; set; } = null!;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [RegularExpression(@"^\S+(?: \S+)*$",
        ErrorMessage = "La descripción no puede tener espacios al inicio, al final ni espacios consecutivos.")]
    [LongitudNormalizada(10, 300, ErrorMessage = "La descripción debe tener entre 10 y 300 caracteres.")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio.")]
    public bool? Activo { get; set; }
}