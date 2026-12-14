using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Google.Apis.Auth.OAuth2;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_VargasAnaCarolina.Data;

namespace ProyectoFinal_VargasAnaCarolina.Services;
public class FirebaseCampus(IConfiguration cfg, IServiceScopeFactory scopes, ILogger<FirebaseCampus> log)
{
    public static readonly string[] Colecciones = ["carreras", "cursos", "docentes", "estudiantes", "periodos", "grupos", "matriculas", "detallesMatricula"];
    private readonly HttpClient client = new()
    {
        Timeout = TimeSpan.FromSeconds(20)
    };
    private readonly SemaphoreSlim gate = new(1, 1);
    private string? hash;
    private GoogleCredential? credential;
    public DateTime? UltimaSincronizacion { get; private set; }
    public string? Error { get; private set; }
    public bool Enabled => cfg.GetValue<bool>("Firebase:Enabled");
    public bool Emulator => cfg.GetValue<bool>("Firebase:Emulator");
    private string Project => cfg["Firebase:ProjectId"] ?? "";
    private string Bucket => cfg["Firebase:Bucket"] ?? "";
    private string Firestore => (Emulator ? cfg["Firebase:FirestoreUrl"] : "https://firestore.googleapis.com")!.TrimEnd('/');
    private string Storage => (Emulator ? cfg["Firebase:StorageUrl"] : "https://storage.googleapis.com")!.TrimEnd('/');
    private string Documents => $"projects/{Project}/databases/(default)/documents";

    private async Task<HttpResponseMessage> Send(HttpMethod method, string url, HttpContent? content = null, CancellationToken ct = default)
    {
        if (!Enabled || string.IsNullOrWhiteSpace(Project) || string.IsNullOrWhiteSpace(Bucket))
            throw new InvalidOperationException("Configure el proyecto y bucket de Firebase.");
        using var req = new HttpRequestMessage(method, url)
        {
            Content = content
        };
        string token = "owner";
        if (!Emulator)
        {
            credential ??= (await GoogleCredential.GetApplicationDefaultAsync(ct)).CreateScoped("https://www.googleapis.com/auth/cloud-platform");
            token = await credential.UnderlyingCredential.GetAccessTokenForRequestAsync(cancellationToken: ct);
        }

        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        HttpResponseMessage result;
        try
        {
            result = await client.SendAsync(req, ct);
        }
        catch (OperationCanceledException ex) when (!ct.IsCancellationRequested)
        {
            throw new HttpRequestException("La solicitud a Firebase superó el tiempo de espera.", ex);
        }

        if (!result.IsSuccessStatusCode)
        {
            result.Dispose();
            throw new HttpRequestException("Firebase no completó la operación. Revise conexión, permisos y configuración.");
        }

        return result;
    }

    public async Task GuardarArchivo(string name, byte[] bytes, string type, CancellationToken ct = default)
    {
        using var content = new ByteArrayContent(bytes);
        content.Headers.ContentType = new(type);
        using var result = await Send(HttpMethod.Post, $"{Storage}/upload/storage/v1/b/{Bucket}/o?uploadType=media&name={Uri.EscapeDataString(name)}", content, ct);
    }

    public async Task<byte[]> LeerArchivo(string name, CancellationToken ct = default)
    {
        using var result = await Send(HttpMethod.Get, $"{Storage}/storage/v1/b/{Bucket}/o/{Uri.EscapeDataString(name)}?alt=media", ct: ct);
        return await result.Content.ReadAsByteArrayAsync(ct);
    }

    public async Task<List<JsonElement>> LeerColeccion(string collection, CancellationToken ct = default)
    {
        if (!Colecciones.Contains(collection))
            throw new ArgumentException("Colección no válida.");
        var list = new List<JsonElement>();
        string? token = null;
        do
        {
            using var result = await Send(HttpMethod.Get, $"{Firestore}/v1/{Documents}/{collection}?pageSize=1000" + (token == null ? "" : "&pageToken=" + Uri.EscapeDataString(token)), ct: ct);
            using var data = JsonDocument.Parse(await result.Content.ReadAsStringAsync(ct));
            if (data.RootElement.TryGetProperty("documents", out var docs))
                list.AddRange(docs.EnumerateArray().Select(x => x.Clone()));
            token = data.RootElement.TryGetProperty("nextPageToken", out var next) ? next.GetString() : null;
        }
        while (!string.IsNullOrEmpty(token));
        return list;
    }

    private static object Valor(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.Number => e.TryGetInt64(out var i) ? new
        {
            integerValue = i.ToString()
        }

        : (object)new
        {
            doubleValue = e.GetDouble()
        },
        JsonValueKind.True => new
        {
            booleanValue = true
        },
        JsonValueKind.False => new
        {
            booleanValue = false
        },
        JsonValueKind.Null => new
        {
            nullValue = "NULL_VALUE"
        },
        JsonValueKind.Object => new
        {
            mapValue = new
            {
                fields = e.EnumerateObject().ToDictionary(x => x.Name, x => Valor(x.Value))
            }
        },
        JsonValueKind.Array => new
        {
            arrayValue = new
            {
                values = e.EnumerateArray().Select(Valor).ToArray()
            }
        },
        _ => new
        {
            stringValue = e.GetString() ?? ""
        }
    };
    public async Task<bool> Sincronizar(CancellationToken ct = default)
    {
        await gate.WaitAsync(ct);
        try
        {
            using var scope = scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<CampusContext>();
            var data = new Dictionary<string, object>
            {
                ["carreras"] = await db.Carreras.AsNoTracking().OrderBy(x => x.Id).Select(x => new { x.Id, x.Codigo, x.Nombre, x.Descripcion, x.DuracionAnios, x.Activa }).ToListAsync(ct),
                ["cursos"] = await db.Cursos.AsNoTracking().OrderBy(x => x.Id).Select(x => new { x.Id, x.Codigo, x.Nombre, x.Creditos, x.CarreraId, x.Activo }).ToListAsync(ct),
                ["docentes"] = await db.Docentes.AsNoTracking().OrderBy(x => x.Id).Select(x => new { x.Id, x.Identificacion, x.Nombre, x.Correo, x.Telefono, x.Activo }).ToListAsync(ct),
                ["estudiantes"] = await db.Estudiantes.AsNoTracking().OrderBy(x => x.Id).Select(x => new { x.Id, x.Identificacion, x.Nombre, x.CarreraId, x.Activo }).ToListAsync(ct),
                ["periodos"] = await db.Periodos.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct),
                ["grupos"] = await db.Grupos.AsNoTracking().OrderBy(x => x.Id).Select(x => new { x.Id, x.Codigo, x.CursoId, x.DocenteId, x.PeriodoId, x.Cupo, x.Dia, x.InicioMinutos, x.FinMinutos, x.Activo }).ToListAsync(ct),
                ["matriculas"] = await db.Matriculas.AsNoTracking().OrderBy(x => x.Id).Select(x => new { x.Id, x.Numero, x.EstudianteId, x.PeriodoId, x.CarreraHistoricaId, x.Fecha, x.Estado }).ToListAsync(ct),
                ["detallesMatricula"] = await db.DetallesMatricula.AsNoTracking().OrderBy(x => x.Id).Select(x => new { x.Id, x.MatriculaId, x.GrupoId, x.CursoId, x.Estado }).ToListAsync(ct)
            };
            string serialized = JsonSerializer.Serialize(data);
            string current = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(serialized)));
            if (current == hash)
            {
                Error = null;
                return true;
            }

            var writes = new List<object>();
            foreach (var pair in data)
            {
                var rows = JsonSerializer.SerializeToElement(pair.Value);
                var existing = await LeerColeccion(pair.Key, ct);
                var expected = new HashSet<string>();
                foreach (var item in rows.EnumerateArray())
                {
                    string name = Documents + "/" + pair.Key + "/" + item.GetProperty("Id").GetInt32();
                    expected.Add(name);
                    writes.Add(new { update = new { name, fields = item.EnumerateObject().ToDictionary(x => x.Name, x => Valor(x.Value)) } });
                }

                foreach (var old in existing)
                {
                    var name = old.GetProperty("name").GetString()!;
                    if (!expected.Contains(name))
                        writes.Add(new { delete = name });
                }
            }

            foreach (var chunk in writes.Chunk(400))
            {
                using var content = JsonContent.Create(new { writes = chunk });
                using var result = await Send(HttpMethod.Post, $"{Firestore}/v1/{Documents}:commit", content, ct);
            }

            foreach (var pair in data)
                await GuardarArchivo(pair.Key + "/respaldo.json", JsonSerializer.SerializeToUtf8Bytes(pair.Value), "application/json", ct);
            hash = current;
            UltimaSincronizacion = DateTime.UtcNow;
            Error = null;
            return true;
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            Error = "Sincronización pendiente. Verifique los emuladores o la configuración de Firebase.";
            log.LogWarning(ex, "No se completó la sincronización Firebase.");
            return false;
        }
        finally
        {
            gate.Release();
        }
    }
}

public class FirebaseSincronizador(FirebaseCampus firebase) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        while (!stop.IsCancellationRequested)
        {
            try
            {
                if (firebase.Enabled)
                    await firebase.Sincronizar(stop);
                await Task.Delay(TimeSpan.FromSeconds(4), stop);
            }
            catch (OperationCanceledException)when (stop.IsCancellationRequested)
            {
                break;
            }
        }
    }
}
