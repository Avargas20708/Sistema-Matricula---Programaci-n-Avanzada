using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_VargasAnaCarolina.Data;
using ProyectoFinal_VargasAnaCarolina.Models;
using ProyectoFinal_VargasAnaCarolina.ViewModels;

namespace ProyectoFinal_VargasAnaCarolina.Controllers;
/// <summary>Operaciones administrativas para agregar, modificar y eliminar matrículas.</summary>
[Authorize(Roles = "Administrador")]
public class MatriculasController(CampusContext db, ProyectoFinal_VargasAnaCarolina.Services.PdfAcademico pdf, ProyectoFinal_VargasAnaCarolina.Services.FirebaseCampus firebase) : Controller
{
    public async Task<IActionResult> Index(string? q, int? periodoId, int? carreraId, string? estado)
    {
        var query = db.Matriculas.AsNoTracking().Include(x => x.Estudiante).Include(x => x.Periodo).Include(x => x.CarreraHistorica).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(x => x.Numero.Contains(q) || x.Estudiante!.Nombre.Contains(q) || x.Estudiante.Identificacion.Contains(q));
        if (periodoId.HasValue)
            query = query.Where(x => x.PeriodoId == periodoId.Value);
        if (carreraId.HasValue)
            query = query.Where(x => x.CarreraHistoricaId == carreraId.Value);
        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(x => x.Estado == estado);
        ViewBag.Periodos = new SelectList(await db.Periodos.OrderBy(x => x.Codigo).ToListAsync(), "Id", "Codigo", periodoId);
        ViewBag.Carreras = new SelectList(await db.Carreras.OrderBy(x => x.Nombre).ToListAsync(), "Id", "Nombre", carreraId);
        ViewBag.Estado = estado;
        ViewBag.Q = q;
        return View(await query.OrderByDescending(x => x.Fecha).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await CargarOpciones();
        return View(new MatriculaCrearVm());
    }

    [HttpPost]
    public async Task<IActionResult> Create(MatriculaCrearVm vm)
    {
        if (ModelState.IsValid)
        {
            var estudiante = await db.Estudiantes.SingleOrDefaultAsync(x => x.Id == vm.EstudianteId && x.Activo);
            var periodo = await db.Periodos.FindAsync(vm.PeriodoId);
            var carrera = await db.Carreras.SingleOrDefaultAsync(x => x.Id == vm.CarreraHistoricaId && x.Activa);
            if (estudiante == null)
                ModelState.AddModelError(nameof(vm.EstudianteId), "Seleccione un estudiante activo.");
            if (periodo == null)
                ModelState.AddModelError(nameof(vm.PeriodoId), "Seleccione un período válido.");
            if (carrera == null)
                ModelState.AddModelError(nameof(vm.CarreraHistoricaId), "Seleccione una carrera activa.");
            if (await db.Matriculas.AnyAsync(x => x.EstudianteId == vm.EstudianteId && x.PeriodoId == vm.PeriodoId))
                ModelState.AddModelError("", "El estudiante ya tiene una matrícula en ese período.");
            if (ModelState.IsValid)
            {
                try
                {
                    db.Matriculas.Add(new Matricula { Numero = $"MAT-{Guid.NewGuid():N}", EstudianteId = vm.EstudianteId, PeriodoId = vm.PeriodoId, CarreraHistoricaId = vm.CarreraHistoricaId, Fecha = DateTime.UtcNow, Estado = "Confirmada" });
                    await db.SaveChangesAsync();
                    TempData["Ok"] = "Matrícula agregada correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "No se pudo agregar la matrícula. Verifique que el estudiante no esté matriculado en el mismo período.");
                }
            }
        }

        await CargarOpciones();
        return View(vm);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var matricula = await db.Matriculas.FindAsync(id);
        if (matricula == null)
            return NotFound();
        await CargarCarreras();
        return View(new MatriculaEditarVm { Id = id, CarreraHistoricaId = matricula.CarreraHistoricaId, Estado = matricula.Estado });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, MatriculaEditarVm vm)
    {
        var matricula = await db.Matriculas.FindAsync(id);
        if (matricula == null)
            return NotFound();
        if (!await db.Carreras.AnyAsync(x => x.Id == vm.CarreraHistoricaId && x.Activa))
            ModelState.AddModelError(nameof(vm.CarreraHistoricaId), "Seleccione una carrera activa.");
        if (ModelState.IsValid)
        {
            if (await db.DetallesMatricula.AnyAsync(x => x.MatriculaId == id && x.Curso!.CarreraId != vm.CarreraHistoricaId))
            {
                ModelState.AddModelError("", "La carrera no coincide con los cursos de esta matrícula.");
                await CargarCarreras();
                return View(vm);
            }

            matricula.CarreraHistoricaId = vm.CarreraHistoricaId;
            matricula.Estado = vm.Estado.Trim();
            try
            {
                await db.SaveChangesAsync();
                TempData["Ok"] = "Matrícula actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "No se pudo actualizar la matrícula.");
            }
        }

        await CargarCarreras();
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var matricula = await db.Matriculas.FindAsync(id);
        if (matricula == null)
            return NotFound();
        try
        {
            db.Matriculas.Remove(matricula);
            await db.SaveChangesAsync();
            TempData["Ok"] = "Matrícula eliminada correctamente.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "No se puede eliminar la matrícula porque tiene detalles relacionados.";
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Comprobante(int id)
    {
        var m = await db.Matriculas.Include(x => x.Estudiante).Include(x => x.Periodo).Include(x => x.CarreraHistorica).Include(x => x.Detalles).ThenInclude(x => x.Curso).SingleOrDefaultAsync(x => x.Id == id);
        if (m == null)
            return NotFound();
        var bytes = pdf.Comprobante(m);
        try
        {
            await firebase.GuardarArchivo("comprobantes/" + m.Numero + ".pdf", bytes, "application/pdf");
        }
        catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException)
        {
            TempData["Error"] = "El comprobante se generó pero el archivo en Firebase está pendiente.";
        }

        return File(bytes, "application/pdf", m.Numero + ".pdf");
    }

    private async Task CargarOpciones()
    {
        ViewBag.Estudiantes = new SelectList(await db.Estudiantes.AsNoTracking().Where(x => x.Activo).OrderBy(x => x.Nombre).ToListAsync(), "Id", "Nombre");
        ViewBag.Periodos = new SelectList(await db.Periodos.AsNoTracking().OrderByDescending(x => x.InicioMatricula).ToListAsync(), "Id", "Codigo");
        await CargarCarreras();
    }

    private async Task CargarCarreras()
    {
        ViewBag.Carreras = new SelectList(await db.Carreras.AsNoTracking().Where(x => x.Activa).OrderBy(x => x.Nombre).ToListAsync(), "Id", "Nombre");
    }
}
