using DocumentManagement.Business.Services.Abstract;
using Microsoft.Extensions.DependencyInjection;

namespace DocumentManagement.Business.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBusinessRegistration(this IServiceCollection services)
        {
            services.AddHttpClient();
            services.AddScoped<IDocumentManagement, Services.Concrete.DocumentManagement>();
            return services;
        }
    }
}
