
using CleanArch.Infrastructure;
using CleanArch.Service;
using CleanArch.Core;
using CleanArch.Api.Middleware;
using Scalar.AspNetCore;
using CleanArch.Data.Localization;
namespace CleanArch
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //Add Libraries



            // Add Localization

            builder.Services.AddLocalization(options =>
            {
                options.ResourcesPath = "";
            });
            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //Dependency Injection
            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddServiceModule();
            builder.Services.AddModuleCore();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

            var app = builder.Build();
            app.UseMiddleware<ValidationExceptionMiddleware>();

            var supportedCultures = new[] { "en-US", "ar-EG" };

            var localizationOptions = new RequestLocalizationOptions()
                .SetDefaultCulture("en-US")
                .AddSupportedCultures(supportedCultures)
                .AddSupportedUICultures(supportedCultures);

            app.UseRequestLocalization(localizationOptions);

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapScalarApiReference();
                app.MapOpenApi();
            }
            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseHttpsRedirection();
            
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
