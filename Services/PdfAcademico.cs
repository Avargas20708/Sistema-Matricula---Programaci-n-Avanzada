using PdfSharp.Pdf;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using ProyectoFinal_VargasAnaCarolina.Models;

namespace ProyectoFinal_VargasAnaCarolina.Services;
public class FuenteCampus : IFontResolver
{
    public FontResolverInfo ResolveTypeface(string family, bool bold, bool italic) => new(bold ? "CampusBold" : "CampusRegular");
    public byte[] GetFont(string face)
    {
        using var s = typeof(FuenteCampus).Assembly.GetManifestResourceStream("ProyectoFinal_VargasAnaCarolina.Fonts." + (face == "CampusBold" ? "DejaVuSans-Bold.ttf" : "DejaVuSans.ttf")) ?? throw new InvalidOperationException("Fuente no encontrada.");
        using var m = new MemoryStream();
        s.CopyTo(m);
        return m.ToArray();
    }
}

public class PdfAcademico
{
    public byte[] Documento(string titulo, IEnumerable<string> lineas)
    {
        using var document = new PdfDocument();
        document.Info.Title = titulo;
        document.Info.Author = "Sistema Matrícula Universitaria (SM)";
        XGraphics? gfx = null;
        double y = 0;
        var normal = new XFont("Campus", 10, XFontStyleEx.Regular);
        var bold = new XFont("Campus", 17, XFontStyleEx.Bold);
        void Page()
        {
            gfx?.Dispose();
            var page = document.AddPage();
            gfx = XGraphics.FromPdfPage(page);
            y = 55;
            gfx.DrawString(titulo, bold, XBrushes.DarkSlateBlue, new XRect(45, y, 500, 30), XStringFormats.TopLeft);
            y += 50;
        }

        Page();
        foreach (var line in lineas)
        {
            var words = line.Split(' ');
            string text = "";
            foreach (var word in words)
            {
                if (gfx!.MeasureString(text + word, normal).Width > 490)
                {
                    if (y > 760)
                        Page();
                    gfx.DrawString(text, normal, XBrushes.Black, new XRect(45, y, 500, 18), XStringFormats.TopLeft);
                    y += 18;
                    text = "";
                }

                text += word + " ";
            }

            if (y > 760)
                Page();
            gfx!.DrawString(text, normal, XBrushes.Black, new XRect(45, y, 500, 18), XStringFormats.TopLeft);
            y += 23;
        }

        gfx?.Dispose();
        using var stream = new MemoryStream();
        document.Save(stream, false);
        return stream.ToArray();
    }

    public byte[] Comprobante(Matricula m) => Documento("Comprobante de matrícula", new[] { "Número: " + m.Numero, "Estudiante: " + m.Estudiante?.Nombre, "Identificación: " + m.Estudiante?.Identificacion, "Carrera: " + m.CarreraHistorica?.Nombre, "Período: " + m.Periodo?.Codigo, "Estado: " + m.Estado, "Fecha UTC: " + m.Fecha.ToString("yyyy-MM-dd HH:mm"), "Cursos:" }.Concat(m.Detalles.Select(d => $"{d.Curso?.Codigo} - {d.Curso?.Nombre} | {d.Curso?.Creditos} créditos | {d.Estado}")).Concat(new[] { "Documento académico de demostración. No sustituye certificaciones oficiales." }));
}
