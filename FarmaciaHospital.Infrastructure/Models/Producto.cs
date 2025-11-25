using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaHospital.Infrastructure.Models;

[Index("NombreGenerico", Name = "IX_Productos_NombreGenerico")]
[Index("CodigoInterno", Name = "UQ__Producto__28C9287569508CF2", IsUnique = true)]
public partial class Producto
{
    [Key]
    public int ProductoId { get; set; }

    [StringLength(30)]
    public string CodigoInterno { get; set; } = null!;

    [StringLength(200)]
    public string NombreGenerico { get; set; } = null!;

    [StringLength(200)]
    public string? NombreComercial { get; set; }

    [StringLength(100)]
    public string? FormaFarmaceutica { get; set; }

    [StringLength(100)]
    public string? Concentracion { get; set; }

    public int Stock { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal PrecioUnitario { get; set; }

    public bool RequiereReceta { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("Producto")]
    public virtual ICollection<DispensacionDetalle> DispensacionDetalles { get; set; } = new List<DispensacionDetalle>();

    [InverseProperty("Producto")]
    public virtual ICollection<Lote> Lotes { get; set; } = new List<Lote>();
}
