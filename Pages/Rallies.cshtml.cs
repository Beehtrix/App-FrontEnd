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

    [BindProperty(SupportsGet = true, Name = "page")]
    public int PageParam { get; set; }

    [BindProperty(SupportsGet = true, Name = "q")]
    public string? SearchQueryParam { get; set; }

    private readonly IConfiguration _configuration;

    public RalliesModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task OnGetAsync(string? q = null, int page = 1, int pageSize = 20)
    {
        SearchQuery = q ?? SearchQueryParam ?? "";

        // Validate pagination parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 1;
        if (pageSize > 100) pageSize = 100;

        var baseUrl = _configuration["ApiBaseUrl"]!;
        using var c = new HttpClient();
        c.BaseAddress = new Uri(baseUrl + "/");

        // Get total count
        var countResp = await c.GetFromJsonAsync<CountResp>($"rallies?countOnly=true{(string.IsNullOrEmpty(SearchQuery) ? "" : $"&q={Uri.EscapeDataString(SearchQuery)}")}");
        var totalCount = countResp?.count ?? 0;

        // Get paged items - API returns {count, items}
        var pagedResp = await c.GetFromJsonAsync<PagedResponse<RallyItem>>($"rallies?page={page}&pageSize={pageSize}{(string.IsNullOrEmpty(SearchQuery) ? "" : $"&q={Uri.EscapeDataString(SearchQuery)}")}");
        Rallies = pagedResp?.items ?? new System.Collections.Generic.List<RallyItem>();

        Pager = new PagerModel
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            SearchQuery = SearchQuery,
            PageName = "Rallies"
        };
    }
}
