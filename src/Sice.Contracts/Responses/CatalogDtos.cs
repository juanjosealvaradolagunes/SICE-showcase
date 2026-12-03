namespace Sice.Contracts.Responses;

public sealed record PeriodDto(int Id, string Nombre, string CicloEscolar, DateOnly FechaInicio, DateOnly FechaFin, bool PermiteInscripcion);

public sealed record CourseDto(
    int Id,
    int SpecialtyId,
    string Clave,
    string Nombre,
    string? Descripcion,
    int Duracion,
    string UnidadDuracion,
    decimal? Costo);
