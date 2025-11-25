using FarmaciaHospital.Domain.Repositories;
using FarmaciaHospital.Infrastructure.Models;

namespace FarmaciaHospital.Infrastructure.Repositories;

public interface IUnitOfWork
{
    IGenericRepository<Producto> Productos { get; }
    IGenericRepository<Paciente> Pacientes { get; }
    IGenericRepository<Medico> Medicos { get; }
    IGenericRepository<Lote> Lotes { get; }
    IGenericRepository<Dispensaciones> Dispensaciones { get; }
    IGenericRepository<DispensacionDetalle> DispensacionDetalles { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
