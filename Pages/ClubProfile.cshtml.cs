using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class ClubProfile : PageModel
{
    public string ClubName { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? LogoUrl { get; set; }
    public List<ClubRally> Rallies { get; set; } = new();

    private readonly IApiClient _apiClient;
    private readonly ILogger<ClubProfile> _logger;

    public ClubProfile(IApiClient apiClient, ILogger<ClubProfile> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        var id = Request.Query["id"].ToString();
        try
        {
            var data = await _apiClient.GetFromJsonAsync<ClubProfileApiResponse>($"/profiles/club?id={id}");
            if (data != null)
            {
                ClubName = data.clubName;
                Website = data.website;
                LogoUrl = data.logoUrl;
                Rallies = data.rallies ?? new();
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load club profile {Id}", id);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading club profile {Id}", id);
        }
    }

    public class ClubRally { public string rallyName { get; set; } = ""; public int year { get; set; } public string rallyRowKey { get; set; } = ""; }
    public class ClubProfileApiResponse { public string clubName { get; set; } = ""; public string? website { get; set; } public string? logoUrl { get; set; } public List<ClubRally>? rallies { get; set; } }
}
