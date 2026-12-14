using System.Data;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_VargasAnaCarolina.Data;
using ProyectoFinal_VargasAnaCarolina.Models;

namespace ProyectoFinal_VargasAnaCarolina.Services;
public class MatriculacionService(CampusContext db)
{
    public async Task<(int? Id, string? Error)> Confirmar(string userId, int periodoId, int carreraId, List<int> grupoIds)
    {
        try
        {
            return await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
            {
                db.ChangeTracker.Clear();
                await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                var e = await db.Estudiantes.SingleOrDefaultAsync(x => x.UserId == userId && x.Activo);
                if (e == null)
                    return (null, "No se encontró un expediente activo.");
                var now = RelojAcademico.Ahora;
                var p = await db.Periodos.FindAsync(periodoId);
                if (p == null || now < p.InicioMatricula || now > p.FinMatricula)
                    return (null, "El período no está abierto para matrícula.");
                if (e.CarreraId != carreraId || !await db.Carreras.AnyAsync(x => x.Id == carreraId && x.Activa))
                    return (null, "Seleccione la carrera activa de su expediente.");
                var ids = grupoIds.Distinct().Order().ToArray();
                if (ids.Length == 0)
                    return (null, "Seleccione al menos un grupo.");
                var groups = await db.Grupos.Include(x => x.Curso).Where(x => ids.Contains(x.Id) && x.Activo && x.Curso!.Activo && x.Docente!.Activo && x.PeriodoId == periodoId && x.Curso.CarreraId == carreraId).OrderBy(x => x.Id).ToListAsync();
                if (groups.Count != ids.Length)
                    return (null, "La selección contiene grupos no disponibles para esta carrera y período.");
                if (groups.Select(x => x.CursoId).Distinct().Count() != groups.Count)
                    return (null, "No puede seleccionar dos grupos del mismo curso.");
                var m = await db.Matriculas.Include(x => x.Detalles).ThenInclude(x => x.Curso).Include(x => x.Detalles).ThenInclude(x => x.Grupo).ThenInclude(x => x!.Curso).SingleOrDefaultAsync(x => x.EstudianteId == e.Id && x.PeriodoId == periodoId);
                if (m != null && m.Estado != "Confirmada")
                    return (null, "La matrícula está anulada; consulte a administración.");
                var active = m?.Detalles.Where(x => x.Estado == "Activo").ToList() ?? [];
                if (active.Any(x => groups.Any(g => g.CursoId == x.CursoId)))
                    return (null, "Ya tiene uno de los cursos seleccionado en su matrícula.");
                var schedules = groups.Concat(active.Where(x => x.Grupo != null).Select(x => x.Grupo!)).ToList();
                for (int i = 0; i < schedules.Count; i++)
                    for (int j = i + 1; j < schedules.Count; j++)
                        if (schedules[i].Dia == schedules[j].Dia && schedules[i].InicioMinutos < schedules[j].FinMinutos && schedules[j].InicioMinutos < schedules[i].FinMinutos)
                            return (null, "Hay un conflicto de horario entre los grupos seleccionados o ya matriculados.");
                if (groups.Sum(x => x.Curso!.Creditos) + active.Sum(x => x.Curso?.Creditos ?? x.Grupo?.Curso?.Creditos ?? 0) > 24)
                    return (null, "La carga académica no puede superar 24 créditos por período.");
                foreach (var g in groups)
                {
                    var used = await db.DetallesMatricula.CountAsync(x => x.GrupoId == g.Id && x.Estado == "Activo" && x.Matricula!.Estado == "Confirmada");
                    if (used >= g.Cupo)
                        return (null, $"El grupo {g.Codigo} no tiene cupos disponibles.");
                }

                if (m == null)
                {
                    m = new Matricula
                    {
                        Numero = $"MAT-{Guid.NewGuid():N}",
                        EstudianteId = e.Id,
                        PeriodoId = periodoId,
                        CarreraHistoricaId = carreraId,
                        Fecha = DateTime.UtcNow
                    };
                    db.Matriculas.Add(m);
                    await db.SaveChangesAsync();
                }

                foreach (var g in groups)
                {
                    var d = m.Detalles.SingleOrDefault(x => x.CursoId == g.CursoId);
                    if (d == null)
                        db.DetallesMatricula.Add(new DetalleMatricula { MatriculaId = m.Id, GrupoId = g.Id, CursoId = g.CursoId, Estado = "Activo" });
                    else
                    {
                        d.GrupoId = g.Id;
                        d.Estado = "Activo";
                    }
                }

                await db.SaveChangesAsync();
                await tx.CommitAsync();
                return ((int? )m.Id, (string? )null);
            });
        }
        catch (DbUpdateException)
        {
            return (null, "La disponibilidad cambió durante la matrícula. Actualice la oferta e intente nuevamente.");
        }
    }

    public async Task<string?> Retirar(string userId, int detalleId)
    {
        var d = await db.DetallesMatricula.Include(x => x.Matricula).ThenInclude(x => x!.Periodo).Include(x => x.Matricula).ThenInclude(x => x!.Estudiante).SingleOrDefaultAsync(x => x.Id == detalleId && x.Matricula!.Estudiante!.UserId == userId);
        if (d == null)
            return "El curso no pertenece a su matrícula.";
        if (d.Estado != "Activo" || d.Matricula!.Estado != "Confirmada")
            return "El curso ya está retirado o la matrícula está anulada.";
        if (RelojAcademico.Ahora > d.Matricula.Periodo!.LimiteRetiro)
            return "El plazo de retiro finalizó.";
        d.Estado = "Retirado";
        await db.SaveChangesAsync();
        return null;
    }
}
