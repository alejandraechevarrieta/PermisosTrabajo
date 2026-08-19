using Microsoft.EntityFrameworkCore;
using PermisosTrabajo.Data;
using PermisosTrabajo.Interfaces;
using PermisosTrabajo.Models;

namespace PermisosTrabajo.Services;

public class LugarTrabajoService : ILugarTrabajoService
{
    private readonly AppDbContext _context;

    public LugarTrabajoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LugarTrabajo>> ObtenerLugaresActivosAsync()
    {
        return await _context.LugaresTrabajo
            .Where(l => l.Activo)
            .OrderBy(l => l.Nombre)
            .ToListAsync();
    }
}
