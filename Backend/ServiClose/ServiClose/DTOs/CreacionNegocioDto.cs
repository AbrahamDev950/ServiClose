using System.ComponentModel.DataAnnotations;

namespace ServiClose.DTOs;

/// <summary>
/// DTO para la creación de un nuevo negocio. Contiene información necesaria para registrar un negocio en el sistema.
/// </summary>
public class CreacionNegocioDto
{
    [Required]
    [RegularExpression(@"^\S+(?: \S+)*$",
        ErrorMessage = "El nombre no puede tener espacios al inicio, al final ni espacios consecutivos.")]
    public string Nombre { get; set; } = null!;
    [Required]
    [RegularExpression(@"^\S+(?: \S+)*$",
        ErrorMessage = "La descripción no puede tener espacios al inicio, al final ni espacios consecutivos.")]
    public string Descripcion { get; set; } = null!;
    [Required]
    [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
        ErrorMessage = "El correo electrónico no es válido.")]
    public string Email { get; set; } = null!;
    [Required]
    [StringLength(10, MinimumLength = 7, ErrorMessage = "El número de teléfono debe tener entre 7 y 10 dígitos.")]
    [RegularExpression(@"^\+?\d{1,3}?[- .]?\(?\d{1,4}?\)?[- .]?\d{1,4}[- .]?\d{1,9}$",
        ErrorMessage = "El número de teléfono no es válido.")]
    public string Telefono { get; set; } = null!;
  
    public IFormFile? CoverImagenUrl { get; set; }
    public string? CoverImagenKey { get; set; }
    public string? Website { get; set; }
    
}