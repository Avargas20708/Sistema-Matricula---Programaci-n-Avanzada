using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ProyectoFinal_VargasAnaCarolina.Models;
public class CampusUser : IdentityUser
{
    public bool Habilitado { get; set; } = true;
}

public class Carrera
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ingrese el código."), StringLength(20)]
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "Ingrese el nombre."), StringLength(120)]
    public string Nombre { get; set; } = "";

    [Range(1, 20, ErrorMessage = "La duración debe estar entre 1 y 20 años.")]
    public int DuracionAnios { get; set; } = 4;

    [Required(ErrorMessage = "Ingrese la descripción."), StringLength(1000)]
    public string Descripcion { get; set; } = "";
    public bool Activa { get; set; } = true;
}

public class Curso
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ingrese el código."), StringLength(20)]
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "Ingrese el nombre."), StringLength(120)]
    public string Nombre { get; set; } = "";

    [Range(1, 12, ErrorMessage = "Los créditos deben ser enteros entre 1 y 12.")]
    public int Creditos { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una carrera.")]
    public int CarreraId { get; set; }
    public Carrera? Carrera { get; set; }
    public bool Activo { get; set; } = true;
}

public class Docente
{
    public string? UserId { get; set; }
    public CampusUser? User { get; set; }
    public int Id { get; set; }

    [Required(ErrorMessage = "Ingrese la identificación."), StringLength(30)]
    public string Identificacion { get; set; } = "";

    [Required(ErrorMessage = "Ingrese el nombre."), StringLength(120)]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "Ingrese el correo."), EmailAddress(ErrorMessage = "Ingrese un correo válido."), StringLength(256)]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "Ingrese el teléfono."), RegularExpression(@"[0-9+() -]{8,20}", ErrorMessage = "Use un teléfono de 8 a 20 caracteres.")]
    public string Telefono { get; set; } = "";
    public bool Activo { get; set; } = true;
}

public class Estudiante
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public CampusUser? User { get; set; }

    [Required, StringLength(30)]
    public string Identificacion { get; set; } = "";

    [Required, StringLength(120)]
    public string Nombre { get; set; } = "";

    [Required, StringLength(20)]
    public string Telefono { get; set; } = "";

    [Required, StringLength(250)]
    public string Direccion { get; set; } = "";
    public int CarreraId { get; set; }
    public Carrera? Carrera { get; set; }
    public bool Activo { get; set; } = true;
}

// Entidades operativas de la entrega final.
public class Periodo
{
    public int Id { get; set; }
    public string Codigo { get; set; } = "";
    public DateTime InicioMatricula { get; set; }
    public DateTime FinMatricula { get; set; }
    public DateTime LimiteRetiro { get; set; }
}

public class Grupo
{
    public int Id { get; set; }
    public string Codigo { get; set; } = "";
    public int CursoId { get; set; }
    public Curso? Curso { get; set; }
    public int DocenteId { get; set; }
    public Docente? Docente { get; set; }
    public int PeriodoId { get; set; }
    public Periodo? Periodo { get; set; }

    [Range(1, 300)]
    public int Cupo { get; set; }

    [Range(0, 6)]
    public int Dia { get; set; }

    [Range(0, 1439)]
    public int InicioMinutos { get; set; } = 480;

    [Range(1, 1440)]
    public int FinMinutos { get; set; } = 600;
    public bool Activo { get; set; } = true;
}

public class Matricula
{
    public int Id { get; set; }
    public string Numero { get; set; } = "";
    public int EstudianteId { get; set; }
    public Estudiante? Estudiante { get; set; }
    public int PeriodoId { get; set; }
    public Periodo? Periodo { get; set; }
    public int CarreraHistoricaId { get; set; }
    public Carrera? CarreraHistorica { get; set; }
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = "Confirmada";
    public ICollection<DetalleMatricula> Detalles { get; set; } = [];
}

public class DetalleMatricula
{
    public int Id { get; set; }
    public int MatriculaId { get; set; }
    public Matricula? Matricula { get; set; }
    public int? GrupoId { get; set; }
    public Grupo? Grupo { get; set; }
    public int CursoId { get; set; }
    public Curso? Curso { get; set; }
    public string Estado { get; set; } = "Activo";
}

public class ProgramaCurso
{
    public int Id { get; set; }
    public int CursoId { get; set; }
    public Curso? Curso { get; set; }
    public string NombreOriginal { get; set; } = "";
    public string ObjetoStorage { get; set; } = "";
    public long Bytes { get; set; }
    public DateTime FechaUtc { get; set; }
}
