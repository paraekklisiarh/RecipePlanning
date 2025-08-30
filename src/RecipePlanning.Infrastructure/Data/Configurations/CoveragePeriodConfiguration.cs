namespace RecipePlanning.Infrastructure.Data.Configurations;

/// <summary>
///     Конфигурация для сущности CoveragePeriod
/// </summary>
public class CoveragePeriodConfiguration : IEntityTypeConfiguration<CoveragePeriod>
{
    public void Configure(EntityTypeBuilder<CoveragePeriod> builder)
    {
        builder.ToTable("CoveragePeriods");

        builder.HasKey(cp => cp.Id);
        builder.Property(cp => cp.Id).ValueGeneratedOnAdd();

        builder.Property(cp => cp.StartDate)
           .IsRequired()
           .HasColumnType("timestamp with time zone");

        builder.Property(cp => cp.EndDate)
           .IsRequired()
           .HasColumnType("timestamp with time zone");

        builder.Property(cp => cp.CoverageDays)
           .IsRequired()
           .HasPrecision(10, 2);

        // Внешние ключи
        builder.HasOne(cp => cp.Patient)
           .WithMany()
           .HasForeignKey(cp => cp.PatientId)
           .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cp => cp.Medication)
           .WithMany()
           .HasForeignKey(cp => cp.MedicationId)
           .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cp => cp.Prescription)
           .WithMany()
           .HasForeignKey(cp => cp.PrescriptionId)
           .OnDelete(DeleteBehavior.Cascade);

        // Индексы
        builder.HasIndex(cp => cp.PatientId);

        builder.HasIndex(cp => cp.MedicationId);

        builder.HasIndex(cp => cp.PrescriptionId);

        builder.HasIndex(cp => cp.StartDate);

        builder.HasIndex(cp => cp.EndDate);

        // Составной индекс для поиска по пациенту и препарату
        builder.HasIndex(cp => new
        {
            cp.PatientId,
            cp.MedicationId,
        });
    }
}