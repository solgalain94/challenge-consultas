namespace ConsultasPlan.Common;

public enum ServiceErrorType
{
    None,
    NotFound,
    BadRequest
}

/// <summary>
/// Resultado de una operación de la capa de servicios. Permite que el servicio
/// comunique al controller el tipo de error (para mapearlo al status HTTP correcto)
/// sin acoplarse a tipos de ASP.NET ni usar excepciones para control de flujo.
/// </summary>
public class ServiceResult<T>
{
    public bool Success { get; private set; }
    public T? Value { get; private set; }
    public string? Error { get; private set; }
    public ServiceErrorType ErrorType { get; private set; }

    private ServiceResult() { }

    public static ServiceResult<T> Ok(T value) => new()
    {
        Success = true,
        Value = value,
        ErrorType = ServiceErrorType.None
    };

    public static ServiceResult<T> NotFound(string error) => new()
    {
        Success = false,
        Error = error,
        ErrorType = ServiceErrorType.NotFound
    };

    public static ServiceResult<T> BadRequest(string error) => new()
    {
        Success = false,
        Error = error,
        ErrorType = ServiceErrorType.BadRequest
    };
}
