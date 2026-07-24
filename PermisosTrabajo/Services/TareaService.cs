using Microsoft.EntityFrameworkCore;
using PermisosTrabajo.Data;
using PermisosTrabajo.DTOs;
using PermisosTrabajo.Interfaces;

namespace PermisosTrabajo.Services;

public class TareaService : ITareaService
{
    private readonly AppDbContext _context;

    public TareaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TareaListadoDto>> ObtenerTodasAsync()
    {
        var tareas = await _context.Tareas
            .OrderByDescending(t => t.FechaPlanificada)
            .ToListAsync();

        var resultado = new List<TareaListadoDto>();

        foreach (var tarea in tareas)
        {
            var obra = await _context.Obras.FirstOrDefaultAsync(o => o.Id == tarea.ObraId);
            var sector = await _context.Sectores.FirstOrDefaultAsync(s => s.Id == tarea.SectorId);
            var contratista = await _context.Contratistas.FirstOrDefaultAsync(c => c.Id == tarea.ContratistaId);
            var riesgo = await _context.Riesgos.FirstOrDefaultAsync(r => r.Id == tarea.RiesgoId);

            resultado.Add(new TareaListadoDto
            {
                Id = tarea.Id,
                Codigo = tarea.Codigo,
                Nombre = tarea.Nombre,
                Obra = obra?.Nombre ?? "",
                Sector = sector?.Nombre ?? "",
                Contratista = contratista?.Nombre ?? "",
                Riesgo = riesgo?.Nombre ?? "",
                FechaPlanificada = tarea.FechaPlanificada
            });
        }

        return resultado;
    }
}
