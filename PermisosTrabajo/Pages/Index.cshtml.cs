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
        private readonly AppDbContext _dbContext;

        public List<PermisoTrabajoViewModel> Permisos { get; set; } = new();
        public List<TareaListadoDto> Tareas { get; set; } = new();
        public List<ChecklistCategoriaConItems> CategoriasESO { get; set; } = new();
        public List<Obra> Obras { get; set; } = new();
        public List<Contratista> Contratistas { get; set; } = new();
        public List<LugarTrabajo> LugaresTrabajo { get; set; } = new();
        public List<Supervisor> Supervisores { get; set; } = new();
        public List<GralTipoTrabajo> TiposTrabajo { get; set; } = new();
        public List<GralEquipoEstado> EstadosEquipo { get; set; } = new();
        public List<GralChecklistItem> CondicionesEntrega { get; set; } = new();
        public List<GralChecklistItem> AutomatismosAnexoI { get; set; } = new();
        public List<ChecklistCategoriaConItems> CategoriasAnexoII { get; set; } = new();
        public List<GralChecklistItem> AnexoIITrabajoAltura { get; set; } = new();
        public List<GralChecklistItem> AnexoIIAndamios { get; set; } = new();
        public List<GralChecklistItem> AnexoIIPlataforma { get; set; } = new();
        public List<GralChecklistItem> AnexoIIIItems { get; set; } = new();
        public List<GralChecklistItem> AnexoIVItems { get; set; } = new();
        public List<GralChecklistItem> AnexoVItems { get; set; } = new();
        public List<GralChecklistItem> AnexoVIItems { get; set; } = new();

        public IndexModel(IPermisoTrabajoService permisoTrabajoService, ITareaService tareaService, IObraService obraService, IContratistaService contratistaService, ILugarTrabajoService lugarTrabajoService, ISupervisorService supervisorService, IGralTipoTrabajoService tipoTrabajoService, IGralEquipoEstadoService equipoEstadoService, AppDbContext dbContext)
        {
            _permisoTrabajoService = permisoTrabajoService;
            _tareaService = tareaService;
            _obraService = obraService;
            _contratistaService = contratistaService;
            _lugarTrabajoService = lugarTrabajoService;
            _supervisorService = supervisorService;
            _tipoTrabajoService = tipoTrabajoService;
            _equipoEstadoService = equipoEstadoService;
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

            // Obtener el checklist genérico completo (grupos, categorías e ítems)
            var grupos = await _dbContext.GralChecklistGrupo
                .AsNoTracking()
                .ToListAsync();

            var categorias = await _dbContext.GralChecklistCategoria
                .AsNoTracking()
                .Where(c => c.Orden > 0 || c.Orden == 0)
                .OrderBy(c => c.Orden)
                .ToListAsync();

            var items = await _dbContext.GralChecklistItem
                .AsNoTracking()
                .OrderBy(i => i.Orden)
                .ToListAsync();

            var grupoEso = grupos.FirstOrDefault(g => g.Nombre == "ESO");
            var grupoAnexoI = grupos.FirstOrDefault(g => g.Nombre == "Anexo I - Bloqueo y Etiquetado de Energías");
            var grupoAnexoII = grupos.FirstOrDefault(g => g.Nombre == "Anexo II - Trabajo en Altura");
            var grupoAnexoIII = grupos.FirstOrDefault(g => g.Nombre == "Anexo III - Izaje");
            var grupoAnexoIV = grupos.FirstOrDefault(g => g.Nombre == "Anexo IV - Trabajos con Tensión");
            var grupoAnexoV = grupos.FirstOrDefault(g => g.Nombre == "Anexo V - Excavaciones");
            var grupoAnexoVI = grupos.FirstOrDefault(g => g.Nombre == "Anexo VI - Espacios Confinados");

            CategoriasESO = ObtenerCategoriasConItems(grupoEso?.Id, categorias, items);

            // Anexo I tiene dos categorías propias: "Condiciones de entrega de equipos" y "Automatismos a deshabilitar",
            // cada una aplanada en su propia lista de ítems.
            var categoriasAnexoI = categorias.Where(c => grupoAnexoI != null && c.GrupoId == grupoAnexoI.Id).ToList();

            var categoriaCondiciones = categoriasAnexoI.FirstOrDefault(c => c.Nombre == "Condiciones de entrega de equipos");
            CondicionesEntrega = categoriaCondiciones != null
                ? items.Where(i => i.CategoriaId == categoriaCondiciones.Id).OrderBy(i => i.Orden).ToList()
                : new List<GralChecklistItem>();

            var categoriaAutomatismos = categoriasAnexoI.FirstOrDefault(c => c.Nombre == "Automatismos a deshabilitar");
            AutomatismosAnexoI = categoriaAutomatismos != null
                ? items.Where(i => i.CategoriaId == categoriaAutomatismos.Id).OrderBy(i => i.Orden).ToList()
                : new List<GralChecklistItem>();

            CategoriasAnexoII = ObtenerCategoriasConItems(grupoAnexoII?.Id, categorias, items);

            // Listas planas por categoría, para simplificar el markup de Anexo II
            AnexoIITrabajoAltura = CategoriasAnexoII.FirstOrDefault(c => c.Nombre == "Trabajo en Altura")?.Items ?? new List<GralChecklistItem>();
            AnexoIIAndamios = CategoriasAnexoII.FirstOrDefault(c => c.Nombre == "Andamios")?.Items ?? new List<GralChecklistItem>();
            AnexoIIPlataforma = CategoriasAnexoII.FirstOrDefault(c => c.Nombre == "Plataforma de Trabajo")?.Items ?? new List<GralChecklistItem>();

            // Anexos III a VI: cada uno tiene una sola categoría de checklist, aplanada en una lista de ítems
            AnexoIIIItems = ObtenerPrimeraCategoriaAplanada(grupoAnexoIII?.Id, categorias, items);
            AnexoIVItems = ObtenerPrimeraCategoriaAplanada(grupoAnexoIV?.Id, categorias, items);
            AnexoVItems = ObtenerPrimeraCategoriaAplanada(grupoAnexoV?.Id, categorias, items);
            AnexoVIItems = ObtenerPrimeraCategoriaAplanada(grupoAnexoVI?.Id, categorias, items);
        }

        private static List<GralChecklistItem> ObtenerPrimeraCategoriaAplanada(int? grupoId, List<GralChecklistCategoria> categorias, List<GralChecklistItem> items)
        {
            if (grupoId == null)
            {
                return new List<GralChecklistItem>();
            }

            var categoria = categorias.FirstOrDefault(c => c.GrupoId == grupoId);
            return categoria != null
                ? items.Where(i => i.CategoriaId == categoria.Id).OrderBy(i => i.Orden).ToList()
                : new List<GralChecklistItem>();
        }

        private static List<ChecklistCategoriaConItems> ObtenerCategoriasConItems(int? grupoId, List<GralChecklistCategoria> categorias, List<GralChecklistItem> items)
        {
            if (grupoId == null)
            {
                return new List<ChecklistCategoriaConItems>();
            }

            return categorias
                .Where(c => c.GrupoId == grupoId)
                .OrderBy(c => c.Orden)
                .Select(c => new ChecklistCategoriaConItems
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    Icono = c.Icono,
                    Orden = c.Orden,
                    Items = items
                        .Where(i => i.CategoriaId == c.Id)
                        .OrderBy(i => i.Orden)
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

    public class ChecklistCategoriaConItems
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string? Icono { get; set; }
        public int Orden { get; set; }
        public List<GralChecklistItem> Items { get; set; } = new();
    }
}
