using System.Text.Json.Serialization;

namespace Laneful.Models;

/// <summary>
/// A workspace API key, used to send email for that workspace. Email sent with it goes through
/// TrackId (a domain's EmailTrackId overrides it); empty AllowedIps allows any IP; Key is the secret,
/// returned only by CreateApiKeyAsync.
/// </summary>
public sealed class ApiKey
{
    [JsonPropertyName("api_key_id")]
    public string ApiKeyId { get; init; } = string.Empty;

    [JsonPropertyName("workspace_id")]
    public long WorkspaceId { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("track_id")]
    public string TrackId { get; init; } = string.Empty;

    [JsonPropertyName("allowed_ips")]
    public List<string> AllowedIps { get; init; } = new();

    [JsonPropertyName("created_at")]
    public long CreatedAt { get; init; }

    [JsonPropertyName("key")]
    public string? Key { get; init; }
}

/// <summary>
/// A single API key.
/// </summary>
public sealed class ApiKeyResponse
{
    [JsonPropertyName("api_key")]
    public ApiKey ApiKey { get; init; } = new();
}

/// <summary>
/// A workspace's API keys.
/// </summary>
public sealed class ListApiKeysResponse
{
    [JsonPropertyName("api_keys")]
    public List<ApiKey> ApiKeys { get; init; } = new();
}

/// <summary>
/// Creates an API key (Name and TrackId required) or changes one: on update null properties are
/// unchanged and an empty AllowedIps allows any IP.
/// </summary>
public sealed class ApiKeyRequest
{
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    [JsonPropertyName("track_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TrackId { get; init; }

    [JsonPropertyName("allowed_ips")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? AllowedIps { get; init; }
}
