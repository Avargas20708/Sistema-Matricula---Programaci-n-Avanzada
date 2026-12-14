using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_VargasAnaCarolina.Data;
using ProyectoFinal_VargasAnaCarolina.Models;
using ProyectoFinal_VargasAnaCarolina.ViewModels;

namespace ProyectoFinal_VargasAnaCarolina.Controllers;
public class AccountController(SignInManager<CampusUser> signin, UserManager<CampusUser> users, CampusContext db, IConfiguration configuration) : Controller
{
    [Authorize(Roles = "Administrador"), HttpGet]
    public IActionResult Register() => RedirectToAction("Create", "Estudiantes");

    [HttpGet]
    public IActionResult Login(string? returnUrl = null, bool admin = false, bool estudiante = false, bool docente = false)
    {
        var tipoAcceso = admin ? "Administrador" : docente ? "Docente" : "Estudiante";
        var vm = new LoginVm
        {
            ReturnUrl = returnUrl,
            TipoAcceso = tipoAcceso
        };
        if (admin)
        {
            vm.Correo = configuration["Bootstrap:AdminUsername"] ?? "Admin";
            ViewBag.AdminLogin = true;
        }

        ViewBag.AdminUsername = configuration["Bootstrap:AdminUsername"] ?? "Admin";
        ViewBag.LoginMode = tipoAcceso;
        ViewBag.DemoAccounts = configuration.GetValue<bool>("Demo:Seed");
        ViewBag.DemoStorage = configuration.GetValue<bool>("Demo:Sqlite") ? "SQLite Demo" : "SQL Server";
        ViewBag.StudentEmail = configuration["Demo:Accounts:StudentEmail"] ?? "estudiante@campus.local";
        ViewBag.StudentPassword = configuration["Demo:Accounts:StudentPassword"] ?? "Estudiante!2026";
        ViewBag.TeacherEmail = configuration["Demo:Accounts:TeacherEmail"] ?? "docente@campus.local";
        ViewBag.TeacherPassword = configuration["Demo:Accounts:TeacherPassword"] ?? "Docente!2026";
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginVm vm)
    {
        ViewBag.AdminUsername = configuration["Bootstrap:AdminUsername"] ?? "Admin";
        ViewBag.DemoAccounts = configuration.GetValue<bool>("Demo:Seed");
        ViewBag.DemoStorage = configuration.GetValue<bool>("Demo:Sqlite") ? "SQLite Demo" : "SQL Server";
        ViewBag.StudentEmail = configuration["Demo:Accounts:StudentEmail"] ?? "estudiante@campus.local";
        ViewBag.StudentPassword = configuration["Demo:Accounts:StudentPassword"] ?? "Estudiante!2026";
        ViewBag.TeacherEmail = configuration["Demo:Accounts:TeacherEmail"] ?? "docente@campus.local";
        ViewBag.TeacherPassword = configuration["Demo:Accounts:TeacherPassword"] ?? "Docente!2026";
        var tipoAcceso = vm.TipoAcceso is "Administrador" or "Docente" ? vm.TipoAcceso : "Estudiante";
        ViewBag.LoginMode = tipoAcceso;
        ViewBag.AdminLogin = tipoAcceso == "Administrador";
        if (ModelState.IsValid)
        {
            var identificador = (vm.Correo ?? "").Trim();
            var studentEmail = configuration["Demo:Accounts:StudentEmail"] ?? "estudiante@campus.local";
            var studentPassword = configuration["Demo:Accounts:StudentPassword"] ?? "Estudiante!2026";
            if (configuration.GetValue<bool>("Demo:Seed")
                && tipoAcceso == "Estudiante"
                && identificador.Equals(studentEmail, StringComparison.OrdinalIgnoreCase)
                && vm.Password == studentPassword)
            {
                var demoStudent = await Inicializador.AsegurarCuentaDemo(users, studentEmail, studentPassword, "Estudiante");
                var carrera = await db.Carreras.Where(x => x.Activa).OrderBy(x => x.Id).FirstOrDefaultAsync();
                if (carrera == null)
                {
                    ModelState.AddModelError(string.Empty, "No existe una carrera activa para completar el expediente de estudiante. Consulte a administración.");
                    return View(vm);
                }

                await Inicializador.AsegurarExpedienteDemo(db, demoStudent, carrera.Id);
            }

            var user = await users.FindByNameAsync(identificador) ?? await users.FindByEmailAsync(identificador.ToLowerInvariant());
            var rolIncorrecto = false;
            if (user != null && user.Habilitado)
            {
                if (!await users.IsInRoleAsync(user, tipoAcceso))
                {
                    rolIncorrecto = true;
                    if (await RepararRolDesdeExpediente(user, vm.Password, tipoAcceso))
                        return Url.IsLocalUrl(vm.ReturnUrl) ? LocalRedirect(vm.ReturnUrl!) : RedirectToAction("Index", "Home");
                }
                else
                {
                    var r = await signin.PasswordSignInAsync(user, vm.Password, false, true);
                    if (r.Succeeded)
                        return Url.IsLocalUrl(vm.ReturnUrl) ? LocalRedirect(vm.ReturnUrl!) : RedirectToAction("Index", "Home");
                    if (r.IsLockedOut)
                        ModelState.AddModelError("", "La cuenta está bloqueada temporalmente por varios intentos. En el perfil Demo, reinicie la aplicación para restablecer las credenciales de prueba.");
                    else if (r.IsNotAllowed)
                        ModelState.AddModelError("", "El acceso de esta cuenta no está habilitado. Consulte a administración.");
                }
            }
            else if (user != null)
                ModelState.AddModelError("", "La cuenta está deshabilitada. Consulte a administración.");

            if (!rolIncorrecto && !ModelState.ContainsKey(string.Empty))
                ModelState.AddModelError("", "No fue posible ingresar. Revise sus credenciales o consulte a administración si su cuenta está bloqueada.");
        }

        return View(vm);
    }

    private async Task<bool> RepararRolDesdeExpediente(CampusUser user, string password, string role)
    {
        if (role == "Administrador")
        {
            ModelState.AddModelError(string.Empty, "La cuenta no tiene el rol de administrador asignado.");
            return false;
        }

        var email = user.Email ?? string.Empty;
        var studentEmail = configuration["Demo:Accounts:StudentEmail"] ?? "estudiante@campus.local";
        var teacherEmail = configuration["Demo:Accounts:TeacherEmail"] ?? "docente@campus.local";
        Estudiante? student = null;
        Docente? teacher = null;

        if (role == "Estudiante")
        {
            student = await db.Estudiantes.SingleOrDefaultAsync(x => x.UserId == user.Id && x.Activo);
            if (student == null && email.Equals(studentEmail, StringComparison.OrdinalIgnoreCase))
                student = await db.Estudiantes.SingleOrDefaultAsync(x => x.Identificacion == "DEMO-001" && x.Activo && (x.UserId == string.Empty || x.UserId == user.Id));
        }
        else if (role == "Docente")
        {
            teacher = await db.Docentes.SingleOrDefaultAsync(x => x.UserId == user.Id && x.Activo);
            if (teacher == null && email.Equals(teacherEmail, StringComparison.OrdinalIgnoreCase))
                teacher = await db.Docentes.SingleOrDefaultAsync(x => x.Correo.ToLower() == email.ToLower() && x.Activo && (x.UserId == null || x.UserId == user.Id));
        }

        if (student == null && teacher == null)
        {
            ModelState.AddModelError(string.Empty, $"La cuenta no tiene un expediente activo asociado al perfil {role.ToLowerInvariant()}.");
            return false;
        }

        if (await users.IsLockedOutAsync(user))
        {
            ModelState.AddModelError(string.Empty, "La cuenta está bloqueada temporalmente por varios intentos. Consulte a administración.");
            return false;
        }

        if (!await users.CheckPasswordAsync(user, password))
        {
            await users.AccessFailedAsync(user);
            ModelState.AddModelError(string.Empty, "No fue posible ingresar. Revise sus credenciales o consulte a administración si su cuenta está bloqueada.");
            return false;
        }

        var strategy = db.Database.CreateExecutionStrategy();
        var error = await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync();
            if (student != null && string.IsNullOrEmpty(student.UserId))
                student.UserId = user.Id;
            if (teacher != null && string.IsNullOrEmpty(teacher.UserId))
                teacher.UserId = user.Id;
            await db.SaveChangesAsync();

            if (!await users.IsInRoleAsync(user, role))
            {
                var assigned = await users.AddToRoleAsync(user, role);
                if (!assigned.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return "No se pudo reparar el rol de la cuenta: " + string.Join("; ", assigned.Errors.Select(x => x.Description));
                }
            }

            var stamp = await users.UpdateSecurityStampAsync(user);
            if (!stamp.Succeeded)
            {
                await transaction.RollbackAsync();
                return "No se pudo renovar la seguridad de la cuenta: " + string.Join("; ", stamp.Errors.Select(x => x.Description));
            }

            var reset = await users.ResetAccessFailedCountAsync(user);
            if (!reset.Succeeded)
            {
                await transaction.RollbackAsync();
                return "No se pudo restablecer el contador de intentos fallidos: " + string.Join("; ", reset.Errors.Select(x => x.Description));
            }

            await transaction.CommitAsync();
            return null;
        });

        if (error != null)
        {
            ModelState.AddModelError(string.Empty, error);
            return false;
        }

        await signin.SignInAsync(user, isPersistent: false);
        return true;
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Logout()
    {
        await signin.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    public IActionResult Denied()
    {
        Response.StatusCode = 403;
        return View();
    }
}
