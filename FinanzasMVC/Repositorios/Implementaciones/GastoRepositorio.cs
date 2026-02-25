using FinanzasMVC.Data;
using FinanzasMVC.Models;
using FinanzasMVC.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FinanzasMVC.Repositorios.Implementaciones;

public class GastoRepositorio : RepositorioGenerico<Gasto>, IGastoRepositorio
{
    public GastoRepositorio(FinanzasContexto contexto) : base(contexto)
    {
    }

    public async Task<List<Gasto>> ObtenerConCategoriaAsync()
    {
        return await _contexto.Gastos
            .Include(g => g.Categoria)
            .OrderByDescending(g => g.Fecha)
            .ToListAsync();
    }
}
