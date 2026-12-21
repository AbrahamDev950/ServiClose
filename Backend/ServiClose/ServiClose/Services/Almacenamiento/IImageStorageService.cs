using ServiClose.Services.Almacenamiento;

namespace ServiClose.Servicios.Almacenamiento;

/// <summary>
/// Interfaz para el servicio de almacenamiento de imágenes, proporciona métodos para subir y
/// eliminar imágenes en un servicio de almacenamiento en la nube
/// </summary>
public interface IImageStorageService
{
    /// <summary>
    /// Sube una imagen a un servicio de almacenamiento en la nube y devuelve la información
    /// de la imagen subida, incluyendo la clave y la URL pública.
    /// </summary>
    /// <param name="file"></param>
    /// <param name="fileName"></param>
    /// <param name="contentType"></param>
    /// <returns></returns>
    Task<ImageUploadResult> UploadAsync(
        Stream file,
        string fileName,
        string contentType);

    /// <summary>
    /// Elimina una imagen de un servicio de almacenamiento en la nube.
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    Task DeleteAsync(string key);
}