namespace RecipePlanning.Core.Entities;

/// <summary>
///     Врач - специалист, выписывающий рецепты
/// </summary>
public class Doctor
{
    /// <summary>
    ///     Уникальный идентификатор врача
    /// </summary>
    public Guid Id { get; private init; }

    /// <summary>
    ///     ФИО врача (EMP_FIO)
    /// </summary>
    public string FullName { get; private init; } = string.Empty;

    /// <summary>
    ///     Рецепты, выписанные врачом
    /// </summary>
    public ICollection<Prescription> Prescriptions { get; private init; } = new List<Prescription>();

    /// <summary>
    ///     Конструктор для создания врача
    /// </summary>
    /// <param name="fullName">ФИО врача</param>
    public Doctor(string fullName)
    {
        Id = Guid.NewGuid();
        FullName = fullName;
        Prescriptions = new List<Prescription>();
    }

    /// <summary>
    ///     Конструктор для Entity Framework
    /// </summary>
    private Doctor()
    {
    }
}