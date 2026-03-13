using DocumentManagement.Infrastructure.Repositories.Abstract;
using DocumentManagement.Infrastructure.Repositories.Concrete;
using Microsoft.Extensions.DependencyInjection;

namespace DocumentManagement.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureRegistration(this IServiceCollection services)
    {
        services.AddHttpClient();
        services.AddScoped<IDocumentDataRepository, DocumentDataRepository>();
        services.AddScoped<IElasticDocumentSearchRepository, ElasticDocumentSearchRepository>();
        return services;
    }
}