using System.ComponentModel.DataAnnotations;

namespace TiendaApp.Models;

public class Producto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Range(0.01, 10000, ErrorMessage = "El precio debe ser mayor a cero")]
    public decimal Precio { get; set; } // ODS 8: Uso de decimal para precisión financiera

    [Range(0, 100000, ErrorMessage = "El stock no puede ser negativo")]
    public int Stock { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de Vencimiento")]
    public DateTime FechaVencimiento { get; set; } = DateTime.Today;
}