namespace RecipePlanning.Core.Entities;

/// <summary>
///     Пациент - основная сущность системы
/// </summary>
public class Patient
{
    /// <summary>
    ///     Уникальный идентификатор пациента
    /// </summary>
    public Guid Id { get; private init; }

    /// <summary>
    ///     ФИО пациента (PAT_FIO)
    /// </summary>
    public string FullName { get; private init; } = string.Empty;

    /// <summary>
    ///     Номер карты пациента (CARD_NUMB)
    /// </summary>
    public string CardNumber { get; private init; } = string.Empty;

    /// <summary>
    ///     Рецепты пациента
    /// </summary>
    public ICollection<Prescription> Prescriptions { get; private init; }

    /// <summary>
    ///     Потребности пациента в препаратах
    /// </summary>
    public ICollection<PatientMedicationNeed> MedicationNeeds { get; private init; }

    /// <summary>
    ///     Конструктор для создания пациента
    /// </summary>
    /// <param name="fullName">ФИО пациента</param>
    /// <param name="cardNumber">Номер карты пациента</param>
    public Patient(string fullName, string cardNumber)
    {
        Id = Guid.NewGuid();
        FullName = fullName;
        CardNumber = cardNumber;
        Prescriptions = new List<Prescription>();
        MedicationNeeds = new List<PatientMedicationNeed>();
    }

    /// <summary>
    ///     Конструктор для Entity Framework
    /// </summary>
    private Patient()
    {
        Prescriptions = new List<Prescription>();
        MedicationNeeds = new List<PatientMedicationNeed>();
    }
}