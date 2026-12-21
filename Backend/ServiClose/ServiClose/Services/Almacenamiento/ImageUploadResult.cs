namespace ServiClose.Services.Almacenamiento;

/// <summary>
/// Clase que representa el resultado de la subida de una imagen en la nube,
/// incluyendo la clave única y la URL pública de la imagen.
/// </summary>
public class ImageUploadResult
{
    public string Key { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}