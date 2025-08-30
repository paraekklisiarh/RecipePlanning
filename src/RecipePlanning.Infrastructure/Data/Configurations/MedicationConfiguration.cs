namespace RecipePlanning.Infrastructure.Data.Configurations;

/// <summary>
///     Конфигурация для сущности Medication
/// </summary>
public class MedicationConfiguration : IEntityTypeConfiguration<Medication>
{
    public void Configure(EntityTypeBuilder<Medication> builder)
    {
        builder.ToTable("Medications");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).ValueGeneratedOnAdd();

        builder.Property(m => m.Name)
           .IsRequired()
           .HasMaxLength(500);

        builder.Property(m => m.Dose)
           .IsRequired()
           .HasMaxLength(200);

        builder.Property(m => m.DosageForm)
           .IsRequired()
           .HasMaxLength(200);

        // Индекс для поиска по названию препарата
        builder.HasIndex(m => m.Name);

        // Уникальный индекс по названию и дозировке
        builder.HasIndex(m => new
            {
                m.Name,
                m.Dose,
            })
           .IsUnique();
    }
}