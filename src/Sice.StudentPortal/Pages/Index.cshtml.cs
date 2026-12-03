using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sice.Application.Abstractions;
using Sice.Contracts.Responses;

namespace Sice.StudentPortal.Pages;

public sealed class IndexModel(ICatalogQueries catalogs, IRegistroCursos registro) : PageModel
{
    public IReadOnlyList<PeriodDto> Periods { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken ct)
        => Periods = await catalogs.GetOpenPeriodsAsync(ct);

    [BindProperty] public string? Codigo { get; set; }
    [BindProperty] public string? Alias { get; set; }
    public IReadOnlyList<Disponibilidad> Cursos => registro.Catalogo();

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        var resultado = registro.Inscribir(Codigo, Alias);
        if (resultado.Solicitud is { } alta)
            return RedirectToPage("/Confirmacion", new { id = alta.Id });
        ModelState.AddModelError(string.Empty, resultado.Error!);
        Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        await OnGetAsync(ct);
        return Page();
    }
}
