using PermisosTrabajo.Data;
using PermisosTrabajo.Interfaces;

namespace PermisosTrabajo.Services;

public class ObraService : IObraService
{
    private readonly AppDbContext _context;

    public ObraService(AppDbContext context)
    {
        _context = context;
    }
}
