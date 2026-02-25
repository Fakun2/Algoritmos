using FinanzasMVC.Data;
using FinanzasMVC.Models;
using FinanzasMVC.Repositorios.Interfaces;

namespace FinanzasMVC.Repositorios.Implementaciones;

public class IngresoRepositorio : RepositorioGenerico<Ingreso>, IIngresoRepositorio
{
    public IngresoRepositorio(FinanzasContexto contexto) : base(contexto)
    {
    }
}
