using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using App_FrontEnd.Helpers;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class CrewDetail : PageModel
{
    public string RallyRowKey { get; set; } = string.Empty;
    public string EntrantId { get; set; } = string.Empty;
    public string RallyName { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public string CoDriverName { get; set; } = string.Empty;
    public string RaceNumber { get; set; } = string.Empty;
    public string RaceClass { get; set; } = string.Empty;
    public int? OverallPosition { get; set; }
    public int? ClassPosition { get; set; }
    public string DriverCountry { get; set; } = string.Empty;
    public string CoDriverCountry { get; set; } = string.Empty;
    public List<StageTimeDetail> Stages { get; set; } = new();
    public double? TotalTimeSeconds { get; set; }
    public int StagesCompleted { get; set; }
    public int TotalStages { get; set; }
    public string Status { get; set; } = string.Empty;

    private readonly IApiClient _apiClient;
    private readonly ILogger<CrewDetail> _logger;

    public CrewDetail(IApiClient apiClient, ILogger<CrewDetail> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        RallyRowKey = Request.Query["rallyRowKey"].ToString();
        EntrantId = Request.Query["entrantId"].ToString();

        if (string.IsNullOrEmpty(RallyRowKey) || string.IsNullOrEmpty(EntrantId))
            return;

        _logger.LogInformation("CrewDetail rallyRowKey={RallyRowKey} entrantId={EntrantId}", RallyRowKey, EntrantId);

        // Get crew detail data (includes stages, status, total time)
        try
        {
            var data = await _apiClient.GetFromJsonAsync<CrewDetailResponse>($"/leaderboard/entrant?id={RallyRowKey}&entrantId={EntrantId}");
            if (data != null)
            {
                Stages = data.Stages ?? new();
                TotalTimeSeconds = data.TotalTimeSeconds;
                StagesCompleted = data.StagesCompleted;
                TotalStages = data.TotalStages;
                Status = data.Status;
                _logger.LogInformation("CrewDetail entrant data loaded: stages={Count} totalTime={TotalTime} status={Status}", Stages.Count, TotalTimeSeconds, Status);
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to fetch crew detail for {RallyRowKey}/{EntrantId}: {Message}", RallyRowKey, EntrantId, ex.Message);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout fetching crew detail for {RallyRowKey}/{EntrantId}", RallyRowKey, EntrantId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error fetching crew detail for {RallyRowKey}/{EntrantId}: {Message}", RallyRowKey, EntrantId, ex.Message);
        }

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
            _logger.LogError(ex, "Failed to fetch rally profile for {RallyRowKey}: {Message}", RallyRowKey, ex.Message);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout fetching rally profile for {RallyRowKey}", RallyRowKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error fetching rally profile for {RallyRowKey}: {Message}", RallyRowKey, ex.Message);
        }

        // Get driver/co-driver info from leaderboard (includes nationality for flags)
        try
        {
            var lbData = await _apiClient.GetFromJsonAsync<LeaderboardResponse>($"/leaderboard?id={RallyRowKey}");
            if (lbData != null)
            {
                var entrant = lbData.Items.FirstOrDefault(x => string.Equals(x.EntrantId, EntrantId, StringComparison.OrdinalIgnoreCase));
                if (entrant != null)
                {
                    DriverName = entrant.DriverName;
                    CoDriverName = entrant.CoDriverName;
                    RaceNumber = entrant.RaceNumber;
                    RaceClass = entrant.RaceClass;
                    OverallPosition = entrant.OverallPosition;
                    ClassPosition = entrant.ClassPosition;
                    DriverCountry = entrant.DriverNat ?? string.Empty;
                    CoDriverCountry = entrant.CoDriverNat ?? string.Empty;
                    _logger.LogInformation("CrewDetail driver info loaded: {Driver} / {CoDriver} #{Number} Class {Class} Overall={Overall} ClassPos={ClassPos}", DriverName, CoDriverName, RaceNumber, RaceClass, OverallPosition, ClassPosition);
                }
                else
                {
                    _logger.LogWarning("Entrant {EntrantId} not found in leaderboard for {RallyRowKey}", EntrantId, RallyRowKey);
                }
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to fetch leaderboard for driver info: {RallyRowKey}: {Message}", RallyRowKey, ex.Message);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout fetching leaderboard for driver info: {RallyRowKey}", RallyRowKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error fetching leaderboard for driver info: {RallyRowKey}: {Message}", RallyRowKey, ex.Message);
        }
    }

    public string FormatTime(double? totalSeconds)
    {
        if (!totalSeconds.HasValue) return "—";
        var ts = TimeSpan.FromSeconds(totalSeconds.Value);
        if (ts.TotalHours >= 1)
            return $"{ts.Hours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}.{ts.Milliseconds:D3}".TrimEnd('0').TrimEnd('.');
        return $"{ts.Minutes:D2}:{ts.Seconds:D2}.{ts.Milliseconds:D3}".TrimEnd('0').TrimEnd('.');
    }

    public string FormatStageTime(double? seconds)
    {
        if (!seconds.HasValue) return "—";
        var ts = TimeSpan.FromSeconds(seconds.Value);
        if (ts.TotalHours >= 1)
            return $"{ts.Hours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}.{ts.Milliseconds:D3}".TrimEnd('0').TrimEnd('.');
        return $"{ts.Minutes:D2}:{ts.Seconds:D2}.{ts.Milliseconds:D3}".TrimEnd('0').TrimEnd('.');
    }

    public string GetFlagUrl(string countryCode)
    {
        if (string.IsNullOrEmpty(countryCode)) return "";
        return FlagHelper.GetFlagUrl(countryCode);
    }

    public string GetTrophyEmoji(int? position)
    {
        return position switch
        {
            1 => " 🥇",
            2 => " 🥈",
            3 => " 🥉",
            _ => ""
        };
    }
}
