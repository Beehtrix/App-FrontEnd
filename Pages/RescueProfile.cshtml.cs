using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class RescueProfile : PageModel
{
    public string Name { get; set; } = "";
    public string? Website { get; set; }
    public string RowKey { get; set; } = "";
    public List<RescueEvent> Events { get; set; } = new();

    private readonly IApiClient _apiClient;
    private readonly ILogger<RescueProfile> _logger;

    public RescueProfile(IApiClient apiClient, ILogger<RescueProfile> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        var id = Request.Query["id"].ToString();
        RowKey = id;
        try
        {
            var data = await _apiClient.GetFromJsonAsync<RescueResp>($"/profiles/rescue?id={id}");
            if (data != null)
            {
                Name = data.name ?? "";
                Website = data.website;
                Events = data.events ?? new();
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load rescue profile {Id}", id);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading rescue profile {Id}", id);
        }
    }

    public class RescueEvent
    {
        public string? pointType { get; set; }
        public int? stageNumber { get; set; }
        public int? year { get; set; }
        public string? eventName { get; set; }
        public string? stageName { get; set; }
    }

    public class RescueResp
    {
        public string? name { get; set; }
        public string? website { get; set; }
        public List<RescueEvent>? events { get; set; }
    }
}
