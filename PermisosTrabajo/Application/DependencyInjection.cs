using Microsoft.Extensions.DependencyInjection;

namespace PermisosTrabajo.Application;

/// <summary>
/// Extensión para registrar servicios de aplicación en el contenedor de inyección de dependencias.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Aquí se registrarán los servicios de aplicación cuando sea necesario

        return services;
    }
}
