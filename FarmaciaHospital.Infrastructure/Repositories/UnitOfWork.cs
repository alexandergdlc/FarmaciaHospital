using FarmaciaHospital.Domain.Repositories;
using FarmaciaHospital.Infrastructure.Models;
using FarmaciaHospital.Infrastructure.Persistence;

namespace FarmaciaHospital.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly FarmaciaDbContext _context;

    private IGenericRepository<Producto>? _productos;
    private IGenericRepository<Paciente>? _pacientes;
    private IGenericRepository<Medico>? _medicos;
    private IGenericRepository<Lote>? _lotes;
    private IGenericRepository<Dispensaciones>? _dispensaciones;
    private IGenericRepository<DispensacionDetalle>? _dispensacionDetalles;

    public UnitOfWork(FarmaciaDbContext context)
    {
        _context = context;
    }

    public IGenericRepository<Producto> Productos => _productos ??= new GenericRepository<Producto>(_context);
    public IGenericRepository<Paciente> Pacientes => _pacientes ??= new GenericRepository<Paciente>(_context);
    public IGenericRepository<Medico> Medicos => _medicos ??= new GenericRepository<Medico>(_context);
    public IGenericRepository<Lote> Lotes => _lotes ??= new GenericRepository<Lote>(_context);
    public IGenericRepository<Dispensaciones> Dispensaciones => _dispensaciones ??= new GenericRepository<Dispensaciones>(_context);
    public IGenericRepository<DispensacionDetalle> DispensacionDetalles => _dispensacionDetalles ??= new GenericRepository<DispensacionDetalle>(_context);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
