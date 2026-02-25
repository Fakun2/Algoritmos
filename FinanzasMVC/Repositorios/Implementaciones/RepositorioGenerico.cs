using FinanzasMVC.Data;
using FinanzasMVC.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FinanzasMVC.Repositorios.Implementaciones;

public class RepositorioGenerico<T> : IRepositorioGenerico<T> where T : class
{
    protected readonly FinanzasContexto _contexto;
    protected readonly DbSet<T> _dbSet;

    public RepositorioGenerico(FinanzasContexto contexto)
    {
        _contexto = contexto;
        _dbSet = contexto.Set<T>();
    }

    public async Task<List<T>> ObtenerTodosAsync() => await _dbSet.ToListAsync();

    public async Task<T?> ObtenerPorIdAsync(int id) => await _dbSet.FindAsync(id);

    public async Task AgregarAsync(T entidad) => await _dbSet.AddAsync(entidad);

    public void Actualizar(T entidad) => _dbSet.Update(entidad);

    public void Eliminar(T entidad) => _dbSet.Remove(entidad);
}
