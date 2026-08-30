using Mapster;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace CleanArch.Data
{
    public static class ModuleData
    {
        public static IServiceCollection AddModuleData(this IServiceCollection services)
        {
            return services;
        }
    }
}
