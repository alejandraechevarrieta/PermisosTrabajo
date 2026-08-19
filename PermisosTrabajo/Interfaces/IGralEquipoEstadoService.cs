using PermisosTrabajo.Models;

namespace PermisosTrabajo.Interfaces;

public interface IGralEquipoEstadoService
{
    Task<List<GralEquipoEstado>> ObtenerEstadosActivosAsync();
}
