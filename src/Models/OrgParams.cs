namespace Laneful.Models;

/// <summary>Builds query string items, skipping unset values.</summary>
internal sealed class QueryBuilder
{
    private readonly List<KeyValuePair<string, string>> _items = new();

    public QueryBuilder Add(string key, object? value)
    {
        var text = value switch
        {
            null => null,
            bool b => b ? "true" : null,
            _ => value.ToString()
        };
        if (!string.IsNullOrEmpty(text))
            _items.Add(new(key, text));
        return this;
    }

    public QueryBuilder Page(string? cursor, int? limit) =>
        Add("cursor", cursor).Add("limit", limit is > 0 ? limit : null);

    public QueryBuilder WorkspaceIds(IEnumerable<long>? ids)
    {
        foreach (var id in ids ?? Array.Empty<long>())
            Add("workspace_ids", id);
        return this;
    }

    public List<KeyValuePair<string, string>> Build() => _items;
}

/// <summary>Query parameters for listing workspaces (Limit: default 50, max 1000).</summary>
public sealed class ListWorkspacesParams
{
    public string? Cursor { get; init; }
    public int? Limit { get; init; }
    /// <summary>Filter workspaces by name (the filter[name] query parameter).</summary>
    public string? FilterName { get; init; }

    internal List<KeyValuePair<string, string>> ToQuery() =>
        new QueryBuilder().Page(Cursor, Limit).Add("filter[name]", FilterName).Build();
}

/// <summary>Query parameters for listing lanes: Type is "ip" or "relay" (Limit max 100).</summary>
public sealed class ListLanesParams
{
    public string? Type { get; init; }
    public string? Cursor { get; init; }
    public int? Limit { get; init; }

    internal List<KeyValuePair<string, string>> ToQuery() =>
        new QueryBuilder().Add("type", Type).Page(Cursor, Limit).Build();
}

/// <summary>Pagination parameters for listings that take only a cursor and a limit.</summary>
public sealed class PageParams
{
    public string? Cursor { get; init; }
    public int? Limit { get; init; }

    internal List<KeyValuePair<string, string>> ToQuery() => new QueryBuilder().Page(Cursor, Limit).Build();
}

/// <summary>
/// Filters for GetEmailUsageAsync and GetEmailStatsAsync. Null values use the defaults: all
/// workspaces, from the first day of the current UTC month through today, per day. Dates are
/// YYYY-MM-DD; Granularity is "day" or "month". The range can span at most 90 days per day and 365
/// per month, and WorkspaceIds accepts at most 100 IDs.
/// </summary>
public sealed class TimeSeriesParams
{
    public IReadOnlyList<long> WorkspaceIds { get; init; } = Array.Empty<long>();
    public string? StartDate { get; init; }
    public string? EndDate { get; init; }
    public string? Granularity { get; init; }

    internal List<KeyValuePair<string, string>> ToQuery() =>
        new QueryBuilder()
            .WorkspaceIds(WorkspaceIds)
            .Add("start_date", StartDate)
            .Add("end_date", EndDate)
            .Add("granularity", Granularity)
            .Build();
}

/// <summary>Query parameters for listing bounces (Limit: default 50, max 1000).</summary>
public sealed class ListBouncesParams
{
    public string? Cursor { get; init; }
    public int? Limit { get; init; }
    /// <summary>Filter by address.</summary>
    public string? Email { get; init; }

    internal List<KeyValuePair<string, string>> ToQuery() =>
        new QueryBuilder().Page(Cursor, Limit).Add("email", Email).Build();
}

/// <summary>Query parameters for listing unsubscribes (Limit: default 50, max 1000).</summary>
public sealed class ListUnsubscribesParams
{
    public string? Cursor { get; init; }
    public int? Limit { get; init; }
    public long? UnsubscribeGroupId { get; init; }

    internal List<KeyValuePair<string, string>> ToQuery() =>
        new QueryBuilder().Page(Cursor, Limit).Add("unsubscribe_group_id", UnsubscribeGroupId).Build();
}

/// <summary>Query parameters for the domain fleet radar (Days: default 3, max 7; Limit: default 50, max 200).</summary>
public sealed class ListDomainFleetRadarParams
{
    public int? Days { get; init; }
    public string? Cursor { get; init; }
    public int? Limit { get; init; }

    internal List<KeyValuePair<string, string>> ToQuery() =>
        new QueryBuilder().Add("days", Days).Page(Cursor, Limit).Build();
}

/// <summary>
/// Query parameters for Google Postmaster domain stats and compliance reports. LatestOnly
/// (compliance reports only) returns each domain's reports on its latest date, its current state.
/// </summary>
public sealed class GooglePostmasterParams
{
    public IReadOnlyList<long> WorkspaceIds { get; init; } = Array.Empty<long>();
    public string? Domain { get; init; }
    public string? StartDate { get; init; }
    public string? EndDate { get; init; }
    public string? Cursor { get; init; }
    public int? Limit { get; init; }
    public bool LatestOnly { get; init; }

    internal List<KeyValuePair<string, string>> ToQuery() =>
        new QueryBuilder()
            .WorkspaceIds(WorkspaceIds)
            .Add("domain", Domain)
            .Add("start_date", StartDate)
            .Add("end_date", EndDate)
            .Page(Cursor, Limit)
            .Add("latest_only", LatestOnly)
            .Build();
}
