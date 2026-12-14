using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_VargasAnaCarolina.Data;
using ProyectoFinal_VargasAnaCarolina.ViewModels;
using ProyectoFinal_VargasAnaCarolina.Services;

namespace ProyectoFinal_VargasAnaCarolina.Controllers;
[Authorize(Roles = "Estudiante")]
public class InscripcionesController(CampusContext db, MatriculacionService service, PdfAcademico pdf, FirebaseCampus firebase) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(int periodoId = 0, int carreraId = 0)
    {
        return View(await Preparar(new SeleccionVm { PeriodoId = periodoId, CarreraId = carreraId }));
    }

    [HttpPost]
    public async Task<IActionResult> Crear(SeleccionVm vm)
    {
        var r = await service.Confirmar(UserId, vm.PeriodoId, vm.CarreraId, vm.GrupoIds ?? []);
        if (r.Id.HasValue)
        {
            TempData["Ok"] = "Matrícula confirmada con control de cupos y horarios.";
            return RedirectToAction(nameof(Historial));
        }

        ModelState.AddModelError("", r.Error!);
        return View("Index", await Preparar(vm));
    }

    [HttpPost]
    public async Task<IActionResult> Retirar(int id)
    {
        var error = await service.Retirar(UserId, id);
        TempData[error == null ? "Ok" : "Error"] = error ?? "Curso retirado. El cupo quedó disponible.";
        return RedirectToAction(nameof(Historial));
    }

    public async Task<IActionResult> Historial()
    {
        var e = await db.Estudiantes.SingleOrDefaultAsync(x => x.UserId == UserId);
        if (e == null)
            return NotFound();
        var list = await db.Matriculas.Include(x => x.Periodo).Include(x => x.CarreraHistorica).Include(x => x.Detalles).ThenInclude(x => x.Curso).Include(x => x.Detalles).ThenInclude(x => x.Grupo).Where(x => x.EstudianteId == e.Id).OrderByDescending(x => x.Fecha).ToListAsync();
        return View(new MisMatriculasVm { Estudiante = e, Matriculas = list });
    }

    public async Task<IActionResult> Comprobante(int id)
    {
        var m = await db.Matriculas.Include(x => x.Estudiante).Include(x => x.Periodo).Include(x => x.CarreraHistorica).Include(x => x.Detalles).ThenInclude(x => x.Curso).SingleOrDefaultAsync(x => x.Id == id && x.Estudiante!.UserId == UserId);
        if (m == null)
            return NotFound();
        var bytes = pdf.Comprobante(m);
        try
        {
            await firebase.GuardarArchivo("comprobantes/" + m.Numero + ".pdf", bytes, "application/pdf");
        }
        catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException)
        {
            TempData["Error"] = "El comprobante se generó, pero no pudo archivarse en Firebase. Reintente la descarga cuando se restablezca el servicio.";
        }

        return File(bytes, "application/pdf", m.Numero + ".pdf");
    }

    private async Task<SeleccionVm> Preparar(SeleccionVm vm)
    {
        vm.Estudiante = await db.Estudiantes.Include(x => x.Carrera).SingleOrDefaultAsync(x => x.UserId == UserId && x.Activo);
        var now = RelojAcademico.Ahora;
        vm.Periodos = await db.Periodos.Where(x => x.FinMatricula >= now).OrderBy(x => x.InicioMatricula).ToListAsync();
        vm.CarreraId = vm.Estudiante?.CarreraId ?? 0;
        if (vm.Periodos.Any(x => x.Id == vm.PeriodoId) && vm.Estudiante?.Carrera?.Activa == true)
        {
            var groups = await db.Grupos.Include(x => x.Curso).Include(x => x.Docente).Where(x => x.Activo && x.Curso!.Activo && x.Docente!.Activo && x.Curso.CarreraId == vm.CarreraId && x.PeriodoId == vm.PeriodoId).OrderBy(x => x.Curso!.Nombre).ThenBy(x => x.Codigo).ToListAsync();
            var counts = await db.DetallesMatricula.Where(x => x.Estado == "Activo" && x.Matricula!.Estado == "Confirmada" && x.GrupoId != null).GroupBy(x => x.GrupoId!.Value).Select(g => new { Id = g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Id, x => x.Count);
            var propios = await db.DetallesMatricula.Where(x => x.Matricula!.EstudianteId == vm.Estudiante.Id && x.Matricula.PeriodoId == vm.PeriodoId && x.Matricula.Estado == "Confirmada" && x.Estado == "Activo").Select(x => x.CursoId).ToListAsync();
            vm.Oferta = groups.Select(g => new GrupoOferta(g, counts.GetValueOrDefault(g.Id), propios.Contains(g.CursoId))).ToList();
        }

        return vm;
    }
}
