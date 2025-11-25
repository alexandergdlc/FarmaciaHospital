using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaHospital.Infrastructure.Models;

public partial class Dispensaciones
{
    [Key]
    public int DispensacionId { get; set; }

    public int PacienteId { get; set; }

    public int MedicoId { get; set; }

    public DateTime FechaDispensacion { get; set; }

    [StringLength(500)]
    public string? Observaciones { get; set; }

    [InverseProperty("Dispensacion")]
    public virtual ICollection<DispensacionDetalle> DispensacionDetalles { get; set; } = new List<DispensacionDetalle>();

    [ForeignKey("MedicoId")]
    [InverseProperty("Dispensaciones")]
    public virtual Medico Medico { get; set; } = null!;

    [ForeignKey("PacienteId")]
    [InverseProperty("Dispensaciones")]
    public virtual Paciente Paciente { get; set; } = null!;
}
