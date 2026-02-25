using FinanzasMVC.DTOs;
using FinanzasMVC.Mappers;
using FinanzasMVC.Repositorios.Implementaciones;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasMVC.Controllers;

public class IngresosController : Controller
{
    private readonly UnidadDeTrabajo _unidadDeTrabajo;

    public IngresosController(UnidadDeTrabajo unidadDeTrabajo)
    {
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public async Task<IActionResult> Index()
    {
        var lista = await _unidadDeTrabajo.Ingresos.ObtenerTodosAsync();
        return View(lista.Select(i => i.ADto()).OrderByDescending(i => i.Fecha));
    }

    public IActionResult Create() => View(new IngresoDto { Fecha = DateTime.Today });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IngresoDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        await _unidadDeTrabajo.Ingresos.AgregarAsync(dto.AEntidad());
        await _unidadDeTrabajo.GuardarAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var ingreso = await _unidadDeTrabajo.Ingresos.ObtenerPorIdAsync(id);
        if (ingreso is null) return NotFound();

        return View(ingreso.ADto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, IngresoDto dto)
    {
        if (id != dto.Id) return BadRequest();
        if (!ModelState.IsValid) return View(dto);

        _unidadDeTrabajo.Ingresos.Actualizar(dto.AEntidad());
        await _unidadDeTrabajo.GuardarAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var ingreso = await _unidadDeTrabajo.Ingresos.ObtenerPorIdAsync(id);
        if (ingreso is null) return NotFound();

        return View(ingreso.ADto());
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var entidad = await _unidadDeTrabajo.Ingresos.ObtenerPorIdAsync(id);
        if (entidad is null) return NotFound();

        _unidadDeTrabajo.Ingresos.Eliminar(entidad);
        await _unidadDeTrabajo.GuardarAsync();
        return RedirectToAction(nameof(Index));
    }
}
