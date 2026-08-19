using Microsoft.EntityFrameworkCore;
using PermisosTrabajo.Data;
using PermisosTrabajo.Interfaces;
using PermisosTrabajo.Models;

namespace PermisosTrabajo.Services;

public class ObraService : IObraService
{
    private readonly AppDbContext _context;

    public ObraService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Obra>> ObtenerObrasActivasAsync()
    {
        return await _context.Obras
            .Where(o => o.Activo)
            .OrderBy(o => o.Nombre)
            .ToListAsync();
    }
}
