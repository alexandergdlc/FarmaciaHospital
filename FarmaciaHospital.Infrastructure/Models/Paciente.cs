using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaHospital.Infrastructure.Models;

[Index("NroHistoriaClinica", Name = "IX_Pacientes_NroHistoria")]
[Index("NroHistoriaClinica", Name = "UQ__Paciente__D48ED138D6399C3B", IsUnique = true)]
public partial class Paciente
{
    [Key]
    public int PacienteId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string NroHistoriaClinica { get; set; } = null!;

    [StringLength(100)]
    public string Nombres { get; set; } = null!;

    [StringLength(100)]
    public string Apellidos { get; set; } = null!;

    [StringLength(50)]
    public string? TipoSeguro { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("Paciente")]
    public virtual ICollection<Dispensaciones> Dispensaciones { get; set; } = new List<Dispensaciones>();
}
