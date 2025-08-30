namespace RecipePlanning.Services.Mappers;

/// <summary>
///     Маппер для работы с обеспеченностью
/// </summary>
[Mapper]
public partial class CoverageMapper
{
    /// <summary>
    ///     Маппинг CoveragePeriod в CoveragePeriodDto
    /// </summary>
    [MapProperty(nameof(CoveragePeriod.Patient), nameof(CoveragePeriodDto.Patient), Use = nameof(MapPatientToDto))]
    [MapProperty(nameof(CoveragePeriod.Medication), nameof(CoveragePeriodDto.Medication), Use = nameof(MapMedicationToDto))]
    [MapProperty(nameof(CoveragePeriod.Prescription), nameof(CoveragePeriodDto.Prescription), Use = nameof(MapPrescriptionToDto))]
    public partial CoveragePeriodDto ToDto(CoveragePeriod entity);

    /// <summary>
    ///     Маппинг Patient в PatientDto
    /// </summary>
    private static PatientDto MapPatientToDto(Patient patient) => new()
    {
        Id = patient.Id,
        FullName = patient.FullName,
        CardNumber = patient.CardNumber,
        PrescriptionsCount = patient.Prescriptions.Count,
        MedicationNeedsCount = patient.MedicationNeeds.Count,
        Privileges = new List<PatientPrivilegeDto>(),
    };

    /// <summary>
    ///     Маппинг Medication в MedicationDto
    /// </summary>
    private static MedicationDto MapMedicationToDto(Medication medication) => new()
    {
        Id = medication.Id,
        Name = medication.Name,
        Dose = medication.Dose,
        DosageForm = medication.DosageForm,
        PrescriptionsCount = medication.Prescriptions.Count,
    };

    /// <summary>
    ///     Маппинг Prescription в PrescriptionDto (упрощенная версия)
    /// </summary>
    private static PrescriptionDto MapPrescriptionToDto(Prescription prescription) => new()
    {
        Id = prescription.Id,
        PrescriptionNumber = prescription.PrescriptionNumber,
        PrescriptionDate = prescription.PrescriptionDate ?? DateTime.MinValue,
        ExpirationPeriod = prescription.ExpirationPeriod ?? 0,
        IsRealised = prescription.IsRealised,
        ReleaseDate = prescription.ReleaseDate,
        IsRevoked = prescription.IsRevoked,
        IsDeleted = prescription.IsDeleted,
        PackCount = prescription.PackCount ?? 0,
        PackNumber = prescription.PackNumber ?? 0,
        Patient = new PatientDto
        {
            Id = prescription.Patient.Id,
            FullName = prescription.Patient.FullName,
            CardNumber = prescription.Patient.CardNumber,
            PrescriptionsCount = prescription.Patient.Prescriptions.Count,
            MedicationNeedsCount = prescription.Patient.MedicationNeeds.Count,
            Privileges = new List<PatientPrivilegeDto>(),
        },
        Medication = new MedicationDto
        {
            Id = prescription.Medication.Id,
            Name = prescription.Medication.Name,
            Dose = prescription.Medication.Dose,
            DosageForm = prescription.Medication.DosageForm,
            PrescriptionsCount = prescription.Medication.Prescriptions.Count,
        },
        Doctor = prescription.Doctor != null ? new DoctorDto
        {
            Id = prescription.Doctor.Id,
            FullName = prescription.Doctor.FullName,
        } : new DoctorDto
        {
            Id = Guid.Empty,
            FullName = string.Empty,
        },
        Privilege = prescription.Privilege != null ? new PrivilegeDto
        {
            Id = prescription.Privilege.Id,
            PrivilegeType = prescription.Privilege.PrivilegeType.ToString(),
            CategoryCode = prescription.Privilege.CategoryCode,
        } : new PrivilegeDto
        {
            Id = Guid.Empty,
            PrivilegeType = string.Empty,
            CategoryCode = string.Empty,
        },
    };
}
