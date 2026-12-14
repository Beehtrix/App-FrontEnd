using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class EntryListUnseeded : PageModel
{
    public string RallyRowKey { get; set; } = string.Empty;
    public string RallyName { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public List<EntryItem> Entries { get; set; } = new();
    public int EntryCount { get; set; }

    private readonly IApiClient _apiClient;
    private readonly ILogger<EntryListUnseeded> _logger;

    public EntryListUnseeded(IApiClient apiClient, ILogger<EntryListUnseeded> logger)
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
            _logger.LogError(ex, "Failed to load rally profile for unseeded entry list {RallyRowKey}", RallyRowKey);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading rally profile for unseeded entry list {RallyRowKey}", RallyRowKey);
        }

        // Get unseeded entry list
        try
        {
            var data = await _apiClient.GetFromJsonAsync<EntryListResponse>($"/entries/unseeded?id={RallyRowKey}");
            if (data != null)
            {
                Entries = data.Items ?? new();
                EntryCount = data.Count;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load unseeded entry list for rally {RallyRowKey}", RallyRowKey);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading unseeded entry list for rally {RallyRowKey}", RallyRowKey);
        }
    }
}
