using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;
using ServiClose.Configuracion;
using ServiClose.Servicios.Almacenamiento;

namespace ServiClose.Services.Almacenamiento;

/// <summary>
/// Implementación de IImageStorageService que utiliza Amazon S3 para almacenar imágenes.
/// </summary>
public class R2ImageStorageService : IImageStorageService
{
    private readonly IAmazonS3 _s3Client;
    private readonly R2Settings _settings;

    public R2ImageStorageService(
        IAmazonS3 s3Client,
        IOptions<R2Settings> options)
    {
        _s3Client = s3Client;
        _settings = options.Value;
    }

    /// <summary>
    /// Sube una imagen a Amazon S3 y devuelve la información de la imagen subida, incluyendo la clave y la URL pública.
    /// </summary>
    /// <param name="file"></param>
    /// <param name="fileName"></param>
    /// <param name="contentType"></param>
    /// <returns></returns>
    public async Task<ImageUploadResult> UploadAsync(
        Stream file,
        string fileName,
        string contentType)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        // Genera una clave única para la imagen utilizando un GUID y la extensión del archivo.
        var key = $"negocios/{Guid.NewGuid()}{extension}";

        // Crea una solicitud para subir el objeto a Amazon S3.
        var request = new PutObjectRequest
        {
            BucketName = _settings.BucketName,
            Key = key,
            InputStream = file,
            ContentType = contentType,

            DisablePayloadSigning = true,
            DisableDefaultChecksumValidation = true
        };

        await _s3Client.PutObjectAsync(request);

        return new ImageUploadResult
        {
            Key = key,
            Url = $"{_settings.PublicBaseUrl}/{key}"
        };
    }

    /// <summary>
    /// Elimina una imagen de Amazon S3.
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public async Task DeleteAsync(string key)
    {
        var request = new DeleteObjectRequest
        {
            BucketName = _settings.BucketName,
            Key = key
        };

        await _s3Client.DeleteObjectAsync(request);
    }
}