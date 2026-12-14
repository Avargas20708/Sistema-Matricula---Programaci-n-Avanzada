using Microsoft.AspNetCore.Mvc;
using ProyectoFinal_VargasAnaCarolina.ViewModels;

namespace ProyectoFinal_VargasAnaCarolina.ViewComponents;
public class EstadoCupoViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(int total, int ocupados) => View(new CupoVm(total, ocupados));
}
