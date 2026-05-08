using ECommerceDomain.Application.Abstractions;
using ECommerceDomain.Domain.Products;
using ECommerceDomain.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDomain.Infrastructure;

public static class DependencyInjection
{
 public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<ApplicationDbContext>((serviceprovider, option) =>
        {
            var configuration = serviceprovider.GetRequiredService<IConfiguration>();
            var connectionString = configuration.GetConnectionString("Database");

            option.UseSqlServer(connectionString);
        });

        services.AddScoped<IProductRepository, EfProductRepository>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        return services;
    }
}
