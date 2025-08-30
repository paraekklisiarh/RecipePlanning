using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecipePlanning.Core.DTOs;
using RecipePlanning.Services.Interfaces;

namespace RecipePlanning.Web.Pages.Medications;

public class IndexModel : PageModel
{
    private readonly IMedicationService _medicationService;

    public IndexModel(IMedicationService medicationService)
    {
        _medicationService = medicationService;
    }

    public List<MedicationDto> Medications { get; set; } = new();
    public PaginationDto Pagination { get; set; } = new();
    public MedicationSearchDto SearchDto { get; set; } = new();
    public int MedicationsCount { get; set; }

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
            var result = await _medicationService.SearchMedicationsAsync(SearchDto);
            Medications = result.Items.ToList();
            Pagination = result.Pagination;
            MedicationsCount = result.Pagination.TotalCount;
        }
        catch (Exception)
        {
            // В случае ошибки показываем пустой список
            Medications = new List<MedicationDto>();
            Pagination = new PaginationDto();
            MedicationsCount = 0;
        }
    }
}
