using System.ComponentModel.DataAnnotations;
using ServiClose.Validaciones;

namespace ServiClose.DTOs.Categoria;

/// <summary>
/// DTO para actualización parcial (PATCH). Solo se aplican las propiedades no nulas.
/// </summary>
public class PatchCategoriaDto
{
    [RegularExpression(@"^\S+(?: \S+)*$",
        ErrorMessage = "El nombre no puede tener espacios al inicio, al final ni espacios consecutivos.")]
    [LongitudNormalizada(3, 50, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres.")]
    public string? Nombre { get; set; }

    [RegularExpression(@"^\S+(?: \S+)*$",
        ErrorMessage = "La descripción no puede tener espacios al inicio, al final ni espacios consecutivos.")]
    [LongitudNormalizada(10, 300, ErrorMessage = "La descripción debe tener entre 10 y 300 caracteres.")]
    public string? Descripcion { get; set; }

    // Cuando el cliente no lo envía vale null y no se toca en base de datos
    public bool? Activo { get; set; }
}