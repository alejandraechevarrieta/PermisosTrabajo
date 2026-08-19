using Microsoft.EntityFrameworkCore;
using PermisosTrabajo.Data;
using PermisosTrabajo.Interfaces;
using PermisosTrabajo.Models;

namespace PermisosTrabajo.Services;

public class ContratistaService : IContratistaService
{
    private readonly AppDbContext _context;

    public ContratistaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Contratista>> ObtenerContratistasActivosAsync()
    {
        return await _context.Contratistas
            .Where(c => c.Activo)
            .OrderBy(c => c.Nombre)
            .ToListAsync();
    }
}
