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
    public DbSet<GralTipoTrabajo> GralTipoTrabajo { get; set; }
    public DbSet<GralEquipoEstado> GralEquipoEstado { get; set; }
    public DbSet<GralChecklistGrupo> GralChecklistGrupo { get; set; }
    public DbSet<GralChecklistCategoria> GralChecklistCategoria { get; set; }
    public DbSet<GralChecklistItem> GralChecklistItem { get; set; }
    public DbSet<PermisoChecklistRespuesta> PermisoChecklistRespuesta { get; set; }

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
    }

    public async Task SeedDataAsync()
    {
        await Task.CompletedTask;
    }
}
