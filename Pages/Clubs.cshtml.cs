using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Net.Http.Json;
using App_FrontEnd.Models;

namespace App_FrontEnd.Pages;

public class ClubsModel : PageModel
{
    public List<ClubItem> Clubs { get; set; } = new();
    public PagerModel Pager { get; set; } = new();
    public string SearchQuery { get; set; } = "";
    private readonly IConfiguration _configuration;

    public ClubsModel(IConfiguration configuration)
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
            var countResp = await client.GetFromJsonAsync<CountResp>($"clubs?countOnly=true{(string.IsNullOrEmpty(SearchQuery) ? "" : $"&q={Uri.EscapeDataString(SearchQuery)}")}");
            totalCount = countResp?.count ?? 0;
        }
        else
        {
            // For subsequent pages, we don't have an easy total count without scanning
            // This is a limitation of continuation tokens - we can show "Next" but not total pages
            // We'll rely on the API returning continuationToken when more pages exist
            totalCount = page * pageSize; // Placeholder, will be adjusted if we have NextContinuationToken
        }

        // Get paged items - API returns {count, items, continuationToken?}
        var pagedResp = await client.GetFromJsonAsync<PagedResponse<ClubItem>>($"clubs?{queryString}");
        Clubs = pagedResp?.items ?? new List<ClubItem>();
        var nextContinuationToken = pagedResp?.continuationToken;

        // If we have a nextContinuationToken but no totalCount, estimate total pages
        var hasMorePages = !string.IsNullOrEmpty(nextContinuationToken);

        Pager = new PagerModel
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = hasMorePages && totalCount == 0 ? (page + 1) * pageSize : totalCount,
            SearchQuery = SearchQuery,
            PageName = "Clubs",
            ContinuationToken = continuationToken,
            NextContinuationToken = nextContinuationToken
        };
    }
}
