using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_VargasAnaCarolina.Models;
using ProyectoFinal_VargasAnaCarolina.Services;

namespace ProyectoFinal_VargasAnaCarolina.Data;
public static class SemillaFinal
{
    public static async Task Ejecutar(CampusContext db, UserManager<CampusUser> users, IConfiguration cfg)
    {
        var now = RelojAcademico.Ahora;
        var demo = await db.Periodos.SingleOrDefaultAsync(x => x.Codigo == "FINAL-DEMO");
        if (demo == null)
        {
            demo = new Periodo
            {
                Codigo = "FINAL-DEMO",
                InicioMatricula = now.AddDays(-2),
                FinMatricula = now.AddMonths(2),
                LimiteRetiro = now.AddMonths(3)
            };
            db.Periodos.Add(demo);
            await db.SaveChangesAsync();
        }

        var first = await db.Carreras.FirstAsync(x => x.Codigo == "IS");
        for (int i = 1; i <= 7; i++)
        {
            string code = "DEM-" + i;
            if (!await db.Cursos.AnyAsync(x => x.Codigo == code))
                db.Cursos.Add(new Curso { Codigo = code, Nombre = "Curso de especialidad " + i, Creditos = i % 3 + 2, CarreraId = first.Id });
        }

        await db.SaveChangesAsync();
        var teacher = await db.Docentes.OrderBy(x => x.Id).FirstAsync();
        var teacherEmail = cfg["Demo:Accounts:TeacherEmail"] ?? "docente@campus.local";
        var teacherPassword = cfg["Demo:Accounts:TeacherPassword"] ?? "Docente!2026";
        var cuenta = await users.FindByEmailAsync(teacherEmail);
        if (cuenta == null)
        {
            cuenta = new CampusUser
            {
                UserName = teacherEmail,
                Email = teacherEmail
            };
            var r = await users.CreateAsync(cuenta, teacherPassword);
            if (!r.Succeeded)
                throw new InvalidOperationException("No se pudo crear la cuenta docente: " + string.Join("; ", r.Errors.Select(x => x.Description)));
        }
        else
            await Inicializador.AsegurarContrasenaDemo(users, cuenta, teacherPassword, "docente");

        if (!await users.IsInRoleAsync(cuenta, "Docente"))
        {
            var role = await users.AddToRoleAsync(cuenta, "Docente");
            if (!role.Succeeded)
                throw new InvalidOperationException("No se pudo asignar el rol Docente: " + string.Join("; ", role.Errors.Select(x => x.Description)));
        }

        teacher.UserId = cuenta.Id;
        teacher.Activo = true;
        await db.SaveChangesAsync();
        var courses = await db.Cursos.Where(x => x.CarreraId == first.Id && x.Activo).OrderBy(x => x.Id).ToListAsync();
        for (int i = 0; i < courses.Count; i++)
        {
            var code = "G-" + (i + 1);
            if (!await db.Grupos.AnyAsync(x => x.Codigo == code && x.PeriodoId == demo.Id))
                db.Grupos.Add(new Grupo { Codigo = code, CursoId = courses[i].Id, DocenteId = teacher.Id, PeriodoId = demo.Id, Cupo = 25, Dia = i % 6 + 1, InicioMinutos = 480 + (i / 6) * 150, FinMinutos = 600 + (i / 6) * 150 });
        }

        await db.SaveChangesAsync();
        var student = await db.Estudiantes.FirstAsync(x => x.Identificacion == "DEMO-001");
        if (!await db.Matriculas.AnyAsync(x => x.Numero == "MAT-DEMO-FINAL"))
        {
            var group = await db.Grupos.FirstAsync(x => x.PeriodoId == demo.Id);
            var m = new Matricula
            {
                Numero = "MAT-DEMO-FINAL",
                EstudianteId = student.Id,
                PeriodoId = demo.Id,
                CarreraHistoricaId = student.CarreraId,
                Fecha = DateTime.UtcNow
            };
            db.Matriculas.Add(m);
            await db.SaveChangesAsync();
            db.DetallesMatricula.Add(new DetalleMatricula { MatriculaId = m.Id, CursoId = group.CursoId, GrupoId = group.Id });
            await db.SaveChangesAsync();
        }
    }
}
