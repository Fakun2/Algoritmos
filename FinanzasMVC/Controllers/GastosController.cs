using FinanzasMVC.DTOs;
using FinanzasMVC.Mappers;
using FinanzasMVC.Repositorios.Implementaciones;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FinanzasMVC.Controllers;

public class GastosController : Controller
{
    private readonly UnidadDeTrabajo _unidadDeTrabajo;

    public GastosController(UnidadDeTrabajo unidadDeTrabajo)
    {
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public async Task<IActionResult> Index()
    {
        var lista = await _unidadDeTrabajo.Gastos.ObtenerConCategoriaAsync();
        return View(lista.Select(g => g.ADto()).ToList());
    }

    public async Task<IActionResult> Create()
    {
        await CargarCategorias();
        return View(new GastoDto { Fecha = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GastoDto dto)
    {
        if (!ModelState.IsValid)
        {
            await CargarCategorias(dto.CategoriaId);
            return View(dto);
        }

        await _unidadDeTrabajo.Gastos.AgregarAsync(dto.AEntidad());
        await _unidadDeTrabajo.GuardarAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var gasto = await _unidadDeTrabajo.Gastos.ObtenerPorIdAsync(id);
        if (gasto is null) return NotFound();

        var dto = gasto.ADto();
        await CargarCategorias(dto.CategoriaId);
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GastoDto dto)
    {
        if (id != dto.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            await CargarCategorias(dto.CategoriaId);
            return View(dto);
        }

        _unidadDeTrabajo.Gastos.Actualizar(dto.AEntidad());
        await _unidadDeTrabajo.GuardarAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var gasto = await _unidadDeTrabajo.Gastos.ObtenerConCategoriaAsync();
        var entidad = gasto.FirstOrDefault(g => g.Id == id);
        if (entidad is null) return NotFound();

        return View(entidad.ADto());
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var entidad = await _unidadDeTrabajo.Gastos.ObtenerPorIdAsync(id);
        if (entidad is null) return NotFound();

        _unidadDeTrabajo.Gastos.Eliminar(entidad);
        await _unidadDeTrabajo.GuardarAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCategorias(int? seleccionada = null)
    {
        var categorias = await _unidadDeTrabajo.Categorias.ObtenerTodosAsync();
        ViewBag.Categorias = new SelectList(categorias, "Id", "Nombre", seleccionada);
    }
}
