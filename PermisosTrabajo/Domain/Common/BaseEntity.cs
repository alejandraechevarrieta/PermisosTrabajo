namespace PermisosTrabajo.Domain.Common;

/// <summary>
/// Clase base para todas las entidades del sistema.
/// Contiene campos de auditoría mínimos requeridos.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime FechaModificacion { get; set; }
}
