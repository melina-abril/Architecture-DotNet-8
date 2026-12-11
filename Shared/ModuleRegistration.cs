namespace App.Shared;

/**
 * Registra por convención todas las clases de App.Modules.* cuyo nombre termina en "Service" o "Repository",
 * como ellas mismas y como cada interfaz que implementan.
 */
public static class ModuleRegistration
{
    public static IServiceCollection AddModules(this IServiceCollection services)
    {
        var types = typeof(ModuleRegistration).Assembly.GetTypes().Where(type =>
            type is { IsClass: true, IsAbstract: false }
            && type.Namespace?.StartsWith("App.Modules.", StringComparison.Ordinal) == true
            && (type.Name.EndsWith("Service", StringComparison.Ordinal) || type.Name.EndsWith("Repository", StringComparison.Ordinal)));

        foreach (var type in types)
        {
            services.AddScoped(type);
            foreach (var contract in type.GetInterfaces()) services.AddScoped(contract, provider => provider.GetRequiredService(type));
        }

        return services;
    }
}
