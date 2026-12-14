namespace ProyectoFinal_VargasAnaCarolina.Services;
public static class RelojAcademico
{
    public static DateTime Ahora => TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTimeOffset.UtcNow, "America/Costa_Rica").DateTime;

    public static string Horario(int dia, int inicio, int fin) => $"{new[] { "Domingo", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado" }[dia]} {inicio / 60:00}:{inicio % 60:00}-{fin / 60:00}:{fin % 60:00}";
}
