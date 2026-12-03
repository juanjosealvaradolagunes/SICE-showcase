using Sice.Contracts.Responses;

namespace Sice.Application.Abstractions;

public interface ICatalogQueries
{
    Task<IReadOnlyList<PeriodDto>> GetOpenPeriodsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<CourseDto>> GetCoursesAsync(int specialtyId, CancellationToken ct = default);
}
