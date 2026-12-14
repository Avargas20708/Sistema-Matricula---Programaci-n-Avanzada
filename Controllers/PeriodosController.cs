using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_VargasAnaCarolina.Data;
using ProyectoFinal_VargasAnaCarolina.Models;
using ProyectoFinal_VargasAnaCarolina.ViewModels;

namespace ProyectoFinal_VargasAnaCarolina.Controllers;
[Authorize(Roles = "Administrador")]
public class PeriodosController(CampusContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var periodos = await db.Periodos.AsNoTracking().OrderByDescending(x => x.InicioMatricula).ToListAsync();
        return View(periodos);
    }

    public IActionResult Create() => View("Formulario", new PeriodoVm { InicioMatricula = ProyectoFinal_VargasAnaCarolina.Services.RelojAcademico.Ahora, FinMatricula = ProyectoFinal_VargasAnaCarolina.Services.RelojAcademico.Ahora.AddMonths(1), LimiteRetiro = ProyectoFinal_VargasAnaCarolina.Services.RelojAcademico.Ahora.AddMonths(2) });
    [HttpPost]
    public async Task<IActionResult> Create(PeriodoVm vm) => await Guardar(0, vm);
    public async Task<IActionResult> Edit(int id)
    {
        var periodo = await db.Periodos.FindAsync(id);
        if (periodo == null)
            return NotFound();
        return View("Formulario", new PeriodoVm { Id = periodo.Id, Codigo = periodo.Codigo, InicioMatricula = periodo.InicioMatricula, FinMatricula = periodo.FinMatricula, LimiteRetiro = periodo.LimiteRetiro });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, PeriodoVm vm) => await Guardar(id, vm);
    private async Task<IActionResult> Guardar(int id, PeriodoVm vm)
    {
        vm.Id = id;
        vm.Codigo = (vm.Codigo ?? "").Trim().ToUpperInvariant();
        if (await db.Periodos.AnyAsync(x => x.Id != id && x.Codigo == vm.Codigo))
            ModelState.AddModelError(nameof(vm.Codigo), "El código del período ya está registrado.");
        if (vm.InicioMatricula >= vm.FinMatricula)
            ModelState.AddModelError(nameof(vm.FinMatricula), "El cierre debe ser posterior al inicio de matrícula.");
        if (vm.LimiteRetiro < vm.FinMatricula)
            ModelState.AddModelError(nameof(vm.LimiteRetiro), "El límite de retiro no puede ser anterior al cierre de matrícula.");
        if (ModelState.IsValid)
        {
            try
            {
                if (id == 0)
                    db.Periodos.Add(new Periodo { Codigo = vm.Codigo, InicioMatricula = vm.InicioMatricula, FinMatricula = vm.FinMatricula, LimiteRetiro = vm.LimiteRetiro });
                else
                {
                    var periodo = await db.Periodos.FindAsync(id);
                    if (periodo == null)
                        return NotFound();
                    periodo.Codigo = vm.Codigo;
                    periodo.InicioMatricula = vm.InicioMatricula;
                    periodo.FinMatricula = vm.FinMatricula;
                    periodo.LimiteRetiro = vm.LimiteRetiro;
                }

                await db.SaveChangesAsync();
                TempData["Ok"] = "Período guardado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "No se pudo guardar el período. Revise que el código no esté duplicado.");
            }
        }

        return View("Formulario", vm);
    }
}
