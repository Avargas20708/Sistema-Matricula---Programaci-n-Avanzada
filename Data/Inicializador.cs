using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_VargasAnaCarolina.Models;
using ProyectoFinal_VargasAnaCarolina.Services;
using ProyectoFinal_VargasAnaCarolina.ViewModels;

namespace ProyectoFinal_VargasAnaCarolina.Data;
public static class Inicializador
{
    public static async Task Ejecutar(IServiceProvider services, IConfiguration cfg)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CampusContext>();
        if (cfg.GetValue<bool>("Demo:Sqlite"))
            await db.Database.EnsureCreatedAsync();
        else
            await db.Database.MigrateAsync();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[]
        {
            "Estudiante",
            "Administrador",
            "Docente"
        }

        )
            if (!await roles.RoleExistsAsync(role))
            {
                var r = await roles.CreateAsync(new(role));
                if (!r.Succeeded)
                    throw new InvalidOperationException("No se pudo crear el rol.");
            }

        if (cfg.GetValue<bool>("Demo:Seed"))
        {
            if (!await db.Carreras.AnyAsync())
            {
                db.Carreras.AddRange(new Carrera { Codigo = "IS", Nombre = "Ingeniería en Sistemas", Descripcion = "Desarrollo de software, datos y soluciones tecnológicas." }, new Carrera { Codigo = "AE", Nombre = "Administración de Empresas", Descripcion = "Gestión de organizaciones, proyectos y recursos." });
                await db.SaveChangesAsync();
            }

            if (!await db.Cursos.AnyAsync())
            {
                db.Cursos.Add(new() { Codigo = "IS-101", Nombre = "Programación I", Creditos = 4, CarreraId = (await db.Carreras.OrderBy(x => x.Id).FirstAsync()).Id });
                await db.SaveChangesAsync();
            }

            if (!await db.Docentes.AnyAsync())
            {
                db.Docentes.Add(new() { Identificacion = "DOC-DEMO", Nombre = "Docente de demostración", Correo = "docente@campus.local", Telefono = "8888-7777" });
                await db.SaveChangesAsync();
            }

            if (!await db.Periodos.AnyAsync())
            {
                var inicio = RelojAcademico.Ahora.AddDays(-1);
                db.Periodos.Add(new Periodo { Codigo = $"DEMO-{RelojAcademico.Ahora:yyyy}-I", InicioMatricula = inicio, FinMatricula = inicio.AddMonths(1), LimiteRetiro = inicio.AddMonths(2) });
                await db.SaveChangesAsync();
            }
        }

        await AsegurarPeriodos(db);
        var users = scope.ServiceProvider.GetRequiredService<UserManager<CampusUser>>();
        var username = cfg["Bootstrap:AdminUsername"] ?? "Admin";
        var email = cfg["Bootstrap:AdminEmail"] ?? "Admin@campus.local";
        var password = cfg["Bootstrap:AdminPassword"] ?? "Admin123!";
        var demoSeed = cfg.GetValue<bool>("Demo:Seed");
        var admin = await users.FindByNameAsync(username) ?? await users.FindByEmailAsync(email);
        if (admin == null)
        {
            admin = new CampusUser
            {
                UserName = username,
                Email = email,
                EmailConfirmed = true
            };
            var r = await users.CreateAsync(admin, password);
            if (!r.Succeeded)
                throw new InvalidOperationException("No se pudo crear la cuenta de administración: " + string.Join("; ", r.Errors.Select(x => x.Description)));
        }
        else if (demoSeed)
        {
            if (admin.UserName != username || admin.Email != email)
            {
                admin.UserName = username;
                admin.Email = email;
                var update = await users.UpdateAsync(admin);
                if (!update.Succeeded)
                    throw new InvalidOperationException("No se pudo establecer el usuario de administración: " + string.Join("; ", update.Errors.Select(x => x.Description)));
            }

            await AsegurarContrasenaDemo(users, admin, password, "administración");
        }

        if (!await users.IsInRoleAsync(admin, "Administrador"))
        {
            var r = await users.AddToRoleAsync(admin, "Administrador");
            if (!r.Succeeded)
                throw new InvalidOperationException("No se pudo asignar administración: " + string.Join("; ", r.Errors.Select(x => x.Description)));
        }

        if (demoSeed)
        {
            var studentEmail = cfg["Demo:Accounts:StudentEmail"] ?? "estudiante@campus.local";
            var studentPassword = cfg["Demo:Accounts:StudentPassword"] ?? "Estudiante!2026";
            var teacherEmail = cfg["Demo:Accounts:TeacherEmail"] ?? "docente@campus.local";
            var teacherPassword = cfg["Demo:Accounts:TeacherPassword"] ?? "Docente!2026";
            var student = await AsegurarCuentaDemo(users, studentEmail, studentPassword, "Estudiante");
            await AsegurarCuentaDemo(users, teacherEmail, teacherPassword, "Docente");
            var carrera = await db.Carreras.FirstAsync(x => x.Activa);
            if (cfg.GetValue<bool>("Demo:Sqlite"))
                await LimpiarPersonasDemo(db, users, student, teacherEmail, carrera.Id);
            await AsegurarExpedienteDemo(db, student, carrera.Id);

            await SemillaFinal.Ejecutar(db, users, cfg);
        }
    }

    internal static async Task<CampusUser> AsegurarCuentaDemo(UserManager<CampusUser> users, string email, string password, string role)
    {
        var user = await users.FindByEmailAsync(email);
        if (user == null)
        {
            user = new CampusUser { UserName = email, Email = email };
            var created = await users.CreateAsync(user, password);
            if (!created.Succeeded)
                throw new InvalidOperationException($"No se pudo crear la cuenta {role}: " + string.Join("; ", created.Errors.Select(x => x.Description)));
        }
        else if (user.UserName != email || user.Email != email)
        {
            user.UserName = email;
            user.Email = email;
            var updated = await users.UpdateAsync(user);
            if (!updated.Succeeded)
                throw new InvalidOperationException($"No se pudo establecer el usuario {role}: " + string.Join("; ", updated.Errors.Select(x => x.Description)));
        }

        await AsegurarContrasenaDemo(users, user, password, role);
        if (!await users.IsInRoleAsync(user, role))
        {
            var assigned = await users.AddToRoleAsync(user, role);
            if (!assigned.Succeeded)
                throw new InvalidOperationException($"No se pudo asignar el rol {role}: " + string.Join("; ", assigned.Errors.Select(x => x.Description)));
        }

        return user;
    }

    internal static async Task AsegurarExpedienteDemo(CampusContext db, CampusUser studentUser, int carreraId)
    {
        var student = await db.Estudiantes.SingleOrDefaultAsync(x => x.UserId == studentUser.Id)
            ?? await db.Estudiantes.SingleOrDefaultAsync(x => x.Identificacion == "DEMO-001");
        if (student == null)
        {
            student = new Estudiante { UserId = studentUser.Id };
            db.Estudiantes.Add(student);
        }
        else if (student.UserId != studentUser.Id)
            throw new InvalidOperationException("La identificación de demostración ya pertenece a otro expediente.");

        student.Identificacion = "DEMO-001";
        student.Nombre = "Estudiante de demostración";
        student.Telefono = "8888-9999";
        student.Direccion = "San José";
        student.CarreraId = carreraId;
        student.Activo = true;
        await db.SaveChangesAsync();
    }

    private static async Task LimpiarPersonasDemo(CampusContext db, UserManager<CampusUser> users, CampusUser studentUser, string teacherEmail, int carreraId)
    {
        const string marker = "SM-default-personas-v1";
        await db.Database.ExecuteSqlRawAsync("CREATE TABLE IF NOT EXISTS DemoMaintenance (Name TEXT PRIMARY KEY, AppliedAt TEXT NOT NULL)");
        if (await db.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM DemoMaintenance WHERE Name = {0}", marker).SingleAsync() > 0)
            return;

        await using var transaction = await db.Database.BeginTransactionAsync();
        var teacherUser = await users.FindByEmailAsync(teacherEmail) ?? throw new InvalidOperationException("No se encontró la cuenta docente predeterminada.");
        var studentUserIdsToDelete = new HashSet<string>();
        var teacherUserIdsToDelete = new HashSet<string>();
        var students = await db.Estudiantes.OrderBy(x => x.Id).ToListAsync();
        var defaultStudent = students.FirstOrDefault(x => x.UserId == studentUser.Id) ?? students.FirstOrDefault(x => x.Identificacion == "DEMO-001");
        if (defaultStudent == null)
        {
            defaultStudent = new Estudiante { UserId = studentUser.Id, Identificacion = "DEMO-001", Nombre = "Estudiante de demostración", Telefono = "8888-9999", Direccion = "San José", CarreraId = carreraId };
            db.Estudiantes.Add(defaultStudent);
        }

        var otherStudents = students.Where(x => x.Id != defaultStudent.Id).ToList();
        var otherStudentIds = otherStudents.Select(x => x.Id).ToArray();
        foreach (var other in otherStudents)
            if (!string.IsNullOrWhiteSpace(other.UserId))
                studentUserIdsToDelete.Add(other.UserId);

        var oldStudentMatriculas = await db.Matriculas.Where(x => otherStudentIds.Contains(x.EstudianteId)).ToListAsync();
        var oldMatriculaIds = oldStudentMatriculas.Select(x => x.Id).ToArray();
        db.DetallesMatricula.RemoveRange(await db.DetallesMatricula.Where(x => oldMatriculaIds.Contains(x.MatriculaId)).ToListAsync());
        db.Matriculas.RemoveRange(oldStudentMatriculas);
        db.Estudiantes.RemoveRange(otherStudents);

        var teachers = await db.Docentes.OrderBy(x => x.Id).ToListAsync();
        var defaultTeacher = teachers.FirstOrDefault(x => x.UserId == teacherUser.Id)
            ?? teachers.FirstOrDefault(x => x.Correo == teacherEmail)
            ?? teachers.FirstOrDefault(x => x.Identificacion == "DOC-DEMO")
            ?? teachers.FirstOrDefault();
        if (defaultTeacher == null)
        {
            defaultTeacher = new Docente();
            db.Docentes.Add(defaultTeacher);
        }

        var otherTeachers = teachers.Where(x => x.Id != defaultTeacher.Id).ToList();
        var otherTeacherIds = otherTeachers.Select(x => x.Id).ToArray();
        foreach (var other in otherTeachers)
            if (!string.IsNullOrWhiteSpace(other.UserId))
                teacherUserIdsToDelete.Add(other.UserId);

        var groupsToReassign = await db.Grupos.Where(x => otherTeacherIds.Contains(x.DocenteId)).ToListAsync();
        foreach (var group in groupsToReassign)
            group.DocenteId = defaultTeacher.Id;
        db.Docentes.RemoveRange(otherTeachers);
        await db.SaveChangesAsync();

        defaultStudent.UserId = studentUser.Id;
        defaultStudent.Identificacion = "DEMO-001";
        defaultStudent.Nombre = "Estudiante de demostración";
        defaultStudent.Telefono = "8888-9999";
        defaultStudent.Direccion = "San José";
        defaultStudent.CarreraId = carreraId;
        defaultStudent.Activo = true;

        defaultTeacher.UserId = teacherUser.Id;
        defaultTeacher.Identificacion = "DOC-DEMO";
        defaultTeacher.Nombre = "Docente de demostración";
        defaultTeacher.Correo = teacherEmail;
        defaultTeacher.Telefono = "8888-7777";
        defaultTeacher.Activo = true;
        await db.SaveChangesAsync();

        var accountsToDelete = new Dictionary<string, CampusUser>();
        foreach (var role in new[] { "Estudiante", "Docente" })
            foreach (var user in await users.GetUsersInRoleAsync(role))
                if (user.Id != studentUser.Id && user.Id != teacherUser.Id)
                    accountsToDelete[user.Id] = user;
        foreach (var id in studentUserIdsToDelete.Concat(teacherUserIdsToDelete).Distinct())
        {
            var user = await users.FindByIdAsync(id);
            if (user != null && user.Id != studentUser.Id && user.Id != teacherUser.Id)
                accountsToDelete[user.Id] = user;
        }

        foreach (var user in accountsToDelete.Values)
        {
            if (await users.IsInRoleAsync(user, "Administrador"))
                continue;
            var deleted = await users.DeleteAsync(user);
            if (!deleted.Succeeded)
                throw new InvalidOperationException("No se pudo eliminar una cuenta estudiante o docente anterior: " + string.Join("; ", deleted.Errors.Select(x => x.Description)));
        }

        await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO DemoMaintenance (Name, AppliedAt) VALUES ({marker}, {DateTime.UtcNow:O})");
        await transaction.CommitAsync();
    }

    internal static async Task AsegurarContrasenaDemo(UserManager<CampusUser> users, CampusUser user, string password, string perfil)
    {
        if (!await users.CheckPasswordAsync(user, password))
        {
            var token = await users.GeneratePasswordResetTokenAsync(user);
            var reset = await users.ResetPasswordAsync(user, token, password);
            if (!reset.Succeeded)
                throw new InvalidOperationException($"No se pudo establecer la contraseña de {perfil}: " + string.Join("; ", reset.Errors.Select(x => x.Description)));
        }

        if (!user.Habilitado || !user.EmailConfirmed || user.LockoutEnd.HasValue || user.AccessFailedCount != 0)
        {
            user.Habilitado = true;
            user.EmailConfirmed = true;
            user.LockoutEnd = null;
            user.AccessFailedCount = 0;
            var update = await users.UpdateAsync(user);
            if (!update.Succeeded)
                throw new InvalidOperationException($"No se pudo habilitar la cuenta de {perfil}: " + string.Join("; ", update.Errors.Select(x => x.Description)));
        }
    }

    private static async Task AsegurarPeriodos(CampusContext db)
    {
        var periodos = new[]
        {
            new Periodo
            {
                Codigo = "III-2026",
                InicioMatricula = new DateTime(2026, 9, 1),
                FinMatricula = new DateTime(2026, 12, 31, 23, 59, 59),
                LimiteRetiro = new DateTime(2027, 1, 31, 23, 59, 59)
            },
            new Periodo
            {
                Codigo = "I-2027",
                InicioMatricula = new DateTime(2027, 1, 1),
                FinMatricula = new DateTime(2027, 4, 30, 23, 59, 59),
                LimiteRetiro = new DateTime(2027, 5, 31, 23, 59, 59)
            },
            new Periodo
            {
                Codigo = "II-2027",
                InicioMatricula = new DateTime(2027, 5, 1),
                FinMatricula = new DateTime(2027, 8, 31, 23, 59, 59),
                LimiteRetiro = new DateTime(2027, 9, 30, 23, 59, 59)
            }
        };
        var legacy = await db.Periodos.SingleOrDefaultAsync(x => x.Codigo == "DEMO-2026-I");
        var cambios = false;
        foreach (var periodo in periodos)
        {
            var existente = await db.Periodos.SingleOrDefaultAsync(x => x.Codigo == periodo.Codigo);
            if (existente != null)
                continue;
            if (periodo.Codigo == "III-2026" && legacy != null)
            {
                legacy.Codigo = periodo.Codigo;
                legacy.InicioMatricula = periodo.InicioMatricula;
                legacy.FinMatricula = periodo.FinMatricula;
                legacy.LimiteRetiro = periodo.LimiteRetiro;
            }
            else
                db.Periodos.Add(periodo);
            cambios = true;
        }

        if (cambios)
            await db.SaveChangesAsync();
    }
}
