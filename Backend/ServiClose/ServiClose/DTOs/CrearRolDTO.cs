using System.ComponentModel.DataAnnotations;

namespace ServiClose.DTOs;

public class CrearRolDTO
{
    [Required]
    [MaxLength(256)]
    public string NombreRol { get; set; } = string.Empty;
}
