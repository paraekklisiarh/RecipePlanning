namespace RecipePlanning.Infrastructure.Data.Configurations;

/// <summary>
///     Конфигурация для сущности PatientMedicationNeed
/// </summary>
public class PatientMedicationNeedConfiguration : IEntityTypeConfiguration<PatientMedicationNeed>
{
    public void Configure(EntityTypeBuilder<PatientMedicationNeed> builder)
    {
        builder.ToTable("PatientMedicationNeeds");

        builder.HasKey(pmn => pmn.Id);
        builder.Property(pmn => pmn.Id).ValueGeneratedOnAdd();

        builder.Property(pmn => pmn.DailyNeed)
           .IsRequired();

        builder.Property(pmn => pmn.NeedType)
           .IsRequired()
           .HasConversion<string>();

        builder.Property(pmn => pmn.DaysInterval);

        builder.Property(pmn => pmn.CreatedAt)
           .IsRequired()
           .HasColumnType("timestamp with time zone");

        // Внешние ключи
        builder.HasOne(pmn => pmn.Patient)
           .WithMany(p => p.MedicationNeeds)
           .HasForeignKey(pmn => pmn.PatientId)
           .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pmn => pmn.Medication)
           .WithMany(m => m.PatientNeeds)
           .HasForeignKey(pmn => pmn.MedicationId)
           .OnDelete(DeleteBehavior.Cascade);

        // Индексы
        builder.HasIndex(pmn => pmn.PatientId);

        builder.HasIndex(pmn => pmn.MedicationId);

        // Уникальный индекс по пациенту и препарату
        builder.HasIndex(pmn => new
            {
                pmn.PatientId,
                pmn.MedicationId,
            })
           .IsUnique();
    }
}