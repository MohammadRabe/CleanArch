using CleanArch.Data.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;


namespace CleanArch.Infrastructure
{
    public static class IdentityConfigModule
    {
        public static IServiceCollection AddIdentityConfigModule(this IServiceCollection services)
        {
            services.AddIdentity<User,IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;
            });
            return services;
        }
    }
}
