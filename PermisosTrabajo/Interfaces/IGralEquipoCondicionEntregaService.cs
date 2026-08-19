using PermisosTrabajo.Models;

namespace PermisosTrabajo.Interfaces;

public interface IGralEquipoCondicionEntregaService
{
    Task<List<GralEquipoCondicionEntrega>> ObtenerCondicionesActivasAsync();
}
