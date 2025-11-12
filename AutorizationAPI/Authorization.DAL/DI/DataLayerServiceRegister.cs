using Authorization.DAL.Repositories;
using Authorization.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Authorization.DAL.DI;

public static class DataLayerServiceRegister
{
    public static IServiceCollection RegisterDataLayerDependencies(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IUserRepository, UserRepository>();


        services.AddDbContext<ApplicationDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            options.UseSqlServer(connectionString);
            options.EnableSensitiveDataLogging();
        });


        return services;
    }
}
