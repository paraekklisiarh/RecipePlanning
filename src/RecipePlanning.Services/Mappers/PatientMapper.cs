namespace RecipePlanning.Services.Mappers;

/// <summary>
///     Маппер для работы с пациентами
/// </summary>
[Mapper]
public partial class PatientMapper
{
    /// <summary>
    ///     Маппинг Patient в PatientDto
    /// </summary>
    [MapProperty(nameof(Patient.Prescriptions), nameof(PatientDto.PrescriptionsCount), Use = nameof(GetPrescriptionsCount))]
    [MapProperty(nameof(Patient.MedicationNeeds), nameof(PatientDto.MedicationNeedsCount), Use = nameof(GetMedicationNeedsCount))]
    [MapProperty(nameof(Patient.Prescriptions), nameof(PatientDto.Privileges), Use = nameof(GetEmptyPrivileges))]
    public partial PatientDto ToDto(Patient entity);

    /// <summary>
    ///     Маппинг CreatePatientDto в Patient
    /// </summary>
    public Patient ToEntity(CreatePatientDto dto) => new Patient(dto.FullName, dto.CardNumber);

    /// <summary>
    ///     Получить количество рецептов
    /// </summary>
    private static int GetPrescriptionsCount(ICollection<Prescription> prescriptions) => prescriptions.Count;

    /// <summary>
    ///     Получить количество потребностей в препаратах
    /// </summary>
    private static int GetMedicationNeedsCount(ICollection<PatientMedicationNeed> medicationNeeds) => medicationNeeds.Count;

    /// <summary>
    ///     Получить пустой список льгот (будет заполнен вручную в сервисе)
    /// </summary>
    private static List<PatientPrivilegeDto> GetEmptyPrivileges(ICollection<Prescription> prescriptions) => new();
}
