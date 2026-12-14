namespace App_FrontEnd.Services;

/// <summary>
/// Configuration options for the typed API client.
/// </summary>
public class ApiClientOptions
{
    /// <summary>
    /// Request timeout in seconds. Default: 30.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Maximum number of retry attempts for transient failures. Default: 3.
    /// </summary>
    public int MaxRetryAttempts { get; set; } = 3;

    /// <summary>
    /// Initial retry delay in seconds. Default: 1.
    /// </summary>
    public int RetryDelaySeconds { get; set; } = 1;

    /// <summary>
    /// Exponential backoff multiplier. Default: 2.0.
    /// </summary>
    public double RetryBackoffMultiplier { get; set; } = 2.0;

    /// <summary>
    /// Whether to use jitter on retry delays. Default: true.
    /// </summary>
    public bool UseJitter { get; set; } = true;
}
