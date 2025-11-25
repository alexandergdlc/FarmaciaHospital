using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaHospital.Infrastructure.Models;

[Index("ProductoId", "NumeroLote", Name = "UX_Lotes_Producto_Numero", IsUnique = true)]
public partial class Lote
{
    [Key]
    public int LoteId { get; set; }

    public int ProductoId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string NumeroLote { get; set; } = null!;

    public DateOnly FechaVencimiento { get; set; }

    public int StockLote { get; set; }

    [ForeignKey("ProductoId")]
    [InverseProperty("Lotes")]
    public virtual Producto Producto { get; set; } = null!;
}
