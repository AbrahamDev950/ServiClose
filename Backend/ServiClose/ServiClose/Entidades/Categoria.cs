using System.ComponentModel.DataAnnotations;


namespace ServiClose.Entidades;

public class Categoria
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    
    public string? Descripcion { get; set; }

    [Required] public bool Activo { get; set; } = true;
    
    public ICollection<NegocioCategoria> NegocioCategorias { get; set; } = new List<NegocioCategoria>();
}