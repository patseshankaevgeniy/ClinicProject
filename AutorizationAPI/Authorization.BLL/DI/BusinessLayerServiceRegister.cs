using Authorization.BLL.Services;
using Authorization.BLL.Services.Interfaces;
using Authorization.DAL.DI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Authorization.BLL.DI;

public static class BusinessLayerServiceRegister
{
    public static IServiceCollection RegisterBusinessLayerDependencies(this IServiceCollection services, IConfiguration configuration)
    {

        services.RegisterDataLayerDependencies(configuration)
                .AddScoped<IAuthService, AuthService>();

        return services;
    }
}
