using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_VargasAnaCarolina.Data;
using ProyectoFinal_VargasAnaCarolina.Models;
using ProyectoFinal_VargasAnaCarolina.Services;

namespace ProyectoFinal_VargasAnaCarolina.Controllers;
[Authorize]
public class ProgramasController(CampusContext db, FirebaseCampus storage) : Controller
{
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Index(int cursoId)
    {
        var c = await db.Cursos.FindAsync(cursoId);
        if (c == null)
            return NotFound();
        ViewBag.Curso = c;
        return View(await db.ProgramasCurso.SingleOrDefaultAsync(x => x.CursoId == cursoId));
    }

    [Authorize(Roles = "Administrador"), HttpPost, RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Subir(int cursoId, IFormFile? archivo)
    {
        var c = await db.Cursos.FindAsync(cursoId);
        if (c == null)
            return NotFound();
        string? error = null;
        if (archivo == null || archivo.Length == 0 || archivo.Length > 5 * 1024 * 1024)
            error = "Seleccione un PDF no vacío de hasta 5 MB.";
        else if (!Path.GetExtension(archivo.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            error = "Solo se admiten archivos PDF.";
        if (error == null)
        {
            using var m = new MemoryStream();
            await archivo!.CopyToAsync(m);
            var bytes = m.ToArray();
            if (bytes.Length < 5 || System.Text.Encoding.ASCII.GetString(bytes, 0, 5) != "%PDF-")
                error = "El contenido del archivo no corresponde a un PDF.";
            else
            {
                try
                {
                    var key = $"programas/{cursoId}/{Guid.NewGuid():N}.pdf";
                    await storage.GuardarArchivo(key, bytes, "application/pdf");
                    var e = await db.ProgramasCurso.SingleOrDefaultAsync(x => x.CursoId == cursoId);
                    if (e == null)
                    {
                        e = new ProgramaCurso
                        {
                            CursoId = cursoId
                        };
                        db.ProgramasCurso.Add(e);
                    }

                    e.ObjetoStorage = key;
                    e.NombreOriginal = Path.GetFileName(archivo.FileName).Length > 160 ? "programa.pdf" : Path.GetFileName(archivo.FileName);
                    e.Bytes = bytes.Length;
                    e.FechaUtc = DateTime.UtcNow;
                    await db.SaveChangesAsync();
                    TempData["Ok"] = "Programa PDF almacenado en Firebase Storage.";
                    return RedirectToAction(nameof(Index), new { cursoId });
                }
                catch (HttpRequestException)
                {
                    error = "No se pudo guardar en Firebase Storage. Verifique el servicio y reintente.";
                }
                catch (InvalidOperationException)
                {
                    error = "Firebase Storage no está configurado.";
                }
            }
        }

        ModelState.AddModelError("", error!);
        ViewBag.Curso = c;
        return View("Index", await db.ProgramasCurso.SingleOrDefaultAsync(x => x.CursoId == cursoId));
    }

    public async Task<IActionResult> Descargar(int cursoId)
    {
        var e = await db.ProgramasCurso.Include(x => x.Curso).SingleOrDefaultAsync(x => x.CursoId == cursoId);
        if (e == null)
            return NotFound();
        string uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        bool allowed = User.IsInRole("Administrador") || User.IsInRole("Estudiante") && await db.Estudiantes.AnyAsync(x => x.UserId == uid && x.Activo && x.CarreraId == e.Curso!.CarreraId) || User.IsInRole("Docente") && await db.Grupos.AnyAsync(x => x.CursoId == cursoId && x.Docente!.UserId == uid);
        if (!allowed)
            return Forbid();
        try
        {
            return File(await storage.LeerArchivo(e.ObjetoStorage), "application/pdf", e.NombreOriginal);
        }
        catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException)
        {
            return StatusCode(503, "El programa no está disponible temporalmente. Reintente cuando se restablezca Firebase Storage.");
        }
    }
}
