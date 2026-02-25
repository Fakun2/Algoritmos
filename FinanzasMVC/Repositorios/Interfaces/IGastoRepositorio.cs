using FinanzasMVC.Models;

namespace FinanzasMVC.Repositorios.Interfaces;

public interface IGastoRepositorio : IRepositorioGenerico<Gasto>
{
    Task<List<Gasto>> ObtenerConCategoriaAsync();
}
