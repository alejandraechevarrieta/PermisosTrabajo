using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PermisosTrabajo.Domain.Common;

namespace PermisosTrabajo.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuración de Fluent API para BaseEntity.
/// Aplica convenciones comunes a todas las entidades.
/// </summary>
public class BaseEntityConfiguration : IEntityTypeConfiguration<BaseEntity>
{
    public void Configure(EntityTypeBuilder<BaseEntity> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.FechaCreacion)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(e => e.FechaModificacion)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
    }
}
