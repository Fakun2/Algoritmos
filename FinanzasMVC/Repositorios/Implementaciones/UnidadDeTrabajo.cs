using FinanzasMVC.Data;
using FinanzasMVC.Repositorios.Interfaces;

namespace FinanzasMVC.Repositorios.Implementaciones;

public class UnidadDeTrabajo
{
    private readonly FinanzasContexto _contexto;

    public UnidadDeTrabajo(
        FinanzasContexto contexto,
        IGastoRepositorio gastoRepositorio,
        IIngresoRepositorio ingresoRepositorio,
        ICategoriaRepositorio categoriaRepositorio)
    {
        _contexto = contexto;
        Gastos = gastoRepositorio;
        Ingresos = ingresoRepositorio;
        Categorias = categoriaRepositorio;
    }

    public IGastoRepositorio Gastos { get; }
    public IIngresoRepositorio Ingresos { get; }
    public ICategoriaRepositorio Categorias { get; }

    public async Task<int> GuardarAsync() => await _contexto.SaveChangesAsync();
}
