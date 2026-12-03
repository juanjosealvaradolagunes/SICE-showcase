namespace Sice.Contracts.Errors;

/// <summary>
/// Uniform error body. Messages are safe for display and never leak internal
/// detail, stack traces or whether a given CURP/email already exists.
/// </summary>
public sealed record ApiError(string Code, string Message, IReadOnlyDictionary<string, string[]>? Fields = null)
{
    public static ApiError Validation(string message, IReadOnlyDictionary<string, string[]>? fields = null)
        => new("validation_error", message, fields);

    public static ApiError Conflict(string message) => new("conflict", message);
    public static ApiError NotFound(string message = "Recurso no encontrado.") => new("not_found", message);
}
