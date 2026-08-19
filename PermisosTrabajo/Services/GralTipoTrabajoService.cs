using Microsoft.EntityFrameworkCore;
using PermisosTrabajo.Data;
using PermisosTrabajo.Interfaces;
using PermisosTrabajo.Models;

namespace PermisosTrabajo.Services;

public class GralTipoTrabajoService : IGralTipoTrabajoService
{
    private readonly AppDbContext _context;

    public GralTipoTrabajoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<GralTipoTrabajo>> ObtenerTiposTrabajoActivosAsync()
    {
        return await _context.GralTipoTrabajo
            .Where(t => t.Activo)
            .OrderBy(t => t.Nombre)
            .ToListAsync();
    }
}
