using CleanArch.Service.Abstract;
using CleanArch.Service.DepartmentServices;
using CleanArch.Service.StudentServices;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArch.Service
{
    public static class ModuleService
    {

        public static IServiceCollection AddServiceModule(this IServiceCollection services)
        {
            services.AddTransient<IStudentService, StudentService>();
            services.AddTransient<IDepartmentService, DepartmentService>();
            return services;
        }
    }
}
