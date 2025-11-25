using System.ComponentModel.DataAnnotations;

namespace FarmaciaHospital.Web.Models.Dto;

public class PacienteDto
{
    public int PacienteId { get; set; }

    [Required, StringLength(20)]
    [Display(Name = "N° Historia Clínica")]
    public string NroHistoriaClinica { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Apellidos { get; set; } = string.Empty;

    [StringLength(50)]
    [Display(Name = "Tipo de Seguro")]
    public string? TipoSeguro { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;
}