namespace ServiClose.Entidades;

/// <summary>
/// Representa la relación muchos a muchos entre Negocio y Categoria.
/// </summary>
public class NegocioCategoria
{
    // Contiene NegocioId para establecer la relación con la entidad Negocio.
    public int NegocioId { get; set; }
    // Tiene como propiedad de navegación la entidad Negocio,
    // lo que permite acceder a los detalles del negocio asociado a esta relación.
    public Negocio Negocio { get; set; } = null!;

    // Contiene CategoriaId para establecer la relación con la entidad Categoria.
    public int CategoriaId { get; set; }
    // Tiene como propiedad de navegación la entidad Categoria,
    // lo que permite acceder a los detalles de la categoría asociada a esta relación.
    public Categoria Categoria { get; set; } = null!;
}