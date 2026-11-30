using Microsoft.AspNetCore.Mvc;

namespace ConsultasPlan.Common;

public static class ServiceResultExtensions
{
    /// <summary>
    /// Traduce un resultado fallido de la capa de servicios al IActionResult HTTP
    /// correspondiente, preservando el mensaje de negocio. El mapeo de los casos
    /// de éxito queda en cada endpoint porque varía (Ok, Created, NoContent).
    /// </summary>
    public static IActionResult ToErrorActionResult<T>(this ServiceResult<T> result)
    {
        var body = new { mensaje = result.Error };
        return result.ErrorType switch
        {
            ServiceErrorType.NotFound   => new NotFoundObjectResult(body),
            ServiceErrorType.BadRequest => new BadRequestObjectResult(body),
            _                           => new ObjectResult(body) { StatusCode = 500 }
        };
    }
}
