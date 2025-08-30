namespace RecipePlanning.Core.Entities;

/// <summary>
///     Лекарственный препарат
/// </summary>
public class Medication
{
    /// <summary>
    ///     Уникальный идентификатор препарата
    /// </summary>
    public Guid Id { get; private init; }

    /// <summary>
    ///     Наименование лекарственного препарата (MED_NAME)
    /// </summary>
    public string Name { get; private init; } = string.Empty;

    /// <summary>
    ///     Дозировка лекарственного препарата (DOSE)
    /// </summary>
    public string Dose { get; private init; } = string.Empty;

    /// <summary>
    ///     Наименование лекарственной формы (MF_NAME)
    /// </summary>
    public string DosageForm { get; private init; } = string.Empty;

    /// <summary>
    ///     Рецепты с данным препаратом
    /// </summary>
    public ICollection<Prescription> Prescriptions { get; private init; }

    /// <summary>
    ///     Потребности пациентов в данном препарате
    /// </summary>
    public ICollection<PatientMedicationNeed> PatientNeeds { get; private init; }

    /// <summary>
    ///     Конструктор для создания препарата
    /// </summary>
    /// <param name="name">Наименование препарата</param>
    /// <param name="dose">Дозировка</param>
    /// <param name="dosageForm">Лекарственная форма</param>
    public Medication(string name, string dose, string dosageForm)
    {
        Id = Guid.NewGuid();
        Name = name;
        Dose = dose;
        DosageForm = dosageForm;
        Prescriptions = new List<Prescription>();
        PatientNeeds = new List<PatientMedicationNeed>();
    }

    /// <summary>
    ///     Конструктор для Entity Framework
    /// </summary>
    private Medication()
    {
        Prescriptions = new List<Prescription>();
        PatientNeeds = new List<PatientMedicationNeed>();
    }
}