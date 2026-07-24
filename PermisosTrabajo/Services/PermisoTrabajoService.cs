using Microsoft.EntityFrameworkCore;
using PermisosTrabajo.Data;
using PermisosTrabajo.Interfaces;
using PermisosTrabajo.Models;

namespace PermisosTrabajo.Services;

public class PermisoTrabajoService : IPermisoTrabajoService
{
    private readonly AppDbContext _context;

    public PermisoTrabajoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PermisoTrabajo>> ObtenerTodosAsync()
    {
        return await _context.PermisosTrabajo
            .OrderByDescending(p => p.Fecha)
            .ToListAsync();
    }

    public async Task<string> ObtenerNombreObraAsync(int obraId)
    {
        var obra = await _context.Obras.FirstOrDefaultAsync(o => o.Id == obraId);
        return obra?.Nombre ?? "";
    }

    public async Task<string> ObtenerNombreSectorAsync(int sectorId)
    {
        var sector = await _context.Sectores.FirstOrDefaultAsync(s => s.Id == sectorId);
        return sector?.Nombre ?? "";
    }

    public async Task<string> ObtenerNombreContratistaAsync(int contratistaId)
    {
        var contratista = await _context.Contratistas.FirstOrDefaultAsync(c => c.Id == contratistaId);
        return contratista?.Nombre ?? "";
    }

    public async Task<string> ObtenerNombreTareaAsync(int tareaId)
    {
        var tarea = await _context.Tareas.FirstOrDefaultAsync(t => t.Id == tareaId);
        return tarea?.Nombre ?? "";
    }

    public async Task<string> ObtenerNombreEstadoAsync(int estadoId)
    {
        var estado = await _context.PermisosTrabajoEstados.FirstOrDefaultAsync(e => e.Id == estadoId);
        return estado?.Nombre ?? "";
    }
}
