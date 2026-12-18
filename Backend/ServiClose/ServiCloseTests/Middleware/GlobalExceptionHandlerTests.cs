using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using ServiClose.Excepciones;
using ServiClose.Middleware;

namespace ServiCloseTests.Middleware;

/// <summary>
/// Clase de pruebas unitarias para el manejador de excepciones global GlobalExceptionHandler.
/// Se verifican los códigos de estado HTTP y los mensajes devueltos para diferentes tipos de excepciones.
/// </summary>
[TestClass]
public class GlobalExceptionHandlerTests
{
    private Mock<ILogger<GlobalExceptionHandler>> _loggerMock = null!;
    private GlobalExceptionHandler _handler = null!;

    [TestInitialize]
    public void Inicializar()
    {
        _loggerMock = new Mock<ILogger<GlobalExceptionHandler>>();
        _handler = new GlobalExceptionHandler(_loggerMock.Object);
    }

    /// <summary>
    /// Ejecuta el manejador de excepciones con un contexto HTTP simulado y una excepción dada.
    /// Devuelve el contexto HTTP y un indicador de si la excepción fue manejada.
    /// </summary>
    /// <param name="exception"></param>
    /// <returns></returns>
    private async Task<(DefaultHttpContext Context, bool Result)>
        EjecutarHandler(Exception exception)
    {
        var context = new DefaultHttpContext();

        context.Response.Body = new MemoryStream();

        var result = await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        return (context, result);
    }

    /// <summary>
    /// Obtiene la respuesta JSON del contexto HTTP simulado después de que se haya ejecutado el manejador de excepciones.
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    private static async Task<JsonDocument> ObtenerRespuesta(
        HttpContext context)
    {
        context.RequestAborted.ThrowIfCancellationRequested();
        context.Response.Body.Position = 0;

        return await JsonDocument.ParseAsync(
            context.Response.Body,
            cancellationToken: context.RequestAborted);
    }

    // ---------- NotFoundException ----------

    [TestMethod]
    public async Task TryHandleAsync_NotFoundException_Devuelve404()
    {
        var exception = new NotFoundException("Categoría no encontrada.");

        var (context, result) = await EjecutarHandler(exception);

        Assert.IsTrue(result);
        Assert.AreEqual(StatusCodes.Status404NotFound,
            context.Response.StatusCode);

        using var json = await ObtenerRespuesta(context);

        Assert.AreEqual(404, json.RootElement.GetProperty("status").GetInt32());
        Assert.AreEqual(
            "Recurso no encontrado",
            json.RootElement.GetProperty("title").GetString());

        Assert.AreEqual(
            "Categoría no encontrada.",
            json.RootElement.GetProperty("detail").GetString());
    }

    // ---------- ArgumentException ----------

    [TestMethod]
    public async Task TryHandleAsync_ArgumentException_Devuelve400()
    {
        var exception = new ArgumentException("El nombre es obligatorio.");

        var (context, result) = await EjecutarHandler(exception);

        Assert.IsTrue(result);
        Assert.AreEqual(StatusCodes.Status400BadRequest,
            context.Response.StatusCode);

        using var json = await ObtenerRespuesta(context);

        Assert.AreEqual(400, json.RootElement.GetProperty("status").GetInt32());
        Assert.AreEqual(
            "Solicitud inválida",
            json.RootElement.GetProperty("title").GetString());

        Assert.AreEqual(
            "El nombre es obligatorio.",
            json.RootElement.GetProperty("detail").GetString());
    }

    // ---------- InvalidOperationException ----------

    [TestMethod]
    public async Task TryHandleAsync_InvalidOperationException_Devuelve409()
    {
        var exception = new InvalidOperationException(
            "Ya existe una categoría con ese nombre.");

        var (context, result) = await EjecutarHandler(exception);

        Assert.IsTrue(result);
        Assert.AreEqual(StatusCodes.Status409Conflict,
            context.Response.StatusCode);

        using var json = await ObtenerRespuesta(context);

        Assert.AreEqual(409, json.RootElement.GetProperty("status").GetInt32());
        Assert.AreEqual(
            "Conflicto",
            json.RootElement.GetProperty("title").GetString());

        Assert.AreEqual(
            "Ya existe una categoría con ese nombre.",
            json.RootElement.GetProperty("detail").GetString());
    }

    // ---------- Excepciones no controladas ----------

    [TestMethod]
    public async Task TryHandleAsync_ExceptionNoControlada_Devuelve500()
    {
        var exception = new Exception("Error interno sensible.");

        var (context, result) = await EjecutarHandler(exception);

        Assert.IsTrue(result);
        Assert.AreEqual(StatusCodes.Status500InternalServerError,
            context.Response.StatusCode);

        using var json = await ObtenerRespuesta(context);

        Assert.AreEqual(500, json.RootElement.GetProperty("status").GetInt32());
        Assert.AreEqual(
            "Error interno",
            json.RootElement.GetProperty("title").GetString());

        Assert.AreEqual(
            "Ocurrió un error inesperado.",
            json.RootElement.GetProperty("detail").GetString());

        Assert.AreNotEqual(
            "Error interno sensible.",
            json.RootElement.GetProperty("detail").GetString());
    }

    // ---------- Logger ----------

    [TestMethod]
    public async Task TryHandleAsync_ExceptionNoControlada_RegistraError()
    {
        var exception = new Exception("Error inesperado.");

        await EjecutarHandler(exception);

        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) =>
                    v.ToString()!.Contains("Error no controlado")),
                exception,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [TestMethod]
    public async Task TryHandleAsync_ExcepcionControlada_NoRegistraError()
    {
        var exception = new NotFoundException("Categoría no encontrada.");

        await EjecutarHandler(exception);

        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Never);
    }
}
