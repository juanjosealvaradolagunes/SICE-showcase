# SICE · Portal de talleres de muestra

Versión reducida del sistema de inscripción. El portal Razor presenta un periodo de demostración y tres talleres ficticios. Una persona puede reservar un lugar con un alias, consultar la confirmación y explorar la API paginada del catálogo.

**Versión de portafolio. El código completo es privado; disponible para revisión en entrevista.** La revisión de material institucional está sujeta a autorización.

## Qué procede del proyecto original

Se conservan la separación de proyectos .NET, componentes del portal Razor, las consultas de catálogo seleccionadas, los DTO de periodo y curso, el contrato de paginación, los errores de API y el normalizador de texto. Dos pruebas de dominio ejercitan ese normalizador con datos ficticios. La infraestructura de demostración mantiene las solicitudes en memoria.

## Vista previa

Portal y catálogo · `[CAPTURA_1]`  
Confirmación de muestra · `[CAPTURA_2]`

## Stack y arquitectura

C#, .NET 10, ASP.NET Core Razor Pages, xUnit y pruebas HTTP con Python. La API devuelve modelos comunes a la aplicación y el portal. Las dependencias de prueba se restauran mediante NuGet.

```mermaid
flowchart LR
  H[Servidor ASP.NET Core] --> P[Portal Razor]
  H --> C[Contratos de API]
  P --> A[Abstracciones de aplicación]
  A --> C
  I[Infraestructura en memoria] -. implementa .-> A
  I --> D[Normalizador de dominio]
```

## Ejecutar

Cuando la publicación esté autorizada y el repositorio previsto esté disponible:

```powershell
git clone https://github.com/juanjosealvaradolagunes/SICE-showcase.git
cd SICE-showcase
```

Desde la copia, con el SDK de .NET 10:

```powershell
Copy-Item src/Sice.Server/appsettings.Example.json src/Sice.Server/appsettings.Local.json
dotnet build SICE.slnx -c Release
dotnet run --no-build -c Release --project src/Sice.Server -- --urls http://127.0.0.1:5080
```

Abre `http://127.0.0.1:5080`. La configuración local es opcional. `Demo.CupoPorCurso` acepta de 1 a 20 y vale 3 por defecto. La demo reinicia los registros al detener el proceso.

| Operación | Resultado |
|---|---|
| Consultar el portal | Periodo ficticio, cursos y lugares libres. |
| Enviar un alias | Validación, control de cupo y redirección a una confirmación. |
| Repetir un alias en el mismo curso | La normalización del dominio permite reconocer equivalencias de mayúsculas, acentos y espacios. |
| Consultar `/api/catalogo?pagina=2` | Página de dos elementos como máximo, total de registros y banderas de navegación. |

## Pruebas

```powershell
dotnet build SICE.slnx -c Release
dotnet test tests/Sice.Domain.Tests -c Release --no-build
python -B pruebas/test_flujo.py
```

El último comando requiere Python 3.10 o posterior. Comprueba el portal y sus estilos, el alta y el duplicado, la validación de campos, la protección antifalsificación, la confirmación desconocida, el contrato paginado y la concurrencia.

## Decisiones técnicas y aprendizaje

Mantener el contrato de la consulta permite que la página Razor use el mismo modelo con una fuente de datos local. La normalización se concentra en el dominio para que dos alias equivalentes no ocupen dos lugares. Comprobar el cupo y registrar la solicitud bajo un único bloqueo conserva la capacidad disponible con solicitudes simultáneas.

## English

This reduced version keeps real components of the .NET solution, including Razor Pages, catalog query interfaces, response contracts, pagination and text normalization. It uses fictional courses and in-memory registrations. Run the domain tests and the HTTP suite above to verify the behavior.

## Autor y licencia

Juan Jose Alvarado Lagunes · [Portafolio](https://universotjsx.com) · [GitHub](https://github.com/juanjosealvaradolagunes) · [LinkedIn](https://www.linkedin.com/in/juan-jose-alvarado-lagunes-16b56729b).

Todos los derechos reservados. Los avisos institucionales se conservan para los componentes derivados. [Licencia](LICENSE) · [Avisos](AVISOS.md).
