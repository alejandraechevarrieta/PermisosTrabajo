namespace PermisosTrabajo.Models;

public class AnexoESORespuesta
{
    public int Id { get; set; }

    public int PermisoTrabajoId { get; set; }

    public int ItemCategoriaEsoId { get; set; }

    public bool Valor { get; set; }
    
}
