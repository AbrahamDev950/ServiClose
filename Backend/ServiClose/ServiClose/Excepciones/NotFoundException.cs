namespace ServiClose.Excepciones;

/// <summary>
/// Excepción personalizada para indicar que un recurso no fue encontrado, como cuando se intenta acceder a un negocio o categoría que no existe.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string mensaje) : base(mensaje) { }
}