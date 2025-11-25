using System.ComponentModel.DataAnnotations;

namespace FarmaciaHospital.Web.Models.Dto;

public class DispensacionDetalleDto
{
    [Required]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Cantidad debe ser mayor a 0")]
    [Display(Name = "Cantidad Entregada")]
    public int CantidadEntregada { get; set; }

    [Required]
    [Range(0.0, double.MaxValue)]
    [Display(Name = "Precio Unitario")]
    public decimal PrecioUnitario { get; set; }

    public string? Indicaciones { get; set; }

    public string? ViaAdministracion { get; set; }
}