using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Kameleon;

/// <summary>Registers a compiled theme without taking a dependency on the rest of Kameleon.</summary>
public static class ThemeServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Adds a compiled theme to the catalog. Lives in this package so that a theme, or the plugin that
        /// carries it, can register itself without referencing the rest of Kameleon. Registering a theme does
        /// not make it available to any tenant; that is an administrator's decision.
        /// </summary>
        /// <typeparam name="TTheme">The theme type. A second registration of the same type is ignored.</typeparam>
        /// <returns>The same service collection.</returns>
        public IServiceCollection AddKameleonTheme<TTheme>()
            where TTheme : class, ITheme
        {
            services.TryAddEnumerable(ServiceDescriptor.Singleton<ITheme, TTheme>());
            return services;
        }
    }
}
