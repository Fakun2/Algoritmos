using FinanzasMVC.Data;
using FinanzasMVC.Models;
using FinanzasMVC.Repositorios.Interfaces;

namespace FinanzasMVC.Repositorios.Implementaciones;

public class CategoriaRepositorio : RepositorioGenerico<Categoria>, ICategoriaRepositorio
{
    public CategoriaRepositorio(FinanzasContexto contexto) : base(contexto)
    {
    }
}
