namespace RecipePlanning.Infrastructure.Data;

/// <summary>
///     Интерфейс для контекста базы данных
/// </summary>
public interface IRecipePlanningDbContext
{
    /// <summary>
    ///     Пациенты
    /// </summary>
    DbSet<Patient> Patients { get; set; }

    /// <summary>
    ///     Лекарственные препараты
    /// </summary>
    DbSet<Medication> Medications { get; set; }

    /// <summary>
    ///     Врачи
    /// </summary>
    DbSet<Doctor> Doctors { get; set; }

    /// <summary>
    ///     Льготы
    /// </summary>
    DbSet<Privilege> Privileges { get; set; }

    /// <summary>
    ///     Рецепты
    /// </summary>
    DbSet<Prescription> Prescriptions { get; set; }

    /// <summary>
    ///     Потребности пациентов в препаратах
    /// </summary>
    DbSet<PatientMedicationNeed> PatientMedicationNeeds { get; set; }

    /// <summary>
    ///     Периоды обеспеченности
    /// </summary>
    DbSet<CoveragePeriod> CoveragePeriods { get; set; }

    /// <summary>
    ///     Сохраняет изменения в базе данных
    /// </summary>
    /// <returns>Количество затронутых записей</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}