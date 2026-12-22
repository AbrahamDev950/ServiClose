using Microsoft.AspNetCore.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ServiClose.Validaciones;

namespace ServiCloseTests.Validaciones;

/// <summary>
/// Clase de pruebas unitarias para la clase ImageValidator, que valida imágenes subidas por el usuario.
/// </summary>
[TestClass]
public class ImageValidatorTests
{
    private const int MaxFileSize = 5 * 1024 * 1024;

    private const string EncabezadoJpeg = "FF D8 FF E0 00 10 4A 46 49 46 00 01";
    private const string EncabezadoPng = "89 50 4E 47 0D 0A 1A 0A 00 00 00 0D";
    private const string EncabezadoWebp = "52 49 46 46 24 00 00 00 57 45 42 50";

    private const string ErrorVacia = "La imagen está vacía.";
    private const string ErrorTamano = "La imagen no debe superar 5 MB.";
    private const string ErrorNoEsImagen = "El archivo no es una imagen válida.";
    private const string ErrorFormato = "Formato de imagen no permitido. Usa JPEG, PNG o WebP.";

    private readonly ImageValidator _validator = new();

    /// <summary>
    /// Valida imágenes con formatos permitidos (JPEG, PNG, WebP) y verifica que la validación sea exitosa.
    /// </summary>
    /// <param name="encabezado"></param>
    /// <param name="contentTypeEsperado"></param>
    /// <param name="extensionEsperada"></param>
    [TestMethod]
    [DataRow(EncabezadoJpeg, "image/jpeg", ".jpg", DisplayName = "JPEG válido")]
    [DataRow(EncabezadoPng, "image/png", ".png", DisplayName = "PNG válido")]
    [DataRow(EncabezadoWebp, "image/webp", ".webp", DisplayName = "WebP válido")]
    public async Task ValidateAsync_FormatoPermitido_DevuelveValido(
        string encabezado, string contentTypeEsperado, string extensionEsperada)
    {
        // Arrange
        var archivo = CrearArchivo(ConvertirABytes(encabezado));

        // Act
        var resultado = await _validator.ValidateAsync(archivo);

        // Assert
        Assert.IsTrue(resultado.IsValid);
        Assert.IsNull(resultado.Error);
        Assert.AreEqual(contentTypeEsperado, resultado.ContentType);
        Assert.AreEqual(extensionEsperada, resultado.Extension);
    }

    [TestMethod]
    [DataRow("47 49 46 38 39 61 01 00 01 00 00 00", DisplayName = "GIF")]
    [DataRow("25 50 44 46 2D 31 2E 37 0A 25 E2 E3", DisplayName = "PDF")]
    [DataRow("52 49 46 46 24 00 00 00 57 41 56 45", DisplayName = "RIFF que es WAV, no WebP")]
    [DataRow("89 50 4E 47 0D 0A 1A 00 00 00 00 0D", DisplayName = "Firma PNG alterada")]
    [DataRow("FF D8 00 E0 00 10 4A 46 49 46 00 01", DisplayName = "Firma JPEG alterada")]
    public async Task ValidateAsync_FormatoNoPermitido_DevuelveError(string encabezado)
    {
        var archivo = CrearArchivo(ConvertirABytes(encabezado));

        var resultado = await _validator.ValidateAsync(archivo);

        AssertInvalido(resultado, ErrorFormato);
    }

    [TestMethod]
    [DataRow(1, DisplayName = "1 byte")]
    [DataRow(3, DisplayName = "3 bytes (solo la firma JPEG)")]
    [DataRow(11, DisplayName = "11 bytes (uno menos del mínimo)")]
    public async Task ValidateAsync_ArchivoMenorA12Bytes_DevuelveError(int cantidadBytes)
    {
        var contenido = ConvertirABytes(EncabezadoJpeg)[..cantidadBytes];
        var archivo = CrearArchivo(contenido);

        var resultado = await _validator.ValidateAsync(archivo);

        AssertInvalido(resultado, ErrorNoEsImagen);
    }

    [TestMethod]
    [DataRow(MaxFileSize - 10, true, DisplayName = "10 bytes menos del límite")]
    [DataRow(MaxFileSize - 1, true, DisplayName = "Un byte menos del límite")]
    [DataRow(MaxFileSize, true, DisplayName = "Exactamente 5 MB")]
    [DataRow(MaxFileSize + 1, false, DisplayName = "Un byte más del límite")]
    [DataRow(MaxFileSize + 10, false, DisplayName = "10 bytes más del límite")]
    public async Task ValidateAsync_LimiteDeTamano_RespetaMaximo(int tamano, bool esValido)
    {
        var contenido = new byte[tamano];
        ConvertirABytes(EncabezadoJpeg).CopyTo(contenido, 0);
        var archivo = CrearArchivo(contenido);

        var resultado = await _validator.ValidateAsync(archivo);

        Assert.AreEqual(esValido, resultado.IsValid);
        Assert.AreEqual(esValido ? null : ErrorTamano, resultado.Error);
    }

    [TestMethod]
    public async Task ValidateAsync_ArchivoNulo_DevuelveError()
    {
        var resultado = await _validator.ValidateAsync(null!);

        AssertInvalido(resultado, ErrorVacia);
    }

    [TestMethod]
    public async Task ValidateAsync_ArchivoSinContenido_DevuelveError()
    {
        var archivo = CrearArchivo([]);

        var resultado = await _validator.ValidateAsync(archivo);

        AssertInvalido(resultado, ErrorVacia);
    }

    /// <summary>
    /// Crea un archivo IFormFile a partir de un arreglo de bytes. 
    /// </summary>
    /// <param name="contenido"></param>
    /// <returns></returns>
    private static IFormFile CrearArchivo(byte[] contenido)
    {
        var stream = new MemoryStream(contenido);
        return new FormFile(stream, 0, contenido.Length, "file", "imagen.bin");
    }

    /// <summary>
    /// Convierte una cadena hexadecimal en un arreglo de bytes.
    /// </summary>
    /// <param name="hexadecimal"></param>
    /// <returns></returns>
    private static byte[] ConvertirABytes(string hexadecimal) =>
        Convert.FromHexString(hexadecimal.Replace(" ", ""));

    /// <summary>
    /// Verifica que el resultado de la validación sea inválido y que el mensaje de error coincida con el esperado.
    /// </summary>
    /// <param name="resultado"></param>
    /// <param name="errorEsperado"></param>
    private static void AssertInvalido(
        (bool IsValid, string? Error, string? ContentType, string? Extension) resultado,
        string errorEsperado)
    {
        Assert.IsFalse(resultado.IsValid);
        Assert.AreEqual(errorEsperado, resultado.Error);
        Assert.IsNull(resultado.ContentType);
        Assert.IsNull(resultado.Extension);
    }
}