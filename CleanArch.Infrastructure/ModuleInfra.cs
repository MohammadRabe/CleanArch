using CleanArch.Infrastructure.Abstraction;
using CleanArch.Infrastructure.Data;
using CleanArch.Infrastructure.Repositories;
using CleanArch.Infrastructure.uow;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArch.Infrastructure
{
    public static class ModuleInfra
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("Default")));

            services.AddTransient<IUOW, UOW>();

            return services;

        }
    }
}
