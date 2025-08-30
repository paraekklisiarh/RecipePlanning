namespace RecipePlanning.Services.Services;

public class PatientService : IPatientService
{
    private readonly IRecipePlanningDbContext _context;
    private readonly ILogger<PatientService> _logger;

    public PatientService(IRecipePlanningDbContext context, ILogger<PatientService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PaginatedResultDto<PatientDto>> SearchPatientsAsync(PatientSearchDto searchDto)
    {
        // TODO: Реализовать поиск пациентов
        throw new NotImplementedException();
    }

    public async Task<PatientDto?> GetPatientByIdAsync(Guid id)
    {
        // TODO: Реализовать получение пациента по ID
        throw new NotImplementedException();
    }

    public async Task<PatientDto> CreatePatientAsync(CreatePatientDto createDto)
    {
        // TODO: Реализовать создание пациента
        throw new NotImplementedException();
    }

    public async Task<bool> DeletePatientAsync(Guid id)
    {
        // TODO: Реализовать удаление пациента
        throw new NotImplementedException();
    }
}
