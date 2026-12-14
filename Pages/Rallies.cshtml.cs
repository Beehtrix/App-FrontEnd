using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System;
using App_FrontEnd.Helpers;
using App_FrontEnd.Models;

namespace App_FrontEnd.Pages;

public class RallyItem
{
    public int Year { get; set; }
    public string EventName { get; set; } = "";
    public string RowKey { get; set; } = "";
    public double CompetitiveDistanceKm { get; set; }
    public string DistanceUnit { get; set; } = "";
    public string FormattedDistance => DistanceUnits.Format(CompetitiveDistanceKm, DistanceUnit);
    public string? Country { get; set; }
    public string? Region { get; set; }
    public string? FlagCode { get; set; }
}

public class RalliesModel : PageModel
{
    public System.Collections.Generic.List<RallyItem> Rallies { get; set; } = new();
    public PagerModel Pager { get; set; } = new();
    public string SearchQuery { get; set; } = "";

    [BindProperty(SupportsGet = true, Name = "q")]
    public string? SearchQueryParam { get; set; }

    private readonly IConfiguration _configuration;

    public RalliesModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task OnGetAsync(
        [FromQuery] string? q = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? continuationToken = null)
    {
        SearchQuery = q ?? SearchQueryParam ?? "";

        // Validate pagination parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 1;
        if (pageSize > 100) pageSize = 100;

        var baseUrl = _configuration["ApiBaseUrl"]!;
        using var c = new HttpClient();
        c.BaseAddress = new Uri(baseUrl + "/");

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
            var countResp = await c.GetFromJsonAsync<CountResp>($"rallies?countOnly=true{(string.IsNullOrEmpty(SearchQuery) ? "" : $"&q={Uri.EscapeDataString(SearchQuery)}")}");
            totalCount = countResp?.count ?? 0;
        }
        else
        {
            totalCount = page * pageSize;
        }

        // Get paged items - API returns {count, items, continuationToken?}
        var pagedResp = await c.GetFromJsonAsync<PagedResponse<RallyItem>>($"rallies?{queryString}");
        Rallies = pagedResp?.items ?? new System.Collections.Generic.List<RallyItem>();
        var nextContinuationToken = pagedResp?.continuationToken;

        var hasMorePages = !string.IsNullOrEmpty(nextContinuationToken);

        Pager = new PagerModel
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = hasMorePages && totalCount == 0 ? (page + 1) * pageSize : totalCount,
            SearchQuery = SearchQuery,
            PageName = "Rallies",
            ContinuationToken = continuationToken,
            NextContinuationToken = nextContinuationToken
        };
    }
}
