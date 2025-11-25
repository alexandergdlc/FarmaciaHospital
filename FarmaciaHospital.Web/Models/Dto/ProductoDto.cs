using System.ComponentModel.DataAnnotations;

namespace FarmaciaHospital.Web.Models.Dto;

public class ProductoDto
{
    public int ProductoId { get; set; }

    [Required, StringLength(30)]
    [Display(Name = "Código Interno")]
    public string CodigoInterno { get; set; } = string.Empty;

    [Required, StringLength(200)]
    [Display(Name = "Nombre Genérico")]
    public string NombreGenerico { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Nombre Comercial")]
    public string? NombreComercial { get; set; }

    [StringLength(100)]
    [Display(Name = "Forma Farmacéutica")]
    public string? FormaFarmaceutica { get; set; }

    [StringLength(100)]
    [Display(Name = "Concentración")]
    public string? Concentracion { get; set; }

    [Display(Name = "Stock")]
    public int Stock { get; set; }

    [Range(0.0, double.MaxValue)]
    [Display(Name = "Precio Unitario")]
    public decimal PrecioUnitario { get; set; }

    [Display(Name = "Requiere Receta")]
    public bool RequiereReceta { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;
}
