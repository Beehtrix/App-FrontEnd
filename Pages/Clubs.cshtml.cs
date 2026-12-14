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
        [FromQuery] int pageSize = 20)
    {
        SearchQuery = q ?? "";

        // Validate pagination parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 1;
        if (pageSize > 100) pageSize = 100;

        var baseUrl = _configuration["ApiBaseUrl"]!;
        using var client = new HttpClient();
        client.BaseAddress = new Uri(baseUrl + "/");

        // Get total count
        var countResp = await client.GetFromJsonAsync<CountResp>($"clubs?countOnly=true{(string.IsNullOrEmpty(SearchQuery) ? "" : $"&q={Uri.EscapeDataString(SearchQuery)}")}");
        var totalCount = countResp?.count ?? 0;

        // Get paged items - API returns {count, items}
        var pagedResp = await client.GetFromJsonAsync<PagedResponse<ClubItem>>($"clubs?page={page}&pageSize={pageSize}{(string.IsNullOrEmpty(SearchQuery) ? "" : $"&q={Uri.EscapeDataString(SearchQuery)}")}");
        Clubs = pagedResp?.items ?? new List<ClubItem>();

        Pager = new PagerModel
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            SearchQuery = SearchQuery,
            PageName = "Clubs"
        };
    }
}
