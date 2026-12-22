using System.ComponentModel.DataAnnotations;

namespace ServiClose.DTOs;

/// <summary>
/// DTO para parchear un negocio existente. Permite actualizar parcialmente los campos de un negocio.
/// </summary>
public class PatchNegocioDto
{
    [StringLength(100, MinimumLength = 1, ErrorMessage = "El nombre del negocio debe tener entre 1 y 100 caracteres.")]
    [RegularExpression(@"^\S+(?: \S+)*$",
        ErrorMessage = "El nombre no puede tener espacios al inicio, al final ni espacios consecutivos.")]
    public string? Nombre { get; set; }
    [StringLength(500, MinimumLength = 1, ErrorMessage = "La descripción del negocio debe tener entre 1 y 500 caracteres.")]
    [RegularExpression(@"^\S+(?: \S+)*$",
        ErrorMessage = "La descripción no puede tener espacios al inicio, al final ni espacios consecutivos.")]
    public string? Descripcion { get; set; }
    [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
    public string? Email { get; set; }
    [RegularExpression(@"^\+?\d{1,3}?[- .]?\(?\d{1,4}?\)?[- .]?\d{1,4}[- .]?\d{1,9}$",
        ErrorMessage = "El número de teléfono no es válido.")]
    public string? Telefono { get; set; }
    public bool? Activo { get; set; }
  
    public string? Website { get; set; }
 
    public IFormFile? CoverImagenUrl { get; set; }
}