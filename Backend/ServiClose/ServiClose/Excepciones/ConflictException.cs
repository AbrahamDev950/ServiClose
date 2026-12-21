namespace ServiClose.Excepciones;

/// <summary>
/// Excepción personalizada para indicar conflictos de datos, como cuando se intenta crear o actualizar un recurso que ya existe.
/// </summary>
public class ConflictException : Exception
{
    public ConflictException(string message, Exception? inner = null)
        : base(message, inner) { }
}