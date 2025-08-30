namespace RecipePlanning.Core.Entities;

/// <summary>
///     Рецепт - документ на получение лекарственного препарата
/// </summary>
public class Prescription
{
    /// <summary>
    ///     Уникальный идентификатор рецепта
    /// </summary>
    public Guid Id { get; private init; }

    /// <summary>
    ///     Номер рецепта (REC_NUMB)
    /// </summary>
    public string PrescriptionNumber { get; private init; } = string.Empty;

    /// <summary>
    ///     Дата выдачи рецепта (REC_DATE)
    /// </summary>
    public DateTime? PrescriptionDate { get; private init; }

    /// <summary>
    ///     Срок действия рецепта (REC_EXPPERIOD)
    /// </summary>
    public int? ExpirationPeriod { get; private init; }

    /// <summary>
    ///     Признак выдачи препарата аптекой (IS_REALISED)
    /// </summary>
    public bool IsRealised { get; private init; }

    /// <summary>
    ///     Дата выдачи препарата в аптеке (RELEASE_DATE)
    /// </summary>
    public DateTime? ReleaseDate { get; private init; }

    /// <summary>
    ///     Признак отмены рецепта (IS_REVOKED)
    /// </summary>
    public bool IsRevoked { get; private init; }

    /// <summary>
    ///     Признак удаления рецепта (IS_DELETE)
    /// </summary>
    public bool IsDeleted { get; private init; }

    /// <summary>
    ///     Количество единиц лекарственного препарата (PACK_COUNT)
    /// </summary>
    public decimal? PackCount { get; private init; }

    /// <summary>
    ///     Количество упаковок (PACK_NUMB)
    /// </summary>
    public int? PackNumber { get; private init; }

    /// <summary>
    ///     Идентификатор пациента
    /// </summary>
    public Guid PatientId { get; private init; }

    /// <summary>
    ///     Идентификатор препарата
    /// </summary>
    public Guid MedicationId { get; private init; }

    /// <summary>
    ///     Идентификатор врача
    /// </summary>
    public Guid? DoctorId { get; private init; }

    /// <summary>
    ///     Идентификатор льготы
    /// </summary>
    public Guid? PrivilegeId { get; private init; }

    /// <summary>
    ///     Пациент
    /// </summary>
    public Patient Patient { get; private init; } = null!;

    /// <summary>
    ///     Препарат
    /// </summary>
    public Medication Medication { get; private init; } = null!;

    /// <summary>
    ///     Врач
    /// </summary>
    public Doctor? Doctor { get; private init; }

    /// <summary>
    ///     Льгота
    /// </summary>
    public Privilege? Privilege { get; private init; }

    /// <summary>
    ///     Конструктор для создания рецепта
    /// </summary>
    /// <param name="prescriptionNumber">Номер рецепта</param>
    /// <param name="prescriptionDate">Дата выдачи рецепта</param>
    /// <param name="expirationPeriod">Срок действия рецепта</param>
    /// <param name="isRealised">Признак выдачи препарата</param>
    /// <param name="releaseDate">Дата выдачи препарата</param>
    /// <param name="isRevoked">Признак отмены рецепта</param>
    /// <param name="isDeleted">Признак удаления рецепта</param>
    /// <param name="packCount">Количество единиц препарата</param>
    /// <param name="packNumber">Количество упаковок</param>
    /// <param name="patientId">Идентификатор пациента</param>
    /// <param name="medicationId">Идентификатор препарата</param>
    /// <param name="doctorId">Идентификатор врача</param>
    /// <param name="privilegeId">Идентификатор льготы</param>
    public Prescription(
        string prescriptionNumber,
        DateTime? prescriptionDate = null,
        int? expirationPeriod = null,
        bool isRealised = false,
        DateTime? releaseDate = null,
        bool isRevoked = false,
        bool isDeleted = false,
        decimal? packCount = null,
        int? packNumber = null,
        Guid patientId = default,
        Guid medicationId = default,
        Guid? doctorId = null,
        Guid? privilegeId = null)
    {
        Id = Guid.NewGuid();
        PrescriptionNumber = prescriptionNumber;
        PrescriptionDate = prescriptionDate;
        ExpirationPeriod = expirationPeriod;
        IsRealised = isRealised;
        ReleaseDate = releaseDate;
        IsRevoked = isRevoked;
        IsDeleted = isDeleted;
        PackCount = packCount;
        PackNumber = packNumber;
        PatientId = patientId;
        MedicationId = medicationId;
        DoctorId = doctorId;
        PrivilegeId = privilegeId;
    }

    /// <summary>
    ///     Конструктор для Entity Framework
    /// </summary>
    private Prescription()
    {
    }
}