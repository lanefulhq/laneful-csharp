using System.Text.Json.Serialization;

namespace Laneful.Models;

/// <summary>
/// A DNS record a domain needs. Names and CNAME values are fully qualified and end with a dot;
/// TXT values are the literal record content. <see cref="Purpose"/> is return_path, dkim1, dkim2,
/// dmarc or tracking (the only optional record). For dmarc the value is a suggested record: if the
/// domain already has one, keep it (only one may exist). <see cref="Status"/> (verified, missing,
/// invalid or multiple_records) and <see cref="ReportsToLaneful"/> (dmarc only) are returned only by
/// VerifyDomainAsync.
/// </summary>
public sealed class DnsRecord
{
    [JsonPropertyName("purpose")]
    public string Purpose { get; init; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("value")]
    public string Value { get; init; } = string.Empty;

    [JsonPropertyName("required")]
    public bool Required { get; init; }

    [JsonPropertyName("verified")]
    public bool Verified { get; init; }

    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonPropertyName("reports_to_laneful")]
    public bool? ReportsToLaneful { get; init; }
}
