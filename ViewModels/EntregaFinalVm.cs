using System.ComponentModel.DataAnnotations;
using ProyectoFinal_VargasAnaCarolina.Models;

namespace ProyectoFinal_VargasAnaCarolina.ViewModels;
public class GrupoVm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ingrese el código del grupo."), StringLength(20, ErrorMessage = "El código admite hasta 20 caracteres.")]
    public string Codigo { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un curso.")]
    public int CursoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un docente.")]
    public int DocenteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un período.")]
    public int PeriodoId { get; set; }

    [Range(1, 300, ErrorMessage = "El cupo debe estar entre 1 y 300.")]
    public int Cupo { get; set; } = 30;

    [Range(0, 6, ErrorMessage = "Seleccione un día válido.")]
    public int Dia { get; set; } = 1;

    [Required(ErrorMessage = "Indique la hora inicial.")]
    public string Inicio { get; set; } = "08:00";

    [Required(ErrorMessage = "Indique la hora final.")]
    public string Fin { get; set; } = "10:00";
    public bool Activo { get; set; } = true;
}

public class SeleccionVm
{
    public int PeriodoId { get; set; }
    public int CarreraId { get; set; }
    public List<int> GrupoIds { get; set; } = [];
    public Estudiante? Estudiante { get; set; }
    public List<Periodo> Periodos { get; set; } = [];
    public List<GrupoOferta> Oferta { get; set; } = [];
}

public record GrupoOferta(Grupo Grupo, int Ocupados, bool YaMatriculado = false)
{
    public int Disponibles => Math.Max(0, Grupo.Cupo - Ocupados);
}

public record PaginaVm(int Page, int Total, int PageSize, string BaseUrl, string Parametros = "")
{
    public int Pages => (int)Math.Ceiling(Total / (double)PageSize);
}

public record CupoVm(int Total, int Ocupados);
public record ResumenVm(int Cursos, int Creditos, string Mensaje);
public class AccesoDocenteVm
{
    public int Id { get; set; }

    [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password)]
    public string Password { get; set; } = "";
}
