using System.ComponentModel.DataAnnotations;
using ProyectoFinal_VargasAnaCarolina.Models;

namespace ProyectoFinal_VargasAnaCarolina.ViewModels;
/// <summary>Datos necesarios para registrar una matrícula desde administración.</summary>
public class MatriculaCrearVm
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un estudiante.")]
    public int EstudianteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un período.")]
    public int PeriodoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una carrera.")]
    public int CarreraHistoricaId { get; set; }
}

/// <summary>Datos editables de una matrícula existente.</summary>
public class MatriculaEditarVm
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una carrera.")]
    public int CarreraHistoricaId { get; set; }

    [Required, StringLength(20), RegularExpression("^(Confirmada|Anulada)$", ErrorMessage = "Seleccione un estado válido: Confirmada o Anulada.")]
    public string Estado { get; set; } = "Confirmada";
}

/// <summary>Información del estudiante y sus carreras matriculadas.</summary>
public class EstudianteMatriculasVm
{
    public Estudiante Estudiante { get; set; } = null!;
    public IReadOnlyList<Matricula> Matriculas { get; set; } = [];
}

/// <summary>Datos para crear o modificar un período de matrícula.</summary>
public class PeriodoVm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ingrese el código del período."), StringLength(20)]
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "Ingrese el inicio de matrícula.")]
    public DateTime InicioMatricula { get; set; }

    [Required(ErrorMessage = "Ingrese el cierre de matrícula.")]
    public DateTime FinMatricula { get; set; }

    [Required(ErrorMessage = "Ingrese el límite de retiro.")]
    public DateTime LimiteRetiro { get; set; }
}

/// <summary>Formulario para que un estudiante seleccione carrera y cursos.</summary>
public class MatriculaEstudianteVm
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un período de matrícula.")]
    public int PeriodoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una carrera.")]
    public int CarreraId { get; set; }
    public List<int> CursoIds { get; set; } = [];
    public IReadOnlyList<Periodo> Periodos { get; set; } = [];
    public IReadOnlyList<Carrera> Carreras { get; set; } = [];
    public IReadOnlyList<Curso> Cursos { get; set; } = [];
}

/// <summary>Historial de matrículas del estudiante autenticado.</summary>
public class MisMatriculasVm
{
    public Estudiante Estudiante { get; set; } = null!;
    public IReadOnlyList<Matricula> Matriculas { get; set; } = [];
}
