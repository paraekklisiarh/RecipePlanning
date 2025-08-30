namespace RecipePlanning.Services.Services;

public class PatientMedicationNeedService : IPatientMedicationNeedService
{
    private readonly IRecipePlanningDbContext _context;
    private readonly ILogger<PatientMedicationNeedService> _logger;

    public PatientMedicationNeedService(IRecipePlanningDbContext context, ILogger<PatientMedicationNeedService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<PatientMedicationNeedDto>> GetPatientNeedsAsync(Guid patientId)
    {
        // TODO: Реализовать получение потребностей пациента
        throw new NotImplementedException();
    }

    public Task<PatientMedicationNeedDto?> GetPatientNeedByIdAsync(Guid patientId, Guid needId) =>
        throw new NotImplementedException();

    public async Task<PatientMedicationNeedDto> CreatePatientNeedAsync(CreatePatientMedicationNeedDto createDto)
    {
        // TODO: Реализовать создание потребности
        throw new NotImplementedException();
    }

    public Task<PatientMedicationNeedDto?> UpdatePatientNeedAsync(Guid patientId, Guid needId, UpdatePatientMedicationNeedDto updateDto) =>
        throw new NotImplementedException();

    public Task<bool> DeletePatientNeedAsync(Guid patientId, Guid needId) =>
        throw new NotImplementedException();
}
