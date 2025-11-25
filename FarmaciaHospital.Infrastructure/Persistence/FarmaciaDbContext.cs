using System;
using System.Collections.Generic;
using FarmaciaHospital.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaHospital.Infrastructure.Persistence;

public partial class FarmaciaDbContext : DbContext
{
    public FarmaciaDbContext()
    {
    }

    public FarmaciaDbContext(DbContextOptions<FarmaciaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DispensacionDetalle> DispensacionDetalles { get; set; }

    public virtual DbSet<Dispensaciones> Dispensaciones { get; set; }

    public virtual DbSet<Lote> Lotes { get; set; }

    public virtual DbSet<Medico> Medicos { get; set; }

    public virtual DbSet<Paciente> Pacientes { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Intencionalmente vacío para que la configuración provenga de DI (Program.cs)
        // if (!optionsBuilder.IsConfigured) optionsBuilder.UseSqlServer("Name=DefaultConnection"); // opcional
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DispensacionDetalle>(entity =>
        {
            entity.HasKey(e => e.DetalleId).HasName("PK__Dispensa__6E19D6DA29F24037");

            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Indicaciones).HasMaxLength(300);
            entity.Property(e => e.ViaAdministracion).HasMaxLength(100);

            entity.HasOne(d => d.Dispensacion).WithMany(p => p.DispensacionDetalles)
                .HasForeignKey(d => d.DispensacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detalles_Dispensaciones");

            entity.HasOne(d => d.Producto).WithMany(p => p.DispensacionDetalles)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detalles_Productos");
        });

        modelBuilder.Entity<Dispensaciones>(entity =>
        {
            entity.HasKey(e => e.DispensacionId).HasName("PK__Dispensa__CC07BEE596EEFF40");

            entity.Property(e => e.FechaDispensacion).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Observaciones).HasMaxLength(500);
            // Relaciones de Medico y Paciente se infieren por las anotaciones en el modelo
        });

        modelBuilder.Entity<Lote>(entity =>
        {
            entity.HasKey(e => e.LoteId).HasName("PK__Lotes__E6EAE6981D888FEA");

            entity.HasIndex(e => new { e.ProductoId, e.NumeroLote }, "UX_Lotes_Producto_Numero").IsUnique();

            entity.Property(e => e.NumeroLote)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Producto).WithMany(p => p.Lotes)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Lotes_Productos");
        });

        modelBuilder.Entity<Medico>(entity =>
        {
            entity.HasKey(e => e.MedicoId).HasName("PK__Medicos__5953C2566AF9FA2C");

            entity.HasIndex(e => e.Colegiatura, "UQ__Medicos__40004C92D2DE9BC9").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<Paciente>(entity =>
        {
            entity.HasKey(e => e.PacienteId).HasName("PK__Paciente__9353C01F16F68A42");

            entity.HasIndex(e => e.NroHistoriaClinica, "IX_Pacientes_NroHistoria");
            entity.HasIndex(e => e.NroHistoriaClinica, "UQ__Paciente__D48ED138D6399C3B").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.ProductoId).HasName("PK__Producto__A430AEA3CBA0F70B");

            entity.HasIndex(e => e.NombreGenerico, "IX_Productos_NombreGenerico");
            entity.HasIndex(e => e.CodigoInterno, "UQ__Producto__28C9287569508CF2").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.RequiereReceta).HasDefaultValue(true);
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(10, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
