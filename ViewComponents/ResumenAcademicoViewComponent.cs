using Microsoft.AspNetCore.Mvc;
using ProyectoFinal_VargasAnaCarolina.ViewModels;

namespace ProyectoFinal_VargasAnaCarolina.ViewComponents;
public class ResumenAcademicoViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(int cursos, int creditos, string mensaje) => View(new ResumenVm(cursos, creditos, mensaje));
}
