namespace RecipePlanning.Core.Entities;

/// <summary>
///     Льгота - категория льготного обеспечения
/// </summary>
public class Privilege
{
    /// <summary>
    ///     Уникальный идентификатор льготы
    /// </summary>
    public Guid Id { get; private init; }

    /// <summary>
    ///     Тип льготы (PRIV_TYPE)
    /// </summary>
    public PrivilegeType PrivilegeType { get; private init; }

    /// <summary>
    ///     Код категории льготы (CAT_PRIV)
    /// </summary>
    public string CategoryCode { get; private init; }

    /// <summary>
    ///     Рецепты по данной льготе
    /// </summary>
    public ICollection<Prescription> Prescriptions { get; private init; } = new List<Prescription>();

    /// <summary>
    ///     Конструктор для создания льготы
    /// </summary>
    /// <param name="privilegeType">Тип льготы</param>
    /// <param name="categoryCode">Код категории льготы</param>
    public Privilege(PrivilegeType privilegeType, string categoryCode)
    {
        Id = Guid.NewGuid();
        PrivilegeType = privilegeType;
        CategoryCode = categoryCode;
        Prescriptions = new List<Prescription>();
    }

    /// <summary>
    ///     Конструктор для Entity Framework
    /// </summary>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private Privilege()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    {
    }
}

/// <summary>
///     Тип льготы
/// </summary>
public enum PrivilegeType
{
    /// <summary>
    ///     Федеральная льгота
    /// </summary>
    Federal,

    /// <summary>
    ///     Региональная льгота
    /// </summary>
    Regional,
}