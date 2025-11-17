using Authorization.BLL.DI;
using Authorization.BLL.Services;
using Authorization.BLL.Services.Interfaces;

namespace Autorization.API.DI;

public static class ApplicationLayerServiceRegister
{
    public static IServiceCollection RegisterApplicationLayerDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.RegisterBusinessLayerDependencies(configuration)
                .AddScoped<IAuthService, AuthService>();

        return services;
    }
}
