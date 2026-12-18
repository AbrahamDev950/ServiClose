namespace ServiClose.Excepciones;

public class NotFoundException : Exception
{
    public NotFoundException(string mensaje) : base(mensaje) { }
}