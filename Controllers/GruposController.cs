using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_VargasAnaCarolina.Data;
using ProyectoFinal_VargasAnaCarolina.Models;
using ProyectoFinal_VargasAnaCarolina.ViewModels;
using ProyectoFinal_VargasAnaCarolina.Services;

namespace ProyectoFinal_VargasAnaCarolina.Controllers;
[Authorize(Roles = "Administrador")]
public class GruposController(CampusContext db) : Controller
{
    public async Task<IActionResult> Index(int? periodoId)
    {
        ViewBag.PeriodoId = periodoId;
        ViewBag.Ocupados = await db.DetallesMatricula.Where(x => x.GrupoId != null && x.Estado == "Activo" && x.Matricula!.Estado == "Confirmada").GroupBy(x => x.GrupoId!.Value).Select(x => new { Id = x.Key, Count = x.Count() }).ToDictionaryAsync(x => x.Id, x => x.Count);
        return View(await db.Grupos.Include(x => x.Curso).Include(x => x.Docente).Include(x => x.Periodo).Where(x => !periodoId.HasValue || x.PeriodoId == periodoId).OrderBy(x => x.Periodo!.Codigo).ThenBy(x => x.Codigo).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await Opciones();
        return View("Formulario", new GrupoVm());
    }

    [HttpPost]
    public async Task<IActionResult> Create(GrupoVm vm) => await Guardar(0, vm);
    public async Task<IActionResult> Edit(int id)
    {
        var g = await db.Grupos.FindAsync(id);
        if (g == null)
            return NotFound();
        await Opciones();
        return View("Formulario", new GrupoVm { Id = id, Codigo = g.Codigo, CursoId = g.CursoId, DocenteId = g.DocenteId, PeriodoId = g.PeriodoId, Cupo = g.Cupo, Dia = g.Dia, Inicio = TimeSpan.FromMinutes(g.InicioMinutos).ToString(@"hh\:mm"), Fin = TimeSpan.FromMinutes(g.FinMinutos).ToString(@"hh\:mm"), Activo = g.Activo });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, GrupoVm vm) => await Guardar(id, vm);
    private async Task<IActionResult> Guardar(int id, GrupoVm vm)
    {
        vm.Id = id;
        vm.Codigo = (vm.Codigo ?? "").Trim().ToUpperInvariant();
        bool validTime = TimeOnly.TryParseExact(vm.Inicio, "HH:mm", out var start) && TimeOnly.TryParseExact(vm.Fin, "HH:mm", out _);
        TimeOnly.TryParseExact(vm.Fin, "HH:mm", out var end);
        int a = validTime ? start.Hour * 60 + start.Minute : 0, b = validTime ? end.Hour * 60 + end.Minute : 0;
        if (!validTime || a >= b)
            ModelState.AddModelError("Fin", "Indique un intervalo válido: el fin debe ser posterior al inicio.");
        if (!await db.Cursos.AnyAsync(x => x.Id == vm.CursoId && x.Activo && x.Carrera!.Activa))
            ModelState.AddModelError("CursoId", "Seleccione un curso de una carrera activa.");
        if (!await db.Docentes.AnyAsync(x => x.Id == vm.DocenteId && x.Activo))
            ModelState.AddModelError("DocenteId", "Seleccione un docente activo.");
        if (!await db.Periodos.AnyAsync(x => x.Id == vm.PeriodoId))
            ModelState.AddModelError("PeriodoId", "Seleccione un período válido.");
        if (await db.Grupos.AnyAsync(x => x.Id != id && x.Codigo == vm.Codigo && x.PeriodoId == vm.PeriodoId))
            ModelState.AddModelError("Codigo", "El código ya existe en ese período.");
        if (validTime && await db.Grupos.AnyAsync(x => x.Id != id && x.Activo && x.DocenteId == vm.DocenteId && x.PeriodoId == vm.PeriodoId && x.Dia == vm.Dia && x.InicioMinutos < b && a < x.FinMinutos))
            ModelState.AddModelError("DocenteId", "El docente tiene otro grupo con horario traslapado.");
        int occupied = await db.DetallesMatricula.CountAsync(x => x.GrupoId == id && x.Estado == "Activo" && x.Matricula!.Estado == "Confirmada");
        if (vm.Cupo < occupied)
            ModelState.AddModelError("Cupo", "El cupo no puede ser inferior a la ocupación actual.");
        var old = id > 0 ? await db.Grupos.FindAsync(id) : null;
        if (occupied > 0 && old != null && (old.CursoId != vm.CursoId || old.PeriodoId != vm.PeriodoId || old.Dia != vm.Dia || old.InicioMinutos != a || old.FinMinutos != b))
            ModelState.AddModelError("", "Un grupo con estudiantes no puede cambiar de curso, período u horario; reasigne primero las matrículas.");
        if (occupied > 0 && !vm.Activo)
            ModelState.AddModelError("Activo", "No puede desactivar un grupo con estudiantes activos.");
        if (ModelState.IsValid)
        {
            try
            {
                var g = old ?? new Grupo();
                g.Codigo = vm.Codigo;
                g.CursoId = vm.CursoId;
                g.DocenteId = vm.DocenteId;
                g.PeriodoId = vm.PeriodoId;
                g.Cupo = vm.Cupo;
                g.Dia = vm.Dia;
                g.InicioMinutos = a;
                g.FinMinutos = b;
                g.Activo = vm.Activo;
                if (id == 0)
                    db.Grupos.Add(g);
                await db.SaveChangesAsync();
                TempData["Ok"] = "Grupo guardado con su docente y horario.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "No se pudo guardar. Revise el código y los datos relacionados.");
            }
        }

        await Opciones();
        return View("Formulario", vm);
    }

    [HttpPost]
    public async Task<IActionResult> Estado(int id)
    {
        var g = await db.Grupos.FindAsync(id);
        if (g == null)
            return NotFound();
        if (g.Activo && await db.DetallesMatricula.AnyAsync(x => x.GrupoId == id && x.Estado == "Activo" && x.Matricula!.Estado == "Confirmada"))
        {
            TempData["Error"] = "El grupo tiene estudiantes activos; no puede desactivarse.";
        }
        else
        {
            g.Activo = !g.Activo;
            await db.SaveChangesAsync();
            TempData["Ok"] = "Estado del grupo actualizado.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task Opciones()
    {
        ViewBag.Cursos = new SelectList(await db.Cursos.Where(x => x.Activo && x.Carrera!.Activa).OrderBy(x => x.Nombre).ToListAsync(), "Id", "Nombre");
        ViewBag.Docentes = new SelectList(await db.Docentes.Where(x => x.Activo).OrderBy(x => x.Nombre).ToListAsync(), "Id", "Nombre");
        ViewBag.Periodos = new SelectList(await db.Periodos.OrderByDescending(x => x.InicioMatricula).ToListAsync(), "Id", "Codigo");
    }
}
