namespace App_FrontEnd.Helpers;

/// <summary>
/// Centralised status badge presentation for consistent badge rendering across the application.
/// Preserves all existing status mappings, CSS classes, and fallback behaviour.
/// </summary>
public static class StatusBadgeHelper
{
    /// <summary>
    /// Returns the Bootstrap badge CSS class for a given status string.
    /// </summary>
    public static string GetBadgeClass(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
            return "bg-secondary";

        return status.Trim().ToLowerInvariant() switch
        {
            "finished" => "bg-success",
            "retired" => "bg-danger",
            "running" => "bg-primary",           // majority implementation uses bg-primary
            "superrally" => "bg-info text-dark",
            "excluded" => "bg-dark",
            "dns" => "bg-secondary",             // Did Not Start
            "dnf" => "bg-danger",                // Did Not Finish
            "dsq" => "bg-dark",                  // Disqualified
            _ => "bg-secondary"                  // safe fallback for unknown/null
        };
    }

    /// <summary>
    /// Returns a complete HTML badge element for the given status.
    /// </summary>
    public static string GetBadgeHtml(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
            return "<span class=\"text-muted\">—</span>";

        var badgeClass = GetBadgeClass(status);
        var displayText = status.Trim();
        return $"<span class=\"badge {badgeClass}\">{displayText}</span>";
    }
}
