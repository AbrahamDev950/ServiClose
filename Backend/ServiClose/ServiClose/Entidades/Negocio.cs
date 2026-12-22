using System.ComponentModel.DataAnnotations;

namespace ServiClose.Entidades;

/// <summary>
/// Representa un negocio en la aplicación ServiClose.
/// </summary>
public class Negocio
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;
    
    public string Email { get; set; } = null!;
    
    public string Telefono { get; set; } = null!;
    
    // Representa la dirección física del negocio. Puede ser nula si el negocio no tiene una ubicación física.
    public string? Website { get; set; }
    
    // Representa la URL de la imagen de portada del negocio. Puede ser nula si no se ha proporcionado ninguna imagen.
    public string? CoverImagenUrl { get; set; }
    // Identificador del objeto en Cloudflare R2.
    public string? CoverImagenKey { get; set; }
    [Required] public bool Activo { get; set; } = true;
    
    [Required]
    public DateTimeOffset FechaCreacion { get; set; }
    

   
    // Representa la fecha y hora de la última actualización del negocio.
    // Puede ser nula si el negocio nunca ha sido actualizado desde su creación.
   
    public DateTimeOffset? FechaActualizacion { get; set; }

    // Representa la relación muchos a muchos entre Negocio y Categoria.
 
    public ICollection<NegocioCategoria> NegocioCategorias { get; set; } = new List<NegocioCategoria>();
}