namespace RecipePlanning.Infrastructure.Data.Configurations;

/// <summary>
///     Конфигурация для сущности Doctor
/// </summary>
public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.ToTable("Doctors");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedOnAdd();

        builder.Property(d => d.FullName)
           .IsRequired()
           .HasMaxLength(255);

        // Индекс для поиска по ФИО врача
        builder.HasIndex(d => d.FullName);

        // Уникальный индекс по ФИО
        builder.HasIndex(d => d.FullName)
           .IsUnique();
    }
}