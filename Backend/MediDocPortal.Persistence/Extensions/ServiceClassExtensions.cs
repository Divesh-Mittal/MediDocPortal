using MediDocPortal.Application.Interfaces.Repositories;
using MediDocPortal.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace MediDocPortal.Persistence.Extensions
{
    public static class ServiceClassExtensions
    {
        public static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            var conn = configuration.GetConnectionString("MediDocDb");
            services.AddDbContext<MediDocPortalDbContext>(options =>
                options.UseSqlServer(conn));
            services.AddScoped<IDocumentRepository, DocumentRepository>();
        }
    }
}