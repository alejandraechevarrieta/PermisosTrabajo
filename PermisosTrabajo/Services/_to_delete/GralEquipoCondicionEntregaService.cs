using Microsoft.EntityFrameworkCore;
using PermisosTrabajo.Data;
using PermisosTrabajo.Interfaces;
using PermisosTrabajo.Models;

namespace PermisosTrabajo.Services;

public class GralEquipoCondicionEntregaService : IGralEquipoCondicionEntregaService
{
    private readonly AppDbContext _context;

    public GralEquipoCondicionEntregaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<GralEquipoCondicionEntrega>> ObtenerCondicionesActivasAsync()
    {
        return await _context.GralEquipoCondicionEntrega
            .Where(c => c.Activo)
            .OrderBy(c => c.Orden)
            .ToListAsync();
    }
}
