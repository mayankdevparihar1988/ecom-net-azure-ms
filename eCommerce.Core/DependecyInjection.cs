using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Core;

public static class DependecyInjection
{
    public static IServiceCollection AddCore(this IServiceCollection serviceCollection)
    {
        return serviceCollection;
    }
}