using FinanzasMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanzasMVC.Data;

public static class InicializadorDatos
{
    public static async Task InicializarAsync(FinanzasContexto contexto)
    {
        await contexto.Database.MigrateAsync();

        if (!await contexto.Categorias.AnyAsync())
        {
            var categorias = new List<Categoria>
            {
                new() { Nombre = "Alimentación" },
                new() { Nombre = "Transporte" },
                new() { Nombre = "Servicios" }
            };

            contexto.Categorias.AddRange(categorias);
            await contexto.SaveChangesAsync();
        }

        if (!await contexto.Ingresos.AnyAsync())
        {
            contexto.Ingresos.Add(new Ingreso
            {
                Descripcion = "Sueldo",
                Monto = 500000,
                Fecha = DateTime.Today
            });
        }

        if (!await contexto.Gastos.AnyAsync())
        {
            var categoria = await contexto.Categorias.FirstAsync();
            contexto.Gastos.Add(new Gasto
            {
                Descripcion = "Supermercado",
                Monto = 35000,
                Fecha = DateTime.Today,
                CategoriaId = categoria.Id
            });
        }

        await contexto.SaveChangesAsync();
    }
}
