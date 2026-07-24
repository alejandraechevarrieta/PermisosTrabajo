using PermisosTrabajo.DTOs;
using PermisosTrabajo.Models;

namespace PermisosTrabajo.Interfaces;

public interface ITareaService
{
    Task<List<TareaListadoDto>> ObtenerTodasAsync();
}
