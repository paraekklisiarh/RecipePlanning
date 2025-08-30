namespace RecipePlanning.Services.Mappers;

/// <summary>
///     Маппер для работы с потребностями пациентов в препаратах
/// </summary>
[Mapper]
public partial class PatientMedicationNeedMapper
{
    /// <summary>
    ///     Маппинг PatientMedicationNeed в PatientMedicationNeedDto
    /// </summary>
    [MapProperty(nameof(PatientMedicationNeed.Patient), nameof(PatientMedicationNeedDto.Patient), Use = nameof(MapPatientToDto))]
    [MapProperty(nameof(PatientMedicationNeed.Medication), nameof(PatientMedicationNeedDto.Medication), Use = nameof(MapMedicationToDto))]
    public partial PatientMedicationNeedDto ToDto(PatientMedicationNeed entity);

    /// <summary>
    ///     Маппинг CreatePatientMedicationNeedDto в PatientMedicationNeed
    /// </summary>
    public partial PatientMedicationNeed ToEntity(CreatePatientMedicationNeedDto dto);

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
}
