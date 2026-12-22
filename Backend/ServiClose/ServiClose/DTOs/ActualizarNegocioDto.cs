using System.ComponentModel.DataAnnotations;

namespace ServiClose.DTOs;

/// <summary>
/// DTO para actualizar un negocio existente.
/// </summary>
public class ActualizarNegocioDto
{
    [Required]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "El nombre del negocio debe tener entre 1 y 100 caracteres.")]
    [RegularExpression(@"^\S+(?: \S+)*$",
        ErrorMessage = "El nombre no puede tener espacios al inicio, al final ni espacios consecutivos.")]
    public string Nombre { get; set; } = null!;
    [Required]
    [StringLength(500, MinimumLength = 1, ErrorMessage = "La descripción del negocio debe tener entre 1 y 500 caracteres.")]
    [RegularExpression(@"^\S+(?: \S+)*$",
        ErrorMessage = "La descripción no puede tener espacios al inicio, al final ni espacios consecutivos.")]
    public string Descripcion { get; set; } = null!;
    [Required]
    [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
    public string Email { get; set; } = null!;
    [Required]
    [RegularExpression(@"^\+?\d{1,3}?[- .]?\(?\d{1,4}?\)?[- .]?\d{1,4}[- .]?\d{1,9}$",
        ErrorMessage = "El número de teléfono no es válido.")]
    public string Telefono { get; set; } = null!;
    [Required]
    public bool Activo { get; set; }
  
    public string? Website { get; set; }
 
    public IFormFile? CoverImagenUrl { get; set; } 
}