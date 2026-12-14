using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_VargasAnaCarolina.Data;

namespace ProyectoFinal_VargasAnaCarolina.Controllers;
[Authorize(Roles = "Docente")]
public class DocenciaController(CampusContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        string uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        return View(await db.Grupos.Include(x => x.Curso).Include(x => x.Periodo).Where(x => x.Docente!.UserId == uid && x.Activo).OrderBy(x => x.PeriodoId).ThenBy(x => x.Codigo).ToListAsync());
    }

    public async Task<IActionResult> Estudiantes(int id)
    {
        string uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var g = await db.Grupos.Include(x => x.Curso).SingleOrDefaultAsync(x => x.Id == id && x.Docente!.UserId == uid);
        if (g == null)
            return NotFound();
        ViewBag.Grupo = g;
        return View(await db.DetallesMatricula.Include(x => x.Matricula).ThenInclude(x => x!.Estudiante).Where(x => x.GrupoId == id && x.Estado == "Activo" && x.Matricula!.Estado == "Confirmada").OrderBy(x => x.Matricula!.Estudiante!.Nombre).ToListAsync());
    }
}
