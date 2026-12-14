using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class RecoveryProfile : PageModel
{
    public string Name { get; set; } = "";
    public string? Website { get; set; }
    public string RowKey { get; set; } = "";
    public List<RecoveryEvent> Events { get; set; } = new();

    private readonly IApiClient _apiClient;
    private readonly ILogger<RecoveryProfile> _logger;

    public RecoveryProfile(IApiClient apiClient, ILogger<RecoveryProfile> logger)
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
            var data = await _apiClient.GetFromJsonAsync<RecoveryResp>($"/profiles/recovery?id={id}");
            if (data != null)
            {
                Name = data.name ?? "";
                Website = data.website;
                Events = data.events ?? new();
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load recovery profile {Id}", id);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading recovery profile {Id}", id);
        }
    }

    public class RecoveryEvent
    {
        public string? pointType { get; set; }
        public int? stageNumber { get; set; }
        public int? year { get; set; }
        public string? eventName { get; set; }
        public string? stageName { get; set; }
    }

    public class RecoveryResp
    {
        public string? name { get; set; }
        public string? website { get; set; }
        public List<RecoveryEvent>? events { get; set; }
    }
}
