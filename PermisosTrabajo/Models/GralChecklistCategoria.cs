namespace PermisosTrabajo.Models;

public class GralChecklistCategoria
{
    public int Id { get; set; }
    public int GrupoId { get; set; }
    public string Nombre { get; set; } = "";
    public string? Icono { get; set; }
    public int Orden { get; set; }
}
