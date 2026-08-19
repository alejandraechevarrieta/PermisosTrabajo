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
    public DbSet<AnexoESOCategorias> AnexoESOCategorias { get; set; }
    public DbSet<AnexoESOItem> AnexoESOItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }

    public async Task SeedDataAsync()
    {
        await Task.CompletedTask;
    }
}
