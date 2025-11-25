using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaHospital.Infrastructure.Models;

public partial class DispensacionDetalle
{
    [Key]
    public int DetalleId { get; set; }

    public int DispensacionId { get; set; }

    public int ProductoId { get; set; }

    public int CantidadEntregada { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal PrecioUnitario { get; set; }

    [StringLength(300)]
    public string? Indicaciones { get; set; }

    [StringLength(100)]
    public string? ViaAdministracion { get; set; }

    [ForeignKey("DispensacionId")]
    [InverseProperty("DispensacionDetalles")]
    public virtual Dispensaciones Dispensacion { get; set; } = null!;
    [ForeignKey("ProductoId")]
    public virtual Producto Producto { get; set; } = null!;
}
