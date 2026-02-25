using FinanzasMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanzasMVC.Data;

public class FinanzasContexto : DbContext
{
    public FinanzasContexto(DbContextOptions<FinanzasContexto> options) : base(options)
    {
    }

    public DbSet<Gasto> Gastos => Set<Gasto>();
    public DbSet<Ingreso> Ingresos => Set<Ingreso>();
    public DbSet<Categoria> Categorias => Set<Categoria>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Categoria>()
            .HasIndex(c => c.Nombre)
            .IsUnique();

        modelBuilder.Entity<Gasto>()
            .HasOne(g => g.Categoria)
            .WithMany(c => c.Gastos)
            .HasForeignKey(g => g.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
