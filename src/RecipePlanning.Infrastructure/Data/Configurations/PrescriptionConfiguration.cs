namespace RecipePlanning.Infrastructure.Data.Configurations;

/// <summary>
///     Конфигурация для сущности Prescription
/// </summary>
public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
{
    public void Configure(EntityTypeBuilder<Prescription> builder)
    {
        builder.ToTable("Prescriptions");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedOnAdd();

        builder.Property(p => p.PrescriptionNumber)
           .IsRequired()
           .HasMaxLength(100);

        builder.Property(p => p.PrescriptionDate)
           .HasColumnType("timestamp with time zone");

        builder.Property(p => p.ExpirationPeriod);

        builder.Property(p => p.IsRealised)
           .IsRequired();

        builder.Property(p => p.ReleaseDate)
           .HasColumnType("timestamp with time zone");

        builder.Property(p => p.IsRevoked)
           .IsRequired();

        builder.Property(p => p.IsDeleted)
           .IsRequired();

        builder.Property(p => p.PackCount);

        builder.Property(p => p.PackNumber);

        // Внешние ключи
        builder.HasOne(p => p.Patient)
           .WithMany(p => p.Prescriptions)
           .HasForeignKey(p => p.PatientId)
           .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Medication)
           .WithMany(m => m.Prescriptions)
           .HasForeignKey(p => p.MedicationId)
           .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Doctor)
           .WithMany(d => d.Prescriptions)
           .HasForeignKey(p => p.DoctorId)
           .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(p => p.Privilege)
           .WithMany(p => p.Prescriptions)
           .HasForeignKey(p => p.PrivilegeId)
           .OnDelete(DeleteBehavior.SetNull);

        // Индексы
        builder.HasIndex(p => p.PrescriptionNumber)
           .IsUnique();

        builder.HasIndex(p => p.PatientId);

        builder.HasIndex(p => p.MedicationId);

        builder.HasIndex(p => p.IsRealised);

        builder.HasIndex(p => p.IsRevoked);

        builder.HasIndex(p => p.IsDeleted);

        builder.HasIndex(p => p.ReleaseDate);
    }
}