using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Net.Http.Json;
using App_FrontEnd.Helpers;
using App_FrontEnd.Models;

namespace App_FrontEnd.Pages;

public class DriversModel : PageModel
{
    public List<PersonItem> People { get; set; } = new();
    public PagerModel Pager { get; set; } = new();
    public string SearchQuery { get; set; } = "";
    private readonly IConfiguration _configuration;

    public DriversModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task OnGetAsync(
        [FromQuery] string? q = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? continuationToken = null)
    {
        SearchQuery = q ?? "";

        // Validate pagination parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 1;
        if (pageSize > 100) pageSize = 100;

        var baseUrl = _configuration["ApiBaseUrl"]!;
        using var client = new HttpClient();
        client.BaseAddress = new Uri(baseUrl + "/");

        // Build query string
        var queryParts = new List<string> { "type=driver" };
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
            var countResp = await client.GetFromJsonAsync<CountResp>($"people?type=driver&countOnly=true{(string.IsNullOrEmpty(SearchQuery) ? "" : $"&q={Uri.EscapeDataString(SearchQuery)}")}");
            totalCount = countResp?.count ?? 0;
        }
        else
        {
            totalCount = page * pageSize;
        }

        // Get paged items
        var resp = await client.GetFromJsonAsync<PeopleResp>($"people?{queryString}") ?? new();
        People = resp?.items ?? new();
        var nextContinuationToken = resp?.continuationToken;

        var hasMorePages = !string.IsNullOrEmpty(nextContinuationToken);

        Pager = new PagerModel
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = hasMorePages && totalCount == 0 ? (page + 1) * pageSize : totalCount,
            SearchQuery = SearchQuery,
            PageName = "Drivers",
            ContinuationToken = continuationToken,
            NextContinuationToken = nextContinuationToken
        };
    }
}
