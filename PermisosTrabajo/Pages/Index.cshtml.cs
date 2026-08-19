using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PermisosTrabajo.Data;
using PermisosTrabajo.DTOs;
using PermisosTrabajo.Interfaces;
using PermisosTrabajo.Models;

namespace PermisosTrabajo.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IPermisoTrabajoService _permisoTrabajoService;
        private readonly ITareaService _tareaService;
        private readonly IObraService _obraService;
        private readonly IContratistaService _contratistaService;
        private readonly ILugarTrabajoService _lugarTrabajoService;
        private readonly ISupervisorService _supervisorService;
        private readonly IGralTipoTrabajoService _tipoTrabajoService;
        private readonly IGralEquipoEstadoService _equipoEstadoService;
        private readonly IGralEquipoCondicionEntregaService _condicionEntregaService;
        private readonly AppDbContext _dbContext;

        public List<PermisoTrabajoViewModel> Permisos { get; set; } = new();
        public List<TareaListadoDto> Tareas { get; set; } = new();
        public List<PermisoESOCategoriaConItems> CategoriasESO { get; set; } = new();
        public List<Obra> Obras { get; set; } = new();
        public List<Contratista> Contratistas { get; set; } = new();
        public List<LugarTrabajo> LugaresTrabajo { get; set; } = new();
        public List<Supervisor> Supervisores { get; set; } = new();
        public List<GralTipoTrabajo> TiposTrabajo { get; set; } = new();
        public List<GralEquipoEstado> EstadosEquipo { get; set; } = new();
        public List<GralEquipoCondicionEntrega> CondicionesEntrega { get; set; } = new();

        public IndexModel(IPermisoTrabajoService permisoTrabajoService, ITareaService tareaService, IObraService obraService, IContratistaService contratistaService, ILugarTrabajoService lugarTrabajoService, ISupervisorService supervisorService, IGralTipoTrabajoService tipoTrabajoService, IGralEquipoEstadoService equipoEstadoService, IGralEquipoCondicionEntregaService condicionEntregaService, AppDbContext dbContext)
        {
            _permisoTrabajoService = permisoTrabajoService;
            _tareaService = tareaService;
            _obraService = obraService;
            _contratistaService = contratistaService;
            _lugarTrabajoService = lugarTrabajoService;
            _supervisorService = supervisorService;
            _tipoTrabajoService = tipoTrabajoService;
            _equipoEstadoService = equipoEstadoService;
            _condicionEntregaService = condicionEntregaService;
            _dbContext = dbContext;
        }

        public async Task OnGetAsync()
        {
            // Sembrar datos iniciales si es necesario
            await _dbContext.SeedDataAsync();

            // Obtener obras activas
            Obras = await _obraService.ObtenerObrasActivasAsync();

            // Obtener contratistas activos
            Contratistas = await _contratistaService.ObtenerContratistasActivosAsync();

            // Obtener lugares de trabajo activos
            LugaresTrabajo = await _lugarTrabajoService.ObtenerLugaresActivosAsync();

            // Obtener supervisores activos
            Supervisores = await _supervisorService.ObtenerSupervisoresActivosAsync();

            // Obtener catálogos del Anexo I
            TiposTrabajo = await _tipoTrabajoService.ObtenerTiposTrabajoActivosAsync();
            EstadosEquipo = await _equipoEstadoService.ObtenerEstadosActivosAsync();
            CondicionesEntrega = await _condicionEntregaService.ObtenerCondicionesActivasAsync();

            // Obtener permisos de trabajo
            var permisosTrabajo = await _permisoTrabajoService.ObtenerTodosAsync();

            // Mapear a view model enriquecido con nombres
            Permisos = new List<PermisoTrabajoViewModel>();
            foreach (var permiso in permisosTrabajo)
            {
                Permisos.Add(new PermisoTrabajoViewModel
                {
                    Id = permiso.Id,
                    ObraId = permiso.ObraId,
                    NombreObra = await _permisoTrabajoService.ObtenerNombreObraAsync(permiso.ObraId),
                    SectorId = permiso.SectorId,
                    NombreSector = await _permisoTrabajoService.ObtenerNombreSectorAsync(permiso.SectorId),
                    ContratistaId = permiso.ContratistaId,
                    NombreContratista = await _permisoTrabajoService.ObtenerNombreContratistaAsync(permiso.ContratistaId),
                    TareaId = permiso.TareaId,
                    NombreTarea = await _permisoTrabajoService.ObtenerNombreTareaAsync(permiso.TareaId),
                    EstadoId = permiso.EstadoId,
                    Estado = await _permisoTrabajoService.ObtenerNombreEstadoAsync(permiso.EstadoId),
                    Fecha = permiso.Fecha
                });
            }

            // Obtener tareas planificadas
            Tareas = await _tareaService.ObtenerTodasAsync();

            // Obtener categor�as ESO con sus �tems ordenados
            var categoriasConItems = await _dbContext.PermisoESOCategorias
                .AsNoTracking()
                .Where(c => c.Orden > 0)
                .OrderBy(c => c.Orden)
                .ToListAsync();

            var todosLosItems = await _dbContext.PermisoESOItems
                .AsNoTracking()
                .OrderBy(i => i.Orden)
                .ToListAsync();

            CategoriasESO = categoriasConItems
                .Select(c => new PermisoESOCategoriaConItems
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    Icono = c.Icono,
                    Orden = c.Orden,
                    Items = todosLosItems
                        .Where(i => i.CategoriaEsoId == c.Id)
                        .ToList()
                })
                .ToList();
        }
    }

    public class PermisoTrabajoViewModel
    {
        public int Id { get; set; }
        public int ObraId { get; set; }
        public string NombreObra { get; set; } = "";
        public int SectorId { get; set; }
        public string NombreSector { get; set; } = "";
        public int ContratistaId { get; set; }
        public string NombreContratista { get; set; } = "";
        public int TareaId { get; set; }
        public string NombreTarea { get; set; } = "";
        public int EstadoId { get; set; }
        public string Estado { get; set; } = "";
        public DateTime Fecha { get; set; }
    }

    public class PermisoESOCategoriaConItems
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string? Icono { get; set; }
        public int Orden { get; set; }
        public List<PermisoESOItem> Items { get; set; } = new();
    }
}
