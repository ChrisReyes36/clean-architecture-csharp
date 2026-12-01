using Application.Behaviours;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            var licenseKey = configuration["LuckyPennySoftware:LicenseKey"];
            var assembly = Assembly.GetExecutingAssembly();

            services.AddAutoMapper(cfg => cfg.LicenseKey = licenseKey, assembly);
            services.AddValidatorsFromAssembly(assembly);
            services.AddMediatR(cfg =>
            {
                cfg.LicenseKey = licenseKey;
                cfg.RegisterServicesFromAssembly(assembly);
                cfg.AddOpenBehavior(typeof(UnhandlerExceptionBehaviour<,>));
                cfg.AddOpenBehavior(typeof(ValidationBehaviour<,>));
            });

            return services;
        }
    }
}
