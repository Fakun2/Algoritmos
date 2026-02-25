using System.ComponentModel.DataAnnotations;

namespace FinanzasMVC.DTOs;

public class CategoriaDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
    public string Nombre { get; set; } = string.Empty;
}
