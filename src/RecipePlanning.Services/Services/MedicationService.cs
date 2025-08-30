namespace RecipePlanning.Services.Services;

public class MedicationService : IMedicationService
{
    private readonly IRecipePlanningDbContext _context;
    private readonly ILogger<MedicationService> _logger;

    public MedicationService(IRecipePlanningDbContext context, ILogger<MedicationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PaginatedResultDto<MedicationDto>> SearchMedicationsAsync(MedicationSearchDto searchDto)
    {
        // TODO: Реализовать поиск препаратов
        throw new NotImplementedException();
    }

    public async Task<MedicationDto?> GetMedicationByIdAsync(Guid id)
    {
        // TODO: Реализовать получение препарата по ID
        throw new NotImplementedException();
    }
}
