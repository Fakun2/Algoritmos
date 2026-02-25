using FinanzasMVC.DTOs;
using FinanzasMVC.Mappers;
using FinanzasMVC.Repositorios.Implementaciones;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasMVC.Controllers;

public class CategoriasController : Controller
{
    private readonly UnidadDeTrabajo _unidadDeTrabajo;

    public CategoriasController(UnidadDeTrabajo unidadDeTrabajo)
    {
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public async Task<IActionResult> Index()
    {
        var lista = await _unidadDeTrabajo.Categorias.ObtenerTodosAsync();
        return View(lista.Select(c => c.ADto()));
    }

    public IActionResult Create() => View(new CategoriaDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoriaDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        await _unidadDeTrabajo.Categorias.AgregarAsync(dto.AEntidad());
        await _unidadDeTrabajo.GuardarAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var categoria = await _unidadDeTrabajo.Categorias.ObtenerPorIdAsync(id);
        if (categoria is null) return NotFound();

        return View(categoria.ADto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoriaDto dto)
    {
        if (id != dto.Id) return BadRequest();
        if (!ModelState.IsValid) return View(dto);

        _unidadDeTrabajo.Categorias.Actualizar(dto.AEntidad());
        await _unidadDeTrabajo.GuardarAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var categoria = await _unidadDeTrabajo.Categorias.ObtenerPorIdAsync(id);
        if (categoria is null) return NotFound();

        return View(categoria.ADto());
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var entidad = await _unidadDeTrabajo.Categorias.ObtenerPorIdAsync(id);
        if (entidad is null) return NotFound();

        _unidadDeTrabajo.Categorias.Eliminar(entidad);
        await _unidadDeTrabajo.GuardarAsync();
        return RedirectToAction(nameof(Index));
    }
}
