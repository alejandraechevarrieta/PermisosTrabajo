using Microsoft.EntityFrameworkCore;
using PermisosTrabajo.Models;

namespace PermisosTrabajo.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Obra> Obras { get; set; }
    public DbSet<Tarea> Tareas { get; set; }
    public DbSet<PermisoTrabajo> PermisosTrabajo { get; set; }
    public DbSet<Contratista> Contratistas { get; set; }
    public DbSet<Sector> Sectores { get; set; }
    public DbSet<Riesgo> Riesgos { get; set; }
    public DbSet<PermisosTrabajoEstado> PermisosTrabajoEstados { get; set; }

    public async Task SeedDataAsync()
    {
        // Solo sembramos si hay datos vacíos
        if (await Obras.AnyAsync()) return;

        // Crear estados de permisos de trabajo
        var estados = new List<PermisosTrabajoEstado>
        {
            new PermisosTrabajoEstado { Id = 1, Nombre = "Borrador", Activo = true },
            new PermisosTrabajoEstado { Id = 2, Nombre = "En ejecución", Activo = true },
            new PermisosTrabajoEstado { Id = 3, Nombre = "Cerrado", Activo = true },
            new PermisosTrabajoEstado { Id = 4, Nombre = "Observación", Activo = true }
        };
        await PermisosTrabajoEstados.AddRangeAsync(estados);
        await SaveChangesAsync();

        // Crear obras
        var obras = new List<Obra>
        {
            new Obra { Nombre = "ET Luján de Cuyo", Activo = true },
            new Obra { Nombre = "ET Cruz de Piedra", Activo = true },
            new Obra { Nombre = "Parque Solar", Activo = true }
        };
        await Obras.AddRangeAsync(obras);
        await SaveChangesAsync();

        // Crear sectores
        var sectores = new List<Sector>
        {
            new Sector { Nombre = "Patio Norte", Activo = true },
            new Sector { Nombre = "Cabina 2", Activo = true },
            new Sector { Nombre = "Depósito", Activo = true },
            new Sector { Nombre = "Subsuelo", Activo = true },
            new Sector { Nombre = "Lateral Oeste", Activo = true }
        };
        await Sectores.AddRangeAsync(sectores);
        await SaveChangesAsync();

        // Crear contratistas
        var contratistas = new List<Contratista>
        {
            new Contratista { Nombre = "Contratista Ejemplo S.A.", Activo = true },
            new Contratista { Nombre = "Montajes Cuyo", Activo = true },
            new Contratista { Nombre = "Logística Andina", Activo = true },
            new Contratista { Nombre = "Servicios Industriales", Activo = true },
            new Contratista { Nombre = "ExcavaMza", Activo = true }
        };
        await Contratistas.AddRangeAsync(contratistas);
        await SaveChangesAsync();

        // Crear riesgos
        var riesgos = new List<Riesgo>
        {
            new Riesgo { Nombre = "Tensión", Activo = true },
            new Riesgo { Nombre = "Altura", Activo = true },
            new Riesgo { Nombre = "Izaje", Activo = true },
            new Riesgo { Nombre = "Espacio confinado", Activo = true }
        };
        await Riesgos.AddRangeAsync(riesgos);
        await SaveChangesAsync();

        // Crear permisos de trabajo
        var permisos = new List<PermisoTrabajo>
        {
            new PermisoTrabajo { ObraId = 1, SectorId = 1, ContratistaId = 1, TareaId = 1, EstadoId = 2, Fecha = DateTime.Now.AddDays(-2) },
            new PermisoTrabajo { ObraId = 1, SectorId = 2, ContratistaId = 2, TareaId = 2, EstadoId = 3, Fecha = DateTime.Now.AddDays(-3) },
            new PermisoTrabajo { ObraId = 1, SectorId = 3, ContratistaId = 3, TareaId = 3, EstadoId = 1, Fecha = DateTime.Now.AddDays(-3) },
            new PermisoTrabajo { ObraId = 2, SectorId = 4, ContratistaId = 4, TareaId = 4, EstadoId = 4, Fecha = DateTime.Now.AddDays(-4) },
            new PermisoTrabajo { ObraId = 3, SectorId = 5, ContratistaId = 5, TareaId = 5, EstadoId = 3, Fecha = DateTime.Now.AddDays(-5) }
        };
        await PermisosTrabajo.AddRangeAsync(permisos);
        await SaveChangesAsync();
    }
}
