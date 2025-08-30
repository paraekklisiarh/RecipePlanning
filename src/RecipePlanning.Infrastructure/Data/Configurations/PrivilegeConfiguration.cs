namespace RecipePlanning.Infrastructure.Data.Configurations;

/// <summary>
///     Конфигурация для сущности Privilege
/// </summary>
public class PrivilegeConfiguration : IEntityTypeConfiguration<Privilege>
{
    public void Configure(EntityTypeBuilder<Privilege> builder)
    {
        builder.ToTable("Privileges");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedOnAdd();

        builder.Property(p => p.PrivilegeType)
           .IsRequired()
           .HasConversion<string>();

        builder.Property(p => p.CategoryCode)
           .IsRequired()
           .HasMaxLength(50);

        // Индекс для поиска по типу льготы
        builder.HasIndex(p => p.PrivilegeType);

        // Индекс для поиска по коду категории
        builder.HasIndex(p => p.CategoryCode);

        // Уникальный индекс по типу и коду категории
        builder.HasIndex(p => new
            {
                p.PrivilegeType,
                p.CategoryCode,
            })
           .IsUnique();
    }
}