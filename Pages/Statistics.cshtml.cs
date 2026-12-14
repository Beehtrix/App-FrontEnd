using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using App_FrontEnd.Helpers;
using App_FrontEnd.Models;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class StatisticsModel : PageModel
{
    public StatisticsResponse Data { get; set; } = new();
    private readonly IApiClient _apiClient;
    private readonly ILogger<StatisticsModel> _logger;

    public StatisticsModel(IApiClient apiClient, ILogger<StatisticsModel> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        try
        {
            var data = await _apiClient.GetFromJsonAsync<StatisticsResponse>("/statistics/leaderboards");
            if (data != null)
            {
                Data = data;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load statistics leaderboards");
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading statistics leaderboards");
        }
    }

    public record StatCardConfig(string CategoryKey, bool ShowFlag);

    public record StatSectionConfig(
        string Title,
        string IconClass,
        string? Description,
        List<StatCardConfig> Cards);

    public List<StatSectionConfig> Sections => new()
    {
        new StatSectionConfig(
            Title: "Drivers",
            IconClass: "bi bi-trophy-fill me-2",
            Description: null,
            Cards: new List<StatCardConfig>
            {
                new("drivers-overall", true),
                new("drivers-class", true)
            }),
        new StatSectionConfig(
            Title: "Co-Drivers",
            IconClass: "bi bi-person-badge-fill me-2",
            Description: null,
            Cards: new List<StatCardConfig>
            {
                new("codrivers-overall", true),
                new("codrivers-class", true)
            }),
        new StatSectionConfig(
            Title: "Cars",
            IconClass: "bi bi-car-front-fill me-2",
            Description: null,
            Cards: new List<StatCardConfig>
            {
                new("cars-overall", false),
                new("cars-class", false)
            }),
        new StatSectionConfig(
            Title: "Most Retirements",
            IconClass: "bi bi-emoji-frown-fill me-2",
            Description: null,
            Cards: new List<StatCardConfig>
            {
                new("drivers-retirements", true),
                new("codrivers-retirements", true),
                new("cars-retirements", false)
            }),
        new StatSectionConfig(
            Title: "Bogey Times",
            IconClass: "bi bi-lightning-fill me-2",
            Description: "Bogey time = fastest allowed time on a stage. Hitting it is a <strong>positive</strong> achievement!",
            Cards: new List<StatCardConfig>
            {
                new("drivers-bogey", true),
                new("codrivers-bogey", true),
                new("cars-bogey", false)
            }),
        new StatSectionConfig(
            Title: "Events Entered",
            IconClass: "bi bi-calendar-check me-2",
            Description: null,
            Cards: new List<StatCardConfig>
            {
                new("drivers-events-entered", true),
                new("codrivers-events-entered", true),
                new("cars-events-entered", false)
            }),
        new StatSectionConfig(
            Title: "Events Finished",
            IconClass: "bi bi-flag-checkered me-2",
            Description: null,
            Cards: new List<StatCardConfig>
            {
                new("drivers-events-finished", true),
                new("codrivers-events-finished", true),
                new("cars-events-finished", false)
            })
    };

    public string FormatValue(int value, string category) => category switch
    {
        "wins" => value.ToString(),
        "retirements" => value.ToString(),
        "bogey" => value.ToString(),
        _ => value.ToString()
    };

    public string GetCardTitle(string category) => category switch
    {
        "drivers-overall" => "Overall Wins",
        "drivers-class" => "Class Wins",
        "codrivers-overall" => "Overall Wins",
        "codrivers-class" => "Class Wins",
        "cars-overall" => "Overall Wins",
        "cars-class" => "Class Wins",
        "drivers-retirements" => "Driver",
        "codrivers-retirements" => "Co-Driver",
        "cars-retirements" => "Cars",
        "drivers-bogey" => "Driver",
        "codrivers-bogey" => "Co-Driver",
        "cars-bogey" => "Cars",
        "drivers-events-entered" => "Driver",
        "codrivers-events-entered" => "Co-Driver",
        "cars-events-entered" => "Cars",
        "drivers-events-finished" => "Driver",
        "codrivers-events-finished" => "Co-Driver",
        "cars-events-finished" => "Cars",
        _ => category
    };

    public List<RankedItem> GetItems(string category) => category switch
    {
        "drivers-overall" => Data.Drivers?.OverallWins?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "drivers-class" => Data.Drivers?.ClassWins?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "codrivers-overall" => Data.CoDrivers?.OverallWins?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "codrivers-class" => Data.CoDrivers?.ClassWins?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "cars-overall" => Data.Cars?.OverallWins?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.Make} {x.Model}".Trim(),
            FlagCode = "",
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/CarProfile?id={x.CarRowKey}",
            IsPerson = false,
            VRM = x.VRM
        }).ToList() ?? new(),

        "cars-class" => Data.Cars?.ClassWins?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.Make} {x.Model}".Trim(),
            FlagCode = "",
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/CarProfile?id={x.CarRowKey}",
            IsPerson = false,
            VRM = x.VRM
        }).ToList() ?? new(),

        "drivers-retirements" => Data.WoodenSpoons?.Drivers?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "codrivers-retirements" => Data.WoodenSpoons?.CoDrivers?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "cars-retirements" => Data.WoodenSpoons?.Cars?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.Make} {x.Model}".Trim(),
            FlagCode = "",
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/CarProfile?id={x.CarRowKey}",
            IsPerson = false,
            VRM = x.VRM
        }).ToList() ?? new(),

        "drivers-bogey" => Data.BogeyTimes?.Drivers?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "codrivers-bogey" => Data.BogeyTimes?.CoDrivers?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "cars-bogey" => Data.BogeyTimes?.Cars?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.Make} {x.Model}".Trim(),
            FlagCode = "",
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/CarProfile?id={x.CarRowKey}",
            IsPerson = false,
            VRM = x.VRM
        }).ToList() ?? new(),

        "drivers-events-entered" => Data.EventsEntered?.Drivers?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "codrivers-events-entered" => Data.EventsEntered?.CoDrivers?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "cars-events-entered" => Data.EventsEntered?.Cars?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.Make} {x.Model}".Trim(),
            FlagCode = "",
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/CarProfile?id={x.CarRowKey}",
            IsPerson = false,
            VRM = x.VRM
        }).ToList() ?? new(),

        "drivers-events-finished" => Data.EventsFinished?.Drivers?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "codrivers-events-finished" => Data.EventsFinished?.CoDrivers?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "cars-events-finished" => Data.EventsFinished?.Cars?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.Make} {x.Model}".Trim(),
            FlagCode = "",
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/CarProfile?id={x.CarRowKey}",
            IsPerson = false,
            VRM = x.VRM
        }).ToList() ?? new(),

        _ => new()
    };
}
