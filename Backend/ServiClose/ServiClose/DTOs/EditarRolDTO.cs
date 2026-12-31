using System.ComponentModel.DataAnnotations;

namespace ServiClose.DTOs;

public class EditarRolDTO
{
    [Required]
    [MaxLength(450)]
    public string UsuarioId { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    public string NombreRol { get; set; } = string.Empty;
}
