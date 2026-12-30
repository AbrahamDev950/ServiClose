using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using ServiClose.Helpers;

namespace ServiClose.DTOs.Negocio;

/// <summary>
/// DTO para la creación de un nuevo negocio. Contiene información necesaria para registrar un negocio en el sistema.
/// </summary>
public class CreacionNegocioDto
{
    [Required(ErrorMessage = "La descripción del negocio debe tener entre 1 y 500 caracteres.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "El nombre del negocio debe tener entre 1 y 100 caracteres.")]
    [RegularExpression(@"^\S+(?: \S+)*$",
        ErrorMessage = "El nombre no puede tener espacios al inicio, al final ni espacios consecutivos.")]
    public string Nombre { get; set; } = null!;
    [Required]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "La descripción del negocio debe tener entre 1 y 500 caracteres.")]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9]+(?: [A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9]+)*$",
        ErrorMessage = "La descripción del negocio debe tener entre 1 y 500 caracteres.")]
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
  
    // Representa la imagen de portada del negocio. Puede ser nula si no se proporciona ninguna imagen.
    public IFormFile? CoverImagen { get; set; }
    public string? Website { get; set; }
    
    [Required]
    [ModelBinder(binderType: typeof(TypeBinder))]
    public List<int> CategoriaIds { get; set; } = new();

}