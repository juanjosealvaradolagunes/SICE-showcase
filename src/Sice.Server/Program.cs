// Copyright (c) 2026 Juan Jose Alvarado Lagunes. Adaptación de demostración.
using Microsoft.AspNetCore.DataProtection;
using Sice.Application.Abstractions;
using Sice.Contracts.Errors;
using Sice.Contracts.Pagination;
using Sice.Contracts.Responses;
using Sice.Infrastructure.Queries;
using Sice.StudentPortal.Pages;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true)
    .AddEnvironmentVariables().AddCommandLine(args);
var cupo = builder.Configuration.GetValue("Demo:CupoPorCurso", 3);
if (cupo is < 1 or > 20) throw new InvalidOperationException("CupoPorCurso debe estar entre 1 y 20.");

builder.Services.AddRazorPages().AddApplicationPart(typeof(IndexModel).Assembly);
builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
builder.Services.AddSingleton(new CatalogQueries(cupo));
builder.Services.AddSingleton<ICatalogQueries>(sp => sp.GetRequiredService<CatalogQueries>());
builder.Services.AddSingleton<IRegistroCursos>(sp => sp.GetRequiredService<CatalogQueries>());
var app = builder.Build();
app.UseStaticFiles();
app.MapRazorPages();
app.MapGet("/api/catalogo", async (ICatalogQueries catalogs, int? pagina, CancellationToken ct) =>
{
    var page = pagina ?? 1;
    if (page < 1) return Results.BadRequest(ApiError.Validation("La página debe ser positiva."));
    var courses = await catalogs.GetCoursesAsync(1, ct);
    const int size = 2;
    var offset = ((long)page - 1) * size;
    var items = offset >= courses.Count ? [] : courses.Skip((int)offset).Take(size).ToArray();
    return Results.Ok(new PagedResult<CourseDto>(items, page, size, courses.Count));
});
app.Run();
