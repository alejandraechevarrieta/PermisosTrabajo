using PermisosTrabajo.Models;

namespace PermisosTrabajo.Interfaces;

public interface ISupervisorService
{
    Task<List<Supervisor>> ObtenerSupervisoresActivosAsync();
}
