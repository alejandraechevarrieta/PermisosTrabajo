using PermisosTrabajo.Models;

namespace PermisosTrabajo.Interfaces;

public interface IContratistaService
{
    Task<List<Contratista>> ObtenerContratistasActivosAsync();
}
