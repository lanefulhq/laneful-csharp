using System.Text.Json.Serialization;

namespace Laneful.Models;

/// <summary>
/// The IP of an IP lane, assigned by Laneful.
/// </summary>
public sealed class IpLane
{
    [JsonPropertyName("ip")]
    public string Ip { get; init; } = string.Empty;
}

/// <summary>
/// SMTP relay of a relay lane. The password is never returned.
/// </summary>
public sealed class RelayLane
{
    [JsonPropertyName("hostname")]
    public string Hostname { get; init; } = string.Empty;

    [JsonPropertyName("username")]
    public string Username { get; init; } = string.Empty;

    [JsonPropertyName("port")]
    public int Port { get; init; }

    [JsonPropertyName("use_tls")]
    public bool UseTls { get; init; }
}

/// <summary>
/// A sending path: a dedicated IP (IpLane) or an SMTP relay (RelayLane).
/// </summary>
public sealed class Lane
{
    [JsonPropertyName("lane_id")]
    public string LaneId { get; init; } = string.Empty;

    [JsonPropertyName("organization_id")]
    public long OrganizationId { get; init; }

    [JsonPropertyName("created_at")]
    public long CreatedAt { get; init; }

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("ip_lane")]
    public IpLane? IpLane { get; init; }

    [JsonPropertyName("relay_lane")]
    public RelayLane? RelayLane { get; init; }
}

/// <summary>
/// Paginated list of lanes.
/// </summary>
public sealed class ListLanesResponse
{
    [JsonPropertyName("lanes")]
    public List<Lane> Lanes { get; init; } = new();

    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; init; }

    /// <summary>The cursor of the next page, or null when there are no more results.</summary>
    [JsonIgnore]
    public string? NextCursor => Pagination?.NextCursor;
}

/// <summary>
/// SMTP credentials of a new relay lane. UseTls true: implicit TLS (usually port 465); null or
/// false (the default): STARTTLS when offered (usually port 587).
/// </summary>
public sealed class CreateRelayLane
{
    [JsonPropertyName("hostname")]
    public required string Hostname { get; init; }

    [JsonPropertyName("username")]
    public required string Username { get; init; }

    [JsonPropertyName("password")]
    public required string Password { get; init; }

    [JsonPropertyName("port")]
    public required int Port { get; init; }

    [JsonPropertyName("use_tls")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? UseTls { get; init; }
}

/// <summary>
/// Creates an IP lane (<see cref="ForIpLane"/>) or a relay lane (<see cref="ForRelayLane"/>).
/// </summary>
public sealed class CreateLaneRequest
{
    [JsonPropertyName("title")]
    public required string Title { get; init; }

    [JsonPropertyName("ip_lane")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, object>? IpLane { get; init; }

    [JsonPropertyName("relay_lane")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CreateRelayLane? RelayLane { get; init; }

    /// <summary>An IP lane; its IP is assigned automatically.</summary>
    public static CreateLaneRequest ForIpLane(string title) => new() { Title = title, IpLane = new() };

    /// <summary>A relay lane sending through the given SMTP server.</summary>
    public static CreateLaneRequest ForRelayLane(string title, CreateRelayLane relay) =>
        new() { Title = title, RelayLane = relay };
}

/// <summary>
/// The ID of a new lane.
/// </summary>
public sealed class CreateLaneResponse
{
    [JsonPropertyName("lane_id")]
    public string LaneId { get; init; } = string.Empty;
}

/// <summary>
/// A group of lanes that email is sent through. HourlyLimit is the most emails the track's IP
/// lanes may send per hour.
/// </summary>
public sealed class Track
{
    [JsonPropertyName("track_id")]
    public string TrackId { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    [JsonPropertyName("tags")]
    public List<string> Tags { get; init; } = new();

    [JsonPropertyName("hourly_limit")]
    public long HourlyLimit { get; init; }

    [JsonPropertyName("created_at")]
    public long CreatedAt { get; init; }
}

/// <summary>
/// A single track.
/// </summary>
public sealed class TrackResponse
{
    [JsonPropertyName("track")]
    public Track Track { get; init; } = new();
}

/// <summary>
/// Paginated list of tracks.
/// </summary>
public sealed class ListTracksResponse
{
    [JsonPropertyName("tracks")]
    public List<Track> Tracks { get; init; } = new();

    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; init; }

    /// <summary>The cursor of the next page, or null when there are no more results.</summary>
    [JsonIgnore]
    public string? NextCursor => Pagination?.NextCursor;
}

/// <summary>
/// Request body for creating a track (type defaults to "email").
/// </summary>
public sealed class CreateTrackRequest
{
    [JsonPropertyName("title")]
    public required string Title { get; init; }

    [JsonPropertyName("tags")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? Tags { get; init; }

    [JsonPropertyName("lane_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? LaneIds { get; init; }
}

/// <summary>
/// Changes to a track; null properties are unchanged and Tags replaces the tags.
/// </summary>
public sealed class UpdateTrackRequest
{
    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    [JsonPropertyName("add_lane_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? AddLaneIds { get; init; }

    [JsonPropertyName("remove_lane_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? RemoveLaneIds { get; init; }

    [JsonPropertyName("tags")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? Tags { get; init; }
}
