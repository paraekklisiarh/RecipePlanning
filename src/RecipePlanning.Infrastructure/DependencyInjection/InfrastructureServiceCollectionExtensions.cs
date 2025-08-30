using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace RecipePlanning.Infrastructure.DependencyInjection;

/// <summary>
///     Расширения для регистрации инфраструктурных сервисов
/// </summary>
public static class InfrastructureServiceCollectionExtensions
{
    /// <summary>
    ///     Добавляет сервисы инфраструктуры в контейнер DI
    /// </summary>
    /// <param name="services">Коллекция сервисов</param>
    /// <param name="configuration">Конфигурация приложения</param>
    /// <returns>Коллекция сервисов</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfigurationManager configuration)
    {
        // Регистрация DbContext
        services.AddDbContext<RecipePlanningDbContext>(options =>
        {
            string? connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            }

            options.UseNpgsql(connectionString,
                npgsqlOptions =>
                {
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorCodesToAdd: null);
                });

            // Включаем детальную информацию об ошибках в режиме разработки
            if (configuration.GetSection("ASPNETCORE_ENVIRONMENT").Value == "Development")
            {
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            }
        });

        // Регистрация интерфейса DbContext
        services.AddScoped<IRecipePlanningDbContext>(provider => provider.GetRequiredService<RecipePlanningDbContext>());

        return services;
    }
}