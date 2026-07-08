using Microsoft.EntityFrameworkCore;
using PermisosTrabajo.Infrastructure.Persistence.Configurations;

namespace PermisosTrabajo.Infrastructure.Persistence;

/// <summary>
/// Contexto principal de Entity Framework Core.
/// Gestiona la comunicación con la base de datos SQL Server.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplicar configuraciones de Fluent API
        modelBuilder.ApplyConfiguration(new BaseEntityConfiguration());

        // Aquí se agregarán futuras configuraciones de entidades
    }
}
