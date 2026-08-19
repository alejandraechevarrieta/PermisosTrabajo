namespace PermisosTrabajo.Models;

public class PermisoChecklistRespuesta
{
    public int Id { get; set; }
    public int PermisoTrabajoId { get; set; }
    public int ChecklistItemId { get; set; }
    public bool Valor { get; set; }
}
