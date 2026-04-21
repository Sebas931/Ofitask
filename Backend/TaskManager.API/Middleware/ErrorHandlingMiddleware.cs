using System.Net;
using System.Text.Json;

namespace TaskManager.API.Middleware;

/// <summary>
/// Middleware global de manejo de excepciones.
/// Captura cualquier excepción no controlada en el pipeline, la registra con ILogger
/// y devuelve un JSON con status 500 en lugar de exponer el stack trace al cliente.
/// Se registra antes que Swagger y los controladores en Program.cs.
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next   = next;
        _logger = logger;
    }

    /// <summary>Ejecuta el siguiente middleware; intercepta excepciones no controladas.</summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode  = (int)HttpStatusCode.InternalServerError;

        var response = new
        {
            status  = 500,
            message = "Ocurrió un error interno en el servidor.",
            detail  = ex.Message
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
