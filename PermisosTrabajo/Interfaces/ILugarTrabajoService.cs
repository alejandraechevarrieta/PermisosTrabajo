using PermisosTrabajo.Models;

namespace PermisosTrabajo.Interfaces;

public interface ILugarTrabajoService
{
    Task<List<LugarTrabajo>> ObtenerLugaresActivosAsync();
}
