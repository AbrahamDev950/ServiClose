using System.ComponentModel.DataAnnotations;

namespace ServiClose.Entidades;

public class Negocio
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;
    
    public string Email { get; set; } = null!;
    
    public string Telefono { get; set; } = null!;
    
    public string? Website { get; set; }
    
    public string? CoverImagenUrl { get; set; }

    [Required] public bool Activo { get; set; } = true;
    
    [Required]
    public DateTimeOffset FechaCreacion { get; set; }
    
    public DateTimeOffset? FechaActualizacion { get; set; }
    
    public ICollection<NegocioCategoria> NegocioCategorias { get; set; } = new List<NegocioCategoria>();
}