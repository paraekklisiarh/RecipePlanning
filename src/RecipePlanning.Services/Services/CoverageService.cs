namespace RecipePlanning.Services.Services;

public class CoverageService : ICoverageService
{
    private readonly IRecipePlanningDbContext _context;
    private readonly ILogger<CoverageService> _logger;

    public CoverageService(IRecipePlanningDbContext context, ILogger<CoverageService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PatientCoverageReportDto> GetPatientCoverageReportAsync(Guid patientId)
    {
        // TODO: Реализовать получение отчета по обеспеченности пациента
        throw new NotImplementedException();
    }

    public async Task CalculateCoverageForAllPatientsAsync()
    {
        // TODO: Реализовать расчет обеспеченности для всех пациентов
        throw new NotImplementedException();
    }

    public async Task CalculateCoverageForPatientAsync(Guid patientId)
    {
        // TODO: Реализовать расчет обеспеченности для пациента
        throw new NotImplementedException();
    }

    public async Task<List<CoveragePeriodDto>> GetPatientMedicationCoverageAsync(Guid patientId, Guid medicationId)
    {
        // TODO: Реализовать получение обеспеченности по препарату
        throw new NotImplementedException();
    }
}
