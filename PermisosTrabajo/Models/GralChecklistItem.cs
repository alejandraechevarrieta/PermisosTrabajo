namespace PermisosTrabajo.Models;

public class GralChecklistItem
{
    public int Id { get; set; }
    public int CategoriaId { get; set; }
    public string Descripcion { get; set; } = "";
    public int Orden { get; set; }
}
