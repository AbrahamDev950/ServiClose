using System.ComponentModel.DataAnnotations;


namespace ServiClose.Entidades;

/// <summary>
/// Representa una categoría para un negocio 
/// </summary>
public class Categoria
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    
    public string? Descripcion { get; set; }

    [Required] public bool Activo { get; set; } = true;
    
    /// <summary>
    /// Representa la relación muchos a muchos entre Negocio y Categoria.
    /// </summary>
    public ICollection<NegocioCategoria> NegocioCategorias { get; set; } = new List<NegocioCategoria>();
}