using Microsoft.Extensions.DependencyInjection;
using RecipePlanning.Services.Services;

namespace RecipePlanning.Services.DependencyInjection;

/// <summary>
///     Расширения для регистрации сервисов
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Добавляет сервисы приложения
    /// </summary>
    /// <param name="services">Коллекция сервисов</param>
    /// <returns>Коллекция сервисов</returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Регистрируем сервисы
        services.AddScoped<IImportService, ImportService>();
        services.AddScoped<IPatientService, PatientService>();
        services.AddScoped<IMedicationService, MedicationService>();
        services.AddScoped<IPatientMedicationNeedService, PatientMedicationNeedService>();
        services.AddScoped<ICoverageService, CoverageService>();

        return services;
    }
}
