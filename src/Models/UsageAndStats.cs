using System.Text.Json.Serialization;

namespace Laneful.Models;

/// <summary>
/// Emails sent in one day or month (clipped to the requested range).
/// </summary>
public sealed class EmailUsageEntry
{
    [JsonPropertyName("start_date")]
    public string StartDate { get; init; } = string.Empty;

    [JsonPropertyName("end_date")]
    public string EndDate { get; init; } = string.Empty;

    [JsonPropertyName("sent")]
    public long Sent { get; init; }
}

/// <summary>
/// Emails sent over the whole range.
/// </summary>
public sealed class EmailUsageTotal
{
    [JsonPropertyName("sent")]
    public long Sent { get; init; }
}

/// <summary>
/// Emails the organization sent over a range; Usage has one entry per day or month, oldest first,
/// including empty ones.
/// </summary>
public sealed class EmailUsage
{
    [JsonPropertyName("start_date")]
    public string StartDate { get; init; } = string.Empty;

    [JsonPropertyName("end_date")]
    public string EndDate { get; init; } = string.Empty;

    [JsonPropertyName("granularity")]
    public string Granularity { get; init; } = string.Empty;

    [JsonPropertyName("total")]
    public EmailUsageTotal Total { get; init; } = new();

    [JsonPropertyName("usage")]
    public List<EmailUsageEntry> Usage { get; init; } = new();
}

/// <summary>
/// Email event counts of one day or month, or of the whole range (StartDate and EndDate are null on
/// totals). Events are counted on the UTC day they happened, so Delivered can exceed Sent.
/// </summary>
public sealed class EmailStatsCounts
{
    [JsonPropertyName("start_date")]
    public string? StartDate { get; init; }

    [JsonPropertyName("end_date")]
    public string? EndDate { get; init; }

    [JsonPropertyName("sent")]
    public long Sent { get; init; }

    [JsonPropertyName("delivered")]
    public long Delivered { get; init; }

    [JsonPropertyName("hard_bounces")]
    public long HardBounces { get; init; }

    [JsonPropertyName("soft_bounces")]
    public long SoftBounces { get; init; }

    [JsonPropertyName("drops")]
    public long Drops { get; init; }

    [JsonPropertyName("spam_complaints")]
    public long SpamComplaints { get; init; }

    [JsonPropertyName("unsubscribes")]
    public long Unsubscribes { get; init; }

    [JsonPropertyName("opens")]
    public long Opens { get; init; }

    [JsonPropertyName("clicks")]
    public long Clicks { get; init; }
}

/// <summary>
/// Email events over a range; Stats has one entry per day or month, oldest first.
/// </summary>
public sealed class EmailStats
{
    [JsonPropertyName("start_date")]
    public string StartDate { get; init; } = string.Empty;

    [JsonPropertyName("end_date")]
    public string EndDate { get; init; } = string.Empty;

    [JsonPropertyName("granularity")]
    public string Granularity { get; init; } = string.Empty;

    [JsonPropertyName("total")]
    public EmailStatsCounts Total { get; init; } = new();

    [JsonPropertyName("stats")]
    public List<EmailStatsCounts> Stats { get; init; } = new();
}
