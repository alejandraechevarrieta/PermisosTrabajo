namespace PermisosTrabajo.DTOs;

public class TareaListadoDto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Obra { get; set; } = string.Empty;
    public string Sector { get; set; } = string.Empty;
    public string Contratista { get; set; } = string.Empty;
    public string Riesgo { get; set; } = string.Empty;
    public DateTime FechaPlanificada { get; set; }
}
