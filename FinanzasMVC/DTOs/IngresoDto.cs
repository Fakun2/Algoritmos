using System.ComponentModel.DataAnnotations;

namespace FinanzasMVC.DTOs;

public class IngresoDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La descripción es obligatoria")]
    [StringLength(120, ErrorMessage = "Máximo 120 caracteres")]
    public string Descripcion { get; set; } = string.Empty;

    [Range(0.01, 9999999, ErrorMessage = "El monto debe ser mayor que 0")]
    public decimal Monto { get; set; }

    [DataType(DataType.Date)]
    public DateTime Fecha { get; set; } = DateTime.Today;
}
