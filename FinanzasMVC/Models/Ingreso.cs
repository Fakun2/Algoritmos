using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanzasMVC.Models;

public class Ingreso
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La descripción es obligatoria")]
    [StringLength(120, ErrorMessage = "Máximo 120 caracteres")]
    public string Descripcion { get; set; } = string.Empty;

    [Range(0.01, 9999999, ErrorMessage = "El monto debe ser mayor que 0")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Monto { get; set; }

    [DataType(DataType.Date)]
    [Required(ErrorMessage = "La fecha es obligatoria")]
    public DateTime Fecha { get; set; } = DateTime.Today;
}
