using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class EntryListSeeded : PageModel
{
    public string RallyRowKey { get; set; } = string.Empty;
    public string RallyName { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public List<EntryItem> Entries { get; set; } = new();
    public int EntryCount { get; set; }

    private readonly IApiClient _apiClient;
    private readonly ILogger<EntryListSeeded> _logger;

    public EntryListSeeded(IApiClient apiClient, ILogger<EntryListSeeded> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        RallyRowKey = Request.Query["id"].ToString();
        if (string.IsNullOrEmpty(RallyRowKey))
            return;

        // Get rally profile for name/date
        try
        {
            var rally = await _apiClient.GetFromJsonAsync<RallyProfileItem>($"/profiles/rally?id={RallyRowKey}");
            if (rally != null)
            {
                RallyName = rally.RallyName;
                EventDate = rally.EventDate;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load rally profile for seeded entry list {RallyRowKey}", RallyRowKey);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading rally profile for seeded entry list {RallyRowKey}", RallyRowKey);
        }

        // Get seeded entry list
        try
        {
            var data = await _apiClient.GetFromJsonAsync<EntryListResponse>($"/entries/seeded?id={RallyRowKey}");
            if (data != null)
            {
                Entries = data.Items ?? new();
                EntryCount = data.Count;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load seeded entry list for rally {RallyRowKey}", RallyRowKey);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading seeded entry list for rally {RallyRowKey}", RallyRowKey);
        }
    }
}
