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

    [BindProperty(SupportsGet = true, Name = "q")]
    public string? SearchQueryParam { get; set; }

    public async Task OnGetAsync(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? q = null,
        [FromQuery] string? continuationToken = null)
    {
        SearchQuery = q ?? SearchQueryParam ?? "";

        // Validate pagination parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 1;
        if (pageSize > 100) pageSize = 100;

        var baseUrl = _configuration["ApiBaseUrl"]!;
        using var client = new HttpClient();
        client.BaseAddress = new Uri(baseUrl + "/");

        // Build query string
        var queryParts = new List<string>();
        if (!string.IsNullOrEmpty(continuationToken))
        {
            queryParts.Add($"continuationToken={Uri.EscapeDataString(continuationToken)}");
        }
        else
        {
            queryParts.Add($"page={page}");
        }
        queryParts.Add($"pageSize={pageSize}");
        if (!string.IsNullOrEmpty(SearchQuery))
            queryParts.Add($"q={Uri.EscapeDataString(SearchQuery)}");

        var queryString = string.Join("&", queryParts);

        // Get total count (only on page 1 without continuation token)
        int totalCount = 0;
        if (string.IsNullOrEmpty(continuationToken) && page == 1)
        {
            var countResp = await client.GetFromJsonAsync<CountResp>($"cars?countOnly=true{(string.IsNullOrEmpty(SearchQuery) ? "" : $"&q={Uri.EscapeDataString(SearchQuery)}")}");
            totalCount = countResp?.count ?? 0;
        }
        else
        {
            totalCount = page * pageSize;
        }

        // Get paged items - API returns {count, items, continuationToken?}
        var pagedResp = await client.GetFromJsonAsync<PagedResponse<CarItem>>($"cars?{queryString}");
        Cars = pagedResp?.items ?? new List<CarItem>();
        var nextContinuationToken = pagedResp?.continuationToken;

        var hasMorePages = !string.IsNullOrEmpty(nextContinuationToken);

        Pager = new PagerModel
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = hasMorePages && totalCount == 0 ? (page + 1) * pageSize : totalCount,
            SearchQuery = SearchQuery,
            PageName = "Cars",
            ContinuationToken = continuationToken,
            NextContinuationToken = nextContinuationToken
        };
    }
}
