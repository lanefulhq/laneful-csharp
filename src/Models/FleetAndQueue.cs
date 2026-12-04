using System.Text.Json.Serialization;

namespace Laneful.Models;

/// <summary>
/// Evidence behind a domain's health bands. Source is outlook_snds, postmaster_spam, event_spam,
/// soft_bounce_warning, bounce_critical, hard_bounce, dmarc_auth or dmarc_policy; Band is critical,
/// watch, healthy or nodata.
/// </summary>
public sealed class DomainFleetReason
{
    [JsonPropertyName("source")]
    public string Source { get; init; } = string.Empty;

    [JsonPropertyName("band")]
    public string Band { get; init; } = string.Empty;

    [JsonPropertyName("day")]
    public string Day { get; init; } = string.Empty;

    [JsonPropertyName("value")]
    public string Value { get; init; } = string.Empty;

    [JsonPropertyName("detail")]
    public string Detail { get; init; } = string.Empty;

    [JsonPropertyName("metric")]
    public string? Metric { get; init; }
}

/// <summary>
/// Deliverability health of one sending domain over the radar's window. Health is the worst band
/// reached; DailyBands has one band per day, oldest first; WorkspaceId is null when the domain isn't in
/// a workspace; LowVolume means fewer than 100 messages a day.
/// </summary>
public sealed class DomainFleetEntry
{
    [JsonPropertyName("domain")]
    public string Domain { get; init; } = string.Empty;

    [JsonPropertyName("workspace_id")]
    public long? WorkspaceId { get; init; }

    [JsonPropertyName("volume")]
    public long Volume { get; init; }

    [JsonPropertyName("health")]
    public string Health { get; init; } = string.Empty;

    [JsonPropertyName("daily_bands")]
    public List<string> DailyBands { get; init; } = new();

    [JsonPropertyName("reasons")]
    public List<DomainFleetReason> Reasons { get; init; } = new();

    [JsonPropertyName("low_volume")]
    public bool LowVolume { get; init; }

    [JsonPropertyName("first_in_band_at")]
    public string? FirstInBandAt { get; init; }

    [JsonPropertyName("computed_at")]
    public string ComputedAt { get; init; } = string.Empty;
}

/// <summary>
/// Paginated domain fleet radar, worst band first, then highest volume first.
/// </summary>
public sealed class ListDomainFleetRadarResponse
{
    [JsonPropertyName("domains")]
    public List<DomainFleetEntry> Domains { get; init; } = new();

    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }
}

/// <summary>
/// Mail of one track queued for delivery; Isp is keyed by mailbox provider.
/// </summary>
public sealed class TrackQueueDepth
{
    [JsonPropertyName("total")]
    public long Total { get; init; }

    [JsonPropertyName("isp")]
    public Dictionary<string, long> Isp { get; init; } = new();
}

/// <summary>
/// Mail currently queued for delivery, keyed by track ID. Enabled is false when queue depth isn't
/// enabled (enterprise only); Complete is false when the counts are a lower bound.
/// </summary>
public sealed class QueueDepth
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; init; }

    [JsonPropertyName("complete")]
    public bool Complete { get; init; }

    [JsonPropertyName("tracks")]
    public Dictionary<string, TrackQueueDepth> Tracks { get; init; } = new();
}
