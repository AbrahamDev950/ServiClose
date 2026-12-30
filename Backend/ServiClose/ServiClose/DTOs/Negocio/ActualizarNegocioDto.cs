using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using ServiClose.DTOs.Categoria;
using ServiClose.Helpers;

namespace ServiClose.DTOs.Negocio;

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
    [Required(ErrorMessage = "La descripción del negocio debe tener entre 1 y 500 caracteres.")]
    [StringLength(500, MinimumLength = 1, ErrorMessage = "La descripción del negocio debe tener entre 1 y 500 caracteres.")]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9]+(?: [A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9]+)*$",
        ErrorMessage = "La descripción del negocio debe tener entre 1 y 500 caracteres.")]
    public string Descripcion { get; set; } = null!;
    [Required]
    [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
        ErrorMessage = "El correo electrónico no es válido.")]
    public string Email { get; set; } = null!;
    [Required]
    [RegularExpression(@"^\+?(?=(?:\D*\d){7,15}\D*$)[\d\s().-]+$",
        ErrorMessage = "El número de teléfono no es válido.")]
    public string Telefono { get; set; } = null!;
    [Required]
    public bool Activo { get; set; }
  
    public string? Website { get; set; }
 
    public IFormFile? CoverImagenUrl { get; set; } 
    
    [Required]
    [MinLength(1, ErrorMessage = "Debe seleccionar al menos una categoría.")]
    [ModelBinder(binderType: typeof(TypeBinder))]
    public List<int> CategoriaIds { get; set; } = new();
}