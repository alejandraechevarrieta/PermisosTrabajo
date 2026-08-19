using Microsoft.EntityFrameworkCore;
using PermisosTrabajo.Data;
using PermisosTrabajo.Interfaces;
using PermisosTrabajo.Models;

namespace PermisosTrabajo.Services;

public class SupervisorService : ISupervisorService
{
    private readonly AppDbContext _context;

    public SupervisorService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Supervisor>> ObtenerSupervisoresActivosAsync()
    {
        return await _context.Supervisores
            .Where(s => s.Activo)
            .OrderBy(s => s.Nombre)
            .ToListAsync();
    }
}
