using Microsoft.Extensions.DependencyInjection;


namespace MediDocPortal.Application.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static void AddApplication(this IServiceCollection services)
        {
            //services.AddScoped<IRestraurantService, RestraurantService>();
            var applicationAssembly = typeof(ServiceCollectionExtension).Assembly;
            services.AddMediatR(config => config.RegisterServicesFromAssembly(applicationAssembly));
        }
    }
}
