using Sice.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Sice.StudentPortal.Pages;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ConfirmacionModel(IRegistroCursos registro) : PageModel
{
    public Solicitud Alta { get; private set; } = null!;
    public IActionResult OnGet(Guid id)
    {
        var solicitud = registro.Consultar(id);
        if (solicitud is null)
            return NotFound();
        Alta = solicitud;
        return Page();
    }
}
