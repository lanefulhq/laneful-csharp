using System.Text.Json.Serialization;

namespace Laneful.Models;

/// <summary>
/// Pagination of a listing; NextCursor is null when there are no more results.
/// </summary>
public sealed class Pagination
{
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }
}

/// <summary>
/// A workspace of the organization.
/// </summary>
public sealed class Workspace
{
    [JsonPropertyName("workspace_id")]
    public long WorkspaceId { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;
}

/// <summary>
/// Paginated list of workspaces.
/// </summary>
public sealed class ListWorkspacesResponse
{
    [JsonPropertyName("workspaces")]
    public List<Workspace> Workspaces { get; init; } = new();

    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; init; }

    /// <summary>The cursor of the next page, or null when there are no more results.</summary>
    [JsonIgnore]
    public string? NextCursor => Pagination?.NextCursor;
}
