using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaHospital.Infrastructure.Models;

[Index("Colegiatura", Name = "UQ__Medicos__40004C92D2DE9BC9", IsUnique = true)]
public partial class Medico
{
    [Key]
    public int MedicoId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Colegiatura { get; set; } = null!;

    [StringLength(100)]
    public string Nombres { get; set; } = null!;

    [StringLength(100)]
    public string Apellidos { get; set; } = null!;

    [StringLength(80)]
    public string? Especialidad { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("Medico")]
    public virtual ICollection<Dispensaciones> Dispensaciones { get; set; } = new List<Dispensaciones>();
}
