using PermisosTrabajo.Models;

namespace PermisosTrabajo.Interfaces;

public interface IGralTipoTrabajoService
{
    Task<List<GralTipoTrabajo>> ObtenerTiposTrabajoActivosAsync();
}
