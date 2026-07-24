namespace PermisosTrabajo.Models;

public class Tarea
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public int ObraId { get; set; }
    public int SectorId { get; set; }
    public int ContratistaId { get; set; }
    public int RiesgoId { get; set; }
    public DateTime FechaPlanificada { get; set; }
    public bool Activo { get; set; }
}
