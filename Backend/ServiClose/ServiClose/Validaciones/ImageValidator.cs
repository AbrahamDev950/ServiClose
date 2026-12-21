using Microsoft.AspNetCore.Http;

namespace ServiClose.Validaciones;

/// <summary>
/// Clase que valida imágenes subidas por el usuario, asegurando que cumplan criterios de
/// tamaño y formato antes de ser procesadas o almacenadas.
/// </summary>
public class ImageValidator
{
    private const long MaxFileSize = 5 * 1024 * 1024;

    /// <summary>
    /// Valida una imagen subida por el usuario.
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    public async Task<(bool IsValid, string? Error, string? ContentType, string? Extension)>
        ValidateAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return (false, "La imagen está vacía.", null, null);

        if (file.Length > MaxFileSize)
            return (false, "La imagen no debe superar 5 MB.", null, null);

        var header = new byte[12];

        await using var stream = file.OpenReadStream();

        var bytesRead = await stream.ReadAsync(header.AsMemory(0, header.Length));

        if (bytesRead < 12)
            return (false, "El archivo no es una imagen válida.", null, null);

        // JPEG
        if (header[0] == 0xFF &&
            header[1] == 0xD8 &&
            header[2] == 0xFF)
        {
            return (true, null, "image/jpeg", ".jpg");
        }

        // PNG
        if (header[0] == 0x89 &&
            header[1] == 0x50 &&
            header[2] == 0x4E &&
            header[3] == 0x47 &&
            header[4] == 0x0D &&
            header[5] == 0x0A &&
            header[6] == 0x1A &&
            header[7] == 0x0A)
        {
            return (true, null, "image/png", ".png");
        }

        // WebP
        if (header[0] == 'R' &&
            header[1] == 'I' &&
            header[2] == 'F' &&
            header[3] == 'F' &&
            header[8] == 'W' &&
            header[9] == 'E' &&
            header[10] == 'B' &&
            header[11] == 'P')
        {
            return (true, null, "image/webp", ".webp");
        }

        return (false, "Formato de imagen no permitido. Usa JPEG, PNG o WebP.", null, null);
    }
}