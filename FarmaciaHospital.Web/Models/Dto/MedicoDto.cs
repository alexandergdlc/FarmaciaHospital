using System.ComponentModel.DataAnnotations;

namespace FarmaciaHospital.Web.Models.Dto;

public class MedicoDto
{
    public int MedicoId { get; set; }

    [Required, StringLength(20)]
    public string Colegiatura { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Apellidos { get; set; } = string.Empty;

    [StringLength(80)]
    public string? Especialidad { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;
}