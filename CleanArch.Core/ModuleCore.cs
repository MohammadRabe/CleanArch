using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Mapster;
using CleanArch.Data.Mapping.Registers;
using FluentValidation;
using CleanArch.Core.Behaviors;
namespace CleanArch.Core
{
    public static class ModuleCore
    {
        public static IServiceCollection AddModuleCore(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddMapster();
            TypeAdapterConfig.GlobalSettings.Scan(typeof(GetAllStudentRegister).Assembly);
            return services;
        }
    }
}
