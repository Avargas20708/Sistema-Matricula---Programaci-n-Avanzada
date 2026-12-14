using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal_VargasAnaCarolina.Services;

namespace ProyectoFinal_VargasAnaCarolina.Controllers;
[Authorize(Roles = "Administrador")]
public class ArchivoController(FirebaseCampus firebase) : Controller
{
    public async Task<IActionResult> Index()
    {
        var counts = new Dictionary<string, int>();
        try
        {
            foreach (var name in FirebaseCampus.Colecciones)
                counts[name] = (await firebase.LeerColeccion(name)).Count;
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "No se pudo consultar Firestore. Inicie los emuladores o revise los permisos del proyecto real.";
        }
        catch (InvalidOperationException)
        {
            ViewBag.Error = "Complete la configuración de Firebase.";
        }

        ViewBag.Ultima = firebase.UltimaSincronizacion;
        ViewBag.Emulador = firebase.Emulator;
        ViewBag.Pendiente = firebase.Error;
        return View(counts);
    }

    [HttpPost]
    public async Task<IActionResult> Sincronizar()
    {
        TempData[await firebase.Sincronizar() ? "Ok" : "Error"] = firebase.Error ?? "Firestore y Storage se sincronizaron correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Descargar(string coleccion)
    {
        if (!FirebaseCampus.Colecciones.Contains(coleccion))
            return NotFound();
        try
        {
            return File(await firebase.LeerArchivo(coleccion + "/respaldo.json"), "application/json", coleccion + ".json");
        }
        catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException)
        {
            TempData["Error"] = "El respaldo no está disponible en Firebase Storage. Sincronice y reintente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
