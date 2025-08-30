namespace RecipePlanning.Infrastructure.Data;

/// <summary>
///     Основной контекст базы данных для системы планирования рецептов
/// </summary>
public class RecipePlanningDbContext : DbContext, IRecipePlanningDbContext
{
    /// <summary>
    ///     Пациенты
    /// </summary>
    public DbSet<Patient> Patients { get; set; } = null!;

    /// <summary>
    ///     Лекарственные препараты
    /// </summary>
    public DbSet<Medication> Medications { get; set; } = null!;

    /// <summary>
    ///     Врачи
    /// </summary>
    public DbSet<Doctor> Doctors { get; set; } = null!;

    /// <summary>
    ///     Льготы
    /// </summary>
    public DbSet<Privilege> Privileges { get; set; } = null!;

    /// <summary>
    ///     Рецепты
    /// </summary>
    public DbSet<Prescription> Prescriptions { get; set; } = null!;

    /// <summary>
    ///     Потребности пациентов в препаратах
    /// </summary>
    public DbSet<PatientMedicationNeed> PatientMedicationNeeds { get; set; } = null!;

    /// <summary>
    ///     Периоды обеспеченности
    /// </summary>
    public DbSet<CoveragePeriod> CoveragePeriods { get; set; } = null!;

    public RecipePlanningDbContext(DbContextOptions<RecipePlanningDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Применяем все конфигурации из текущей сборки
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RecipePlanningDbContext).Assembly);
    }
}