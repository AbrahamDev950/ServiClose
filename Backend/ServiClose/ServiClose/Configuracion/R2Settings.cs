namespace ServiClose.Configuracion;

/// <summary>
/// Clase de configuración para los ajustes de R2, utilizada para almacenar las credenciales y la
/// información necesaria para interactuar con el servicio de almacenamiento R2, utiliza los valores
/// de configuración proporcionados en el archivo appsettings.json y user-secrets.
/// </summary>
public class R2Settings
{
    public string AccessKeyId { get; set; } = string.Empty;
    public string SecretAccessKey { get; set; } = string.Empty;
    public string ServiceUrl { get; set; } = string.Empty;
    public string BucketName { get; set; } = string.Empty;
    public string PublicBaseUrl { get; set; } = string.Empty;
}