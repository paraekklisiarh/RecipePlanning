namespace RecipePlanning.Infrastructure.Data.Configurations;

/// <summary>
///     Конфигурация для сущности Patient
/// </summary>
public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedOnAdd();

        builder.Property(p => p.FullName)
           .IsRequired()
           .HasMaxLength(255);

        builder.Property(p => p.CardNumber)
           .IsRequired()
           .HasMaxLength(50);

        // Индекс для быстрого поиска по номеру карты
        builder.HasIndex(p => p.CardNumber)
           .IsUnique();

        // Индекс для поиска по ФИО
        builder.HasIndex(p => p.FullName);
    }
}