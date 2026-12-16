namespace ServiClose.Entidades;

public class NegocioCategoria
{
    public int NegocioId { get; set; }
    public Negocio Negocio { get; set; } = null!;

    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;
}