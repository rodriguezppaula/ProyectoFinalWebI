using Microsoft.EntityFrameworkCore;
using NuGet.DependencyResolver;
using System;
using System.Collections.Generic;

namespace ProyectoFinal.Models;

public partial class ProyectDBContext : DbContext
{
    public ProyectDBContext()
    {
    }

    public ProyectDBContext(DbContextOptions<ProyectDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Factura> Facturas { get; set; }

    public virtual DbSet<MedioPago> MedioPagos { get; set; }

    public virtual DbSet<Pasajero> Pasajeros { get; set; }

    public virtual DbSet<Tiquete> Tiquetes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=ProyectDB;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Factura>(entity =>
        {
            entity.HasKey(e => e.IdFactura);

            entity.ToTable("Factura");

            entity.Property(e => e.IdFactura).HasColumnName("id_factura");
            entity.Property(e => e.IdPasajero).HasColumnName("id_pasajero");
            entity.Property(e => e.IdMedioPago).HasColumnName("id_medio_pago");

            entity.HasOne(d => d.Pasajero)
                .WithMany(p => p.Facturas)
                .HasForeignKey(d => d.IdPasajero);

            entity.HasOne(d => d.MedioPago)
                .WithMany(mp => mp.Facturas)
                .HasForeignKey(d => d.IdMedioPago);
        });


        modelBuilder.Entity<MedioPago>(entity =>
        {
            entity.HasKey(e => e.IdMedioPago);

            entity.ToTable("Medio_pago");

            entity.Property(e => e.IdMedioPago)
                .ValueGeneratedNever()
                .HasColumnName("id_medio_pago");
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .HasColumnName("tipo");
        });

        modelBuilder.Entity<Pasajero>(entity =>
        {
            entity.HasKey(e => e.IdPasajero);

            entity.ToTable("Pasajero");

            entity.Property(e => e.IdPasajero)
                .ValueGeneratedNever()
                .HasColumnName("id_pasajero");
            entity.Property(e => e.Apellido)
                .HasMaxLength(50)
                .HasColumnName("apellido");
            entity.Property(e => e.Celular)
                .HasMaxLength(50)
                .HasColumnName("celular");
            entity.Property(e => e.Correo)
                .HasMaxLength(50)
                .HasColumnName("correo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tiquete>(entity =>
        {
            entity.HasKey(e => e.IdTiquete);

            entity.ToTable("Tiquete");

            entity.Property(e => e.IdTiquete)
                .ValueGeneratedNever()
                .HasColumnName("id_tiquete");

            entity.Property(e => e.Costo).HasColumnName("costo");

            entity.Property(e => e.Destino)
                .HasMaxLength(100)
                .HasColumnName("destino");

            entity.Property(e => e.HoraSalida)
                .HasMaxLength(50)
                .HasColumnName("hora_salida");

            entity.Property(e => e.IdFactura).HasColumnName("id_factura");

            entity.Property(e => e.IdPasajero).HasColumnName("id_pasajero");

            entity.Property(e => e.Origen)
                .HasMaxLength(100)
                .HasColumnName("origen");

            // RELACIÓN CORRECTA
            entity.HasOne(d => d.Pasajero)
                .WithMany(p => p.Tiquetes)
                .HasForeignKey(d => d.IdPasajero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tiquete_Pasajero");
        });


        OnModelCreatingPartial(modelBuilder);


    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

}
