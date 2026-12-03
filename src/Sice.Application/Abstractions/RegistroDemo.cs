using Sice.Contracts.Responses;
// Copyright (c) 2026 Juan Jose Alvarado Lagunes.
namespace Sice.Application.Abstractions;

public sealed record Disponibilidad(CourseDto Curso, int Libres);
public sealed record Solicitud(Guid Id, CourseDto Curso, string Alias);
public sealed record Resultado(Solicitud? Solicitud, string? Error);
public interface IRegistroCursos
{
    IReadOnlyList<Disponibilidad> Catalogo();
    Resultado Inscribir(string? codigo, string? alias);
    Solicitud? Consultar(Guid id);
}
