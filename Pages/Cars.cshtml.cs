using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Globalization;
using App_FrontEnd.Models;

namespace App_FrontEnd.Pages;

public class CarsModel : PageModel
{
    private readonly IConfiguration _configuration;

    public CarsModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public static string LogoKey(string make)
    {
        if (string.IsNullOrEmpty(make)) return "";
        var normalized = make.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
    }

    public List<CarItem> Cars { get; set; } = new();
    public PagerModel Pager { get; set; } = new();
    public string SearchQuery { get; set; } = "";

    [BindProperty(SupportsGet = true, Name = "p")]
    public int PageParam { get; set; } = 1;

    [BindProperty(SupportsGet = true, Name = "q")]
    public string? SearchQueryParam { get; set; }

    public async Task OnGetAsync(string? q = null, int page = 1, int pageSize = 20)
    {
        SearchQuery = q ?? SearchQueryParam ?? "";

        // Validate pagination parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 1;
        if (pageSize > 100) pageSize = 100;

        var baseUrl = _configuration["ApiBaseUrl"]!;
        using var client = new HttpClient();
        client.BaseAddress = new Uri(baseUrl + "/");

        // Get total count
        var countResp = await client.GetFromJsonAsync<CountResp>($"cars?countOnly=true{(string.IsNullOrEmpty(SearchQuery) ? "" : $"&q={Uri.EscapeDataString(SearchQuery)}")}");
        var totalCount = countResp?.count ?? 0;

        // Get paged items - API returns {count, items}
        var pagedResp = await client.GetFromJsonAsync<PagedResponse<CarItem>>($"cars?page={page}&pageSize={pageSize}{(string.IsNullOrEmpty(SearchQuery) ? "" : $"&q={Uri.EscapeDataString(SearchQuery)}")}");
        Cars = pagedResp?.items ?? new List<CarItem>();

        Pager = new PagerModel
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            SearchQuery = SearchQuery,
            PageName = "Cars"
        };
    }
}
