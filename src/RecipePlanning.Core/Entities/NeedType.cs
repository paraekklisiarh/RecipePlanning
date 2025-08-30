namespace RecipePlanning.Core.Entities;

/// <summary>
///     Тип потребности пациента в препарате
/// </summary>
public enum NeedType
{
    /// <summary>
    ///     N раз в сутки
    /// </summary>
    Daily,

    /// <summary>
    ///     Раз в N дней
    /// </summary>
    Interval,
}