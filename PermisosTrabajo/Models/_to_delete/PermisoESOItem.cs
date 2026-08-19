namespace PermisosTrabajo.Models;

public class PermisoESOItem
{
    public int Id { get; set; }

    public int CategoriaEsoId { get; set; }

    public string Descripcion { get; set; } = "";

    public int Orden { get; set; }
}
