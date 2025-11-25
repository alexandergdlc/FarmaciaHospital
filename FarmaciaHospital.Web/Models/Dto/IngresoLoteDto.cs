using System.ComponentModel.DataAnnotations;

namespace FarmaciaHospital.Web.Models.Dto;

public class IngresoLoteDto
{
    [Required]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Número de Lote")]
    public string NumeroLote { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de Vencimiento")]
    public DateOnly FechaVencimiento { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Ingrese una cantidad válida")]
    [Display(Name = "Cantidad Ingresada")]
    public int CantidadIngresada { get; set; }
}