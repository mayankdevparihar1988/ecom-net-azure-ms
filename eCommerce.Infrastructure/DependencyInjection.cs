using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Infrastructure;
using FxResources.Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection serviceCollection)
    {
        return serviceCollection;
    }
}