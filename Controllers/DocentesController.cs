using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_VargasAnaCarolina.Data;
using ProyectoFinal_VargasAnaCarolina.Models;

namespace ProyectoFinal_VargasAnaCarolina.Controllers;
[Authorize(Roles = "Administrador")]
public class DocentesController(CampusContext db, Microsoft.AspNetCore.Identity.UserManager<ProyectoFinal_VargasAnaCarolina.Models.CampusUser> users) : Controller
{
    private Task Choices() => Task.CompletedTask;
    public async Task<IActionResult> Index(string? q)
    {
        ViewBag.Q = q;
        var query = db.Docentes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(x => x.Nombre.Contains(q));
        return View(await query.OrderBy(x => x.Nombre).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var e = await db.Docentes.SingleOrDefaultAsync(x => x.Id == id);
        return e == null ? NotFound() : View(e);
    }

    public async Task<IActionResult> Create()
    {
        await Choices();
        return View("Formulario", new Docente());
    }

    [HttpPost]
    public async Task<IActionResult> Create([Bind("Identificacion,Nombre,Correo,Telefono")] Docente vm)
    {
        return await Guardar(0, vm);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var e = await db.Docentes.FindAsync(id);
        if (e == null)
            return NotFound();
        await Choices();
        return View("Formulario", e);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("Identificacion,Nombre,Correo,Telefono")] Docente vm)
    {
        return await Guardar(id, vm);
    }

    private async Task<IActionResult> Guardar(int id, Docente vm)
    {
        vm.Id = id;
        vm.Nombre = (vm.Nombre ?? "").Trim();
        vm.Identificacion = (vm.Identificacion ?? "").Trim().ToUpperInvariant();
        vm.Correo = (vm.Correo ?? "").Trim().ToLowerInvariant();
        vm.Telefono = (vm.Telefono ?? "").Trim();
        if (await db.Docentes.AnyAsync(x => x.Id != id && x.Identificacion == vm.Identificacion))
            ModelState.AddModelError("Identificacion", "La identificación ya está registrada.");
        if (await db.Docentes.AnyAsync(x => x.Id != id && x.Correo == vm.Correo))
            ModelState.AddModelError("Correo", "El correo ya está registrado.");
        if (ModelState.IsValid)
        {
            try
            {
                if (id == 0)
                    db.Docentes.Add(vm);
                else
                {
                    var e = await db.Docentes.FindAsync(id);
                    if (e == null)
                        return NotFound();
                    e.Identificacion = vm.Identificacion;
                    e.Nombre = vm.Nombre;
                    e.Correo = vm.Correo;
                    e.Telefono = vm.Telefono;
                }

                await db.SaveChangesAsync();
                TempData["Ok"] = "Registro guardado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "No se pudo guardar. Revise los datos duplicados y las relaciones.");
            }
        }

        await Choices();
        return View("Formulario", vm);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var docente = await db.Docentes.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
        if (docente == null)
            return NotFound();
        ViewBag.GruposCount = await db.Grupos.CountAsync(x => x.DocenteId == id);
        return View(docente);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> ConfirmDelete(int id)
    {
        var docente = await db.Docentes.Include(x => x.User).SingleOrDefaultAsync(x => x.Id == id);
        if (docente == null)
            return NotFound();

        ViewBag.GruposCount = await db.Grupos.CountAsync(x => x.DocenteId == id);
        if ((int)ViewBag.GruposCount > 0)
        {
            ModelState.AddModelError(string.Empty, "Reasigne o elimine los grupos asociados antes de eliminar este docente; así se conserva el historial académico.");
            return View(docente);
        }

        var user = docente.User;
        var roles = user == null ? new List<string>() : await users.GetRolesAsync(user);
        if (roles.Contains("Administrador"))
        {
            ModelState.AddModelError(string.Empty, "No se puede eliminar un docente vinculado a una cuenta administradora.");
            return View(docente);
        }

        string? identityError = null;
        try
        {
            await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
            {
                await using var transaction = await db.Database.BeginTransactionAsync();
                db.Docentes.Remove(docente);
                await db.SaveChangesAsync();

                if (user != null && roles.Contains("Docente"))
                {
                    var removedRole = await users.RemoveFromRoleAsync(user, "Docente");
                    if (!removedRole.Succeeded)
                    {
                        identityError = string.Join("; ", removedRole.Errors.Select(x => x.Description));
                        await transaction.RollbackAsync();
                        return;
                    }
                }

                if (user != null && !roles.Except(new[] { "Docente" }, StringComparer.OrdinalIgnoreCase).Any())
                {
                    var deletedUser = await users.DeleteAsync(user);
                    if (!deletedUser.Succeeded)
                    {
                        identityError = string.Join("; ", deletedUser.Errors.Select(x => x.Description));
                        await transaction.RollbackAsync();
                        return;
                    }
                }

                await transaction.CommitAsync();
            });
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "No se pudo eliminar el docente por sus relaciones académicas. Reasigne los grupos antes de volver a intentarlo.");
            return View(docente);
        }

        if (identityError != null)
        {
            ModelState.AddModelError(string.Empty, "No se pudo eliminar la cuenta asociada: " + identityError);
            return View(docente);
        }

        TempData["Ok"] = "Docente y cuenta de acceso eliminados. Los demás roles de una cuenta compartida se conservaron.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Estado(int id)
    {
        var e = await db.Docentes.FindAsync(id);
        return e == null ? NotFound() : View(e);
    }

    [HttpPost, ActionName("Estado")]
    public async Task<IActionResult> ConfirmarEstado(int id)
    {
        var e = await db.Docentes.FindAsync(id);
        if (e == null)
            return NotFound();
        var ahora = DateTime.UtcNow.AddHours(-6);
        if (e.Activo && await db.Grupos.AnyAsync(x => x.DocenteId == id && x.Activo && x.Periodo!.InicioMatricula <= ahora && x.Periodo.FinMatricula >= ahora))
        {
            ModelState.AddModelError("", "Este docente tiene grupos activos en un período abierto. Reasígnelos antes de desactivarlo.");
            return View("Estado", e);
        }

        e.Activo = !e.Activo;
        await db.SaveChangesAsync();
        TempData["Ok"] = "Estado actualizado. Se conservó el historial.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Acceso(int id)
    {
        var d = await db.Docentes.FindAsync(id);
        if (d == null)
            return NotFound();
        ViewBag.Docente = d;
        return View(new ProyectoFinal_VargasAnaCarolina.ViewModels.AccesoDocenteVm { Id = id });
    }

    [HttpPost]
    public async Task<IActionResult> Acceso(int id, ProyectoFinal_VargasAnaCarolina.ViewModels.AccesoDocenteVm vm)
    {
        var d = await db.Docentes.FindAsync(id);
        if (d == null)
            return NotFound();
        ViewBag.Docente = d;
        if (d.UserId != null)
            ModelState.AddModelError("", "El docente ya tiene una cuenta asociada.");
        if (await users.FindByEmailAsync(d.Correo) != null)
            ModelState.AddModelError("", "Ese correo ya está asociado a una cuenta; no se reasigna automáticamente.");
        if (ModelState.IsValid)
        {
            var error = await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
            {
                await using var tx = await db.Database.BeginTransactionAsync();
                var u = new ProyectoFinal_VargasAnaCarolina.Models.CampusUser
                {
                    UserName = d.Correo,
                    Email = d.Correo
                };
                var r = await users.CreateAsync(u, vm.Password);
                if (!r.Succeeded)
                    return string.Join(" ", r.Errors.Select(x => x.Description));
                r = await users.AddToRoleAsync(u, "Docente");
                if (!r.Succeeded)
                    return "No se pudo asignar el rol docente.";
                d.UserId = u.Id;
                await db.SaveChangesAsync();
                await tx.CommitAsync();
                return (string? )null;
            });
            if (error == null)
            {
                TempData["Ok"] = "Acceso docente creado. Entregue la contraseña por un canal privado.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", error);
        }

        return View(vm);
    }
}
