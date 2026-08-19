using PermisosTrabajo.Models;

namespace PermisosTrabajo.Interfaces;

public interface IObraService
{
    Task<List<Obra>> ObtenerObrasActivasAsync();
}
