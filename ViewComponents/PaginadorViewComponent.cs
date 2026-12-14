using Microsoft.AspNetCore.Mvc;
using ProyectoFinal_VargasAnaCarolina.ViewModels;

namespace ProyectoFinal_VargasAnaCarolina.ViewComponents;
public class PaginadorViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(PaginaVm pagina) => View(pagina);
}
