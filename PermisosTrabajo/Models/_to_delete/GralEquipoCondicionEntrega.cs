namespace PermisosTrabajo.Models;

public class GralEquipoCondicionEntrega
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Orden { get; set; }
    public bool Activo { get; set; }
}
