using System.Diagnostics;
using FinanzasMVC.Models;
using FinanzasMVC.Repositorios.Implementaciones;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasMVC.Controllers;

public class InicioController : Controller
{
    private readonly UnidadDeTrabajo _unidadDeTrabajo;

    public InicioController(UnidadDeTrabajo unidadDeTrabajo)
    {
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public async Task<IActionResult> Index()
    {
        var ingresos = await _unidadDeTrabajo.Ingresos.ObtenerTodosAsync();
        var gastos = await _unidadDeTrabajo.Gastos.ObtenerTodosAsync();

        ViewBag.TotalIngresos = ingresos.Sum(i => i.Monto);
        ViewBag.TotalGastos = gastos.Sum(g => g.Monto);
        ViewBag.Balance = ViewBag.TotalIngresos - ViewBag.TotalGastos;

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
