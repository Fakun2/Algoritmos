using System.ComponentModel.DataAnnotations;

namespace FinanzasMVC.Models;

public class Categoria
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    public ICollection<Gasto> Gastos { get; set; } = new List<Gasto>();
}
