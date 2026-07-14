using System.Linq.Expressions;
using DataIngestor.Domain.Options;
using DataIngestor.Domain.Options.Validators;
using Microsoft.Extensions.Options;

namespace DataIngestor.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOptionsWithBaseValidationOnStart<T>(
        this IServiceCollection services,
        IConfiguration configuration,
        params Expression<Func<T, object>>[] propertyExpressions)
        where T : class, IDataIngestorOptions
    {
        services.AddOptions<T>()
            .Bind(configuration.GetSection(T.SectionName))
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<T>>(
            _ => new BaseOptionsValidator<T>(null, propertyExpressions));

        return services;
    }
}
