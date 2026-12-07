using System.Text.Json.Serialization;

namespace Laneful.Models;

/// <summary>
/// A bounce or spam complaint recorded for an address. Code is the SMTP code or "spam-complaint";
/// only hard bounces suppress sends; DeliverabilityIssue is true when the sending side caused it.
/// </summary>
public sealed class Bounce
{
    [JsonPropertyName("email")]
    public string Email { get; init; } = string.Empty;

    [JsonPropertyName("code")]
    public string Code { get; init; } = string.Empty;

    [JsonPropertyName("extended_code")]
    public string ExtendedCode { get; init; } = string.Empty;

    [JsonPropertyName("text")]
    public string Text { get; init; } = string.Empty;

    [JsonPropertyName("is_hard")]
    public bool IsHard { get; init; }

    [JsonPropertyName("deliverability_issue")]
    public bool DeliverabilityIssue { get; init; }

    [JsonPropertyName("created_at")]
    public long CreatedAt { get; init; }

    [JsonPropertyName("profile_id")]
    public long? ProfileId { get; init; }
}

/// <summary>
/// Paginated list of bounces.
/// </summary>
public sealed class ListBouncesResponse
{
    [JsonPropertyName("bounces")]
    public List<Bounce> Bounces { get; init; } = new();

    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }
}

/// <summary>
/// An unsubscribed address and the groups it unsubscribed from.
/// </summary>
public sealed class Unsubscribe
{
    [JsonPropertyName("email")]
    public string Email { get; init; } = string.Empty;

    [JsonPropertyName("unsubscribe_groups")]
    public List<UnsubscribeGroup> UnsubscribeGroups { get; init; } = new();

    [JsonPropertyName("created_at")]
    public long CreatedAt { get; init; }
}

/// <summary>
/// Paginated list of unsubscribes.
/// </summary>
public sealed class ListUnsubscribesResponse
{
    [JsonPropertyName("unsubscribes")]
    public List<Unsubscribe> Unsubscribes { get; init; } = new();

    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }
}
