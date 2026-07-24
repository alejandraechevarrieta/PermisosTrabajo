using PermisosTrabajo.Models;

namespace PermisosTrabajo.Interfaces;

public interface IPermisoTrabajoService
{
    Task<List<PermisoTrabajo>> ObtenerTodosAsync();
    Task<string> ObtenerNombreObraAsync(int obraId);
    Task<string> ObtenerNombreSectorAsync(int sectorId);
    Task<string> ObtenerNombreContratistaAsync(int contratistaId);
    Task<string> ObtenerNombreTareaAsync(int tareaId);
    Task<string> ObtenerNombreEstadoAsync(int estadoId);
}
