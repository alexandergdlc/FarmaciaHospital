using System.ComponentModel.DataAnnotations;

namespace FarmaciaHospital.Web.Models.Dto;

public class DispensacionDto
{
    public int DispensacionId { get; set; }

    [Required]
    [Display(Name = "Paciente")]
    public int PacienteId { get; set; }

    [Required]
    [Display(Name = "Médico")]
    public int MedicoId { get; set; }

    [Display(Name = "Fecha")]
    public DateTime FechaDispensacion { get; set; } = DateTime.UtcNow;

    public string? Observaciones { get; set; }

    // Nuevos campos para mostrar en la lista
    public string? NombrePaciente { get; set; }
    public string? NombreMedico { get; set; }

    [MinLength(1, ErrorMessage = "Debe agregar al menos un detalle")]
    public List<DispensacionDetalleDto> Detalles { get; set; } = new();
}
