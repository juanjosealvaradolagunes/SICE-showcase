using Sice.Application.Abstractions;
using Sice.Domain.ValueObjects;
using Sice.Contracts.Responses;

namespace Sice.Infrastructure.Queries;

// Implementación de demostración; la versión completa es privada.
public sealed class CatalogQueries(int cupo) : ICatalogQueries, IRegistroCursos
{
    private readonly CourseDto[] cursos =
    [
        new(1, 1, "mapas", "Cartografía de bolsillo", "Taller", 2, "sesiones", null),
        new(2, 1, "color", "Laboratorio de color", "Laboratorio", 3, "sesiones", null),
        new(3, 1, "archivo", "Diseño de archivos personales", "Seminario", 2, "sesiones", null)
    ];
    private readonly Dictionary<Guid, Solicitud> solicitudes = [];
    private readonly object acceso = new();

    public Task<IReadOnlyList<PeriodDto>> GetOpenPeriodsAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<PeriodDto>>([
            new(1, "Temporada de muestra", "Ciclo de ejemplo", new(2026, 1, 1), new(2026, 12, 31), true)
        ]);
    }

    public Task<IReadOnlyList<CourseDto>> GetCoursesAsync(int specialtyId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<CourseDto>>(specialtyId == 1 ? cursos.ToArray() : []);
    }

    public IReadOnlyList<Disponibilidad> Catalogo()
    {
        lock (acceso)
            return cursos.Select(c => new Disponibilidad(c, LugaresLibres(c))).ToArray();
    }

    public Resultado Inscribir(string? codigo, string? alias)
    {
        var limpio = alias?.Trim() ?? "";
        if (limpio.Length is < 2 or > 24 || !limpio.All(c => char.IsLetterOrDigit(c) || c is ' ' or '-'))
            return new(null, "Escribe un alias de 2 a 24 letras, números, espacios o guiones.");
        var curso = cursos.SingleOrDefault(c => c.Clave == codigo);
        if (curso is null)
            return new(null, "Selecciona un curso disponible.");
        lock (acceso)
        {
            if (solicitudes.Values.Any(s => s.Curso == curso &&
                NameNormalizer.ToSearchText(s.Alias) == NameNormalizer.ToSearchText(limpio)))
                return new(null, "Ese alias ya tiene una solicitud para este curso.");
            if (LugaresLibres(curso) == 0)
                return new(null, "Este curso ya tiene el cupo completo.");
            var alta = new Solicitud(Guid.NewGuid(), curso, limpio);
            solicitudes.Add(alta.Id, alta);
            return new(alta, null);
        }
    }

    public Solicitud? Consultar(Guid id)
    {
        lock (acceso)
            return solicitudes.GetValueOrDefault(id);
    }

    private int LugaresLibres(CourseDto curso) => cupo - solicitudes.Values.Count(s => s.Curso == curso);
}
