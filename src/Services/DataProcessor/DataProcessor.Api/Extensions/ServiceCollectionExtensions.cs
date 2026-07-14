using System.Linq.Expressions;
using DataProcessor.Domain.Options;
using DataProcessor.Domain.Options.Validators;
using Microsoft.Extensions.Options;

namespace DataProcessor.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOptionsWithBaseValidationOnStart<T>(
        this IServiceCollection services,
        IConfiguration configuration,
        params Expression<Func<T, object>>[] propertyExpressions)
        where T : class, IDataProcessorOptions
    {
        services.AddOptions<T>()
            .Bind(configuration.GetSection(T.SectionName))
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<T>>(
            _ => new BaseOptionsValidator<T>(null, propertyExpressions));

        return services;
    }
}
