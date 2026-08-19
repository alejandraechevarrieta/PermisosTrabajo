using Microsoft.EntityFrameworkCore;
using PermisosTrabajo.Models;

namespace PermisosTrabajo.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Tarea> Tareas { get; set; }
    public DbSet<PermisoTrabajo> PermisosTrabajo { get; set; }
    public DbSet<PermisosTrabajoEstado> PermisosTrabajoEstados { get; set; }
    public DbSet<Obra> Obras { get; set; }
    public DbSet<Sector> Sectores { get; set; }
    public DbSet<Contratista> Contratistas { get; set; }
    public DbSet<LugarTrabajo> LugaresTrabajo { get; set; }
    public DbSet<Riesgo> Riesgos { get; set; }
    public DbSet<Supervisor> Supervisores { get; set; }
    public DbSet<PermisoESOCategorias> PermisoESOCategorias { get; set; }
    public DbSet<PermisoESOItem> PermisoESOItems { get; set; }
    public DbSet<GralTipoTrabajo> GralTipoTrabajo { get; set; }
    public DbSet<GralEquipoEstado> GralEquipoEstado { get; set; }
    public DbSet<GralEquipoCondicionEntrega> GralEquipoCondicionEntrega { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Tablas generales (catálogos) con prefijo "Gral"
        modelBuilder.Entity<Obra>().ToTable("GralObra");
        modelBuilder.Entity<Sector>().ToTable("GralSector");
        modelBuilder.Entity<Contratista>().ToTable("GralContratista");
        modelBuilder.Entity<LugarTrabajo>().ToTable("GralLugarTrabajo");
        modelBuilder.Entity<Riesgo>().ToTable("GralRiesgo");
        modelBuilder.Entity<Supervisor>().ToTable("GralSupervisor");

        // Tablas del Anexo ESO del Permiso de Trabajo
        modelBuilder.Entity<PermisoESOCategorias>().ToTable("PermisoESOCategorias");
        modelBuilder.Entity<PermisoESOItem>().ToTable("PermisoESOItems");
    }

    public async Task SeedDataAsync()
    {
        await Task.CompletedTask;
    }
}
