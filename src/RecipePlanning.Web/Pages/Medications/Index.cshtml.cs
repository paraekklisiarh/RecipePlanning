namespace RecipePlanning.Web.Pages.Medications;

public class IndexModel : PageModel
{
    private readonly IMedicationService _medicationService;
    private readonly ILogger<IndexModel> _logger;

    public List<MedicationDto> Medications { get; set; } = new();
    public PaginationDto Pagination { get; set; } = new();
    public MedicationSearchDto SearchDto { get; set; } = new();
    public int MedicationsCount { get; set; }

    public IndexModel(IMedicationService medicationService, ILogger<IndexModel> logger)
    {
        _medicationService = medicationService;
        _logger = logger;
    }

    public async Task OnGetAsync(string? searchTerm, int page = 1, int pageSize = 10)
    {
        SearchDto = new MedicationSearchDto
        {
            SearchTerm = searchTerm ?? string.Empty,
            Page = page,
            PageSize = pageSize,
        };

        try
        {
            PaginatedResultDto<MedicationDto> result = await _medicationService.SearchMedicationsAsync(SearchDto);
            Medications = result.Items.ToList();
            Pagination = result.Pagination;
            MedicationsCount = result.Pagination.TotalCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при загрузке списка препаратов");
            // В случае ошибки показываем пустой список
            Medications = new List<MedicationDto>();
            Pagination = new PaginationDto();
            MedicationsCount = 0;
        }
    }

    /// <summary>
    ///     Изменение размера страницы
    /// </summary>
    public async Task<IActionResult> OnPostChangePageSizeAsync(int pageSize)
    {
        try
        {
            SearchDto = new MedicationSearchDto
            {
                SearchTerm = Request.Query["searchTerm"].ToString(),
                Page = 1, // Возвращаемся на первую страницу при изменении размера
                PageSize = pageSize,
            };

            PaginatedResultDto<MedicationDto> result = await _medicationService.SearchMedicationsAsync(SearchDto);
            Medications = result.Items.ToList();
            Pagination = result.Pagination;
            MedicationsCount = result.Pagination.TotalCount;

            return Page();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при изменении размера страницы");

            return Page();
        }
    }
}