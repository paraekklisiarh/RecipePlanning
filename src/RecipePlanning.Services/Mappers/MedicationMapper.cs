namespace RecipePlanning.Services.Mappers;

/// <summary>
///     Маппер для работы с препаратами
/// </summary>
[Mapper]
public partial class MedicationMapper
{
    /// <summary>
    ///     Маппинг Medication в MedicationDto
    /// </summary>
    [MapProperty(nameof(Medication.Prescriptions), nameof(MedicationDto.PrescriptionsCount), Use = nameof(GetPrescriptionsCount))]
    [MapperIgnoreSource(nameof(Medication.PatientNeeds))]
    public partial MedicationDto ToDto(Medication entity);

    /// <summary>
    ///     Получить количество рецептов
    /// </summary>
    private static int GetPrescriptionsCount(ICollection<Prescription> prescriptions) => prescriptions.Count;
}
