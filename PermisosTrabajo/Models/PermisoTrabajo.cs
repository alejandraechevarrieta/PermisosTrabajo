namespace PermisosTrabajo.Models;

public class PermisoTrabajo
{
    public int Id { get; set; }
    public int ObraId { get; set; }
    public int SectorId { get; set; }
    public int ContratistaId { get; set; }
    public int TareaId { get; set; }
    public int EstadoId { get; set; }
    public DateTime Fecha { get; set; }
}
