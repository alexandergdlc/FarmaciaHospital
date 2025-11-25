using AutoMapper;
using FarmaciaHospital.Infrastructure.Models;
using FarmaciaHospital.Web.Models.Dto;

namespace FarmaciaHospital.Web.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Producto, ProductoDto>().ReverseMap();
        CreateMap<Paciente, PacienteDto>().ReverseMap();
        CreateMap<Medico, MedicoDto>().ReverseMap();

        // Dispensaciones <-> DispensacionDto
        CreateMap<Dispensaciones, DispensacionDto>()
            .ForMember(d => d.Detalles, opt => opt.MapFrom(s => s.DispensacionDetalles))
            .ForMember(d => d.NombrePaciente, opt => opt.MapFrom(s => s.Paciente.Nombres + " " + s.Paciente.Apellidos))
            .ForMember(d => d.NombreMedico, opt => opt.MapFrom(s => s.Medico.Nombres + " " + s.Medico.Apellidos))
            .ForMember(d => d.PacienteId, opt => opt.MapFrom(s => s.PacienteId))
            .ForMember(d => d.MedicoId, opt => opt.MapFrom(s => s.MedicoId))
            .ReverseMap()
            .ForMember(d => d.DispensacionDetalles, opt => opt.MapFrom(s => s.Detalles))
            .ForMember(d => d.PacienteId, opt => opt.MapFrom(s => s.PacienteId))
            .ForMember(d => d.MedicoId, opt => opt.MapFrom(s => s.MedicoId));

        // DispensacionDetalle <-> DispensacionDetalleDto
        CreateMap<DispensacionDetalle, DispensacionDetalleDto>().ReverseMap();
    }
}
