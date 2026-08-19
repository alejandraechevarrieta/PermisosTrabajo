using Microsoft.EntityFrameworkCore;
using PermisosTrabajo.Data;
using PermisosTrabajo.Interfaces;
using PermisosTrabajo.Models;

namespace PermisosTrabajo.Services;

public class GralEquipoEstadoService : IGralEquipoEstadoService
{
    private readonly AppDbContext _context;

    public GralEquipoEstadoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<GralEquipoEstado>> ObtenerEstadosActivosAsync()
    {
        return await _context.GralEquipoEstado
            .Where(e => e.Activo)
            .OrderBy(e => e.Nombre)
            .ToListAsync();
    }
}
