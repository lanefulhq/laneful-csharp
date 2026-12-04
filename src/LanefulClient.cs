using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Laneful.Exceptions;
using Laneful.Models;
using Microsoft.Extensions.Logging;

namespace Laneful;

/// <summary>
/// Main client for communicating with the Laneful API.
/// Email sending uses a send host (https://your-endpoint.send.laneful.net).
/// Domain, unsubscribe-group, and analytics endpoints use the organization
/// API host (https://api.laneful.net).
/// </summary>
public class LanefulClient
{
    private const string ApiVersion = "v1";
    private const string UserAgent = "laneful-csharp/1.4.0";
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);

    private readonly string _baseUrl;
    private readonly string _authToken;
    private readonly HttpClient _httpClient;
    private readonly ILogger<LanefulClient>? _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    /// <summary>
    /// Creates a new LanefulClient with the specified configuration.
    /// </summary>
    public LanefulClient(string baseUrl, string authToken, HttpClient? httpClient = null, ILogger<LanefulClient>? logger = null)
        : this(baseUrl, authToken, DefaultTimeout, httpClient, logger)
    {
    }

    /// <summary>
    /// Creates a new LanefulClient with custom timeout.
    /// </summary>
    public LanefulClient(string baseUrl, string authToken, TimeSpan timeout, HttpClient? httpClient = null, ILogger<LanefulClient>? logger = null)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
            throw new ValidationException("Base URL cannot be empty");

        if (string.IsNullOrWhiteSpace(authToken))
            throw new ValidationException("Auth token cannot be empty");

        _baseUrl = baseUrl.Trim();
        _authToken = authToken.Trim();
        _logger = logger;

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            WriteIndented = false
        };

        _httpClient = httpClient ?? new HttpClient();
        _httpClient.Timeout = timeout;
        if (!_httpClient.DefaultRequestHeaders.Contains("Authorization"))
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_authToken}");
        if (!_httpClient.DefaultRequestHeaders.Contains("Accept"))
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        if (!_httpClient.DefaultRequestHeaders.Contains("User-Agent"))
            _httpClient.DefaultRequestHeaders.Add("User-Agent", UserAgent);
    }

    /// <summary>
    /// Sends a single email.
    /// </summary>
    public Task<Dictionary<string, object>> SendEmailAsync(Email email, MailSettings? settings = null)
    {
        return SendEmailsAsync(new[] { email }, settings);
    }

    /// <summary>
    /// Sends multiple emails.
    /// </summary>
    public async Task<Dictionary<string, object>> SendEmailsAsync(IEnumerable<Email> emails, MailSettings? settings = null)
    {
        var emailList = emails.ToList();

        if (emailList.Count == 0)
            throw new ValidationException("Emails list cannot be empty");

        foreach (var email in emailList)
        {
            if (email == null)
                throw new ValidationException("Email cannot be null");
        }

        var requestData = new Dictionary<string, object?>
        {
            ["emails"] = emailList
        };

        if (settings != null)
            requestData["mail_settings"] = settings;

        var body = await SendRequestAsync(HttpMethod.Post, "/email/send", requestData);
        return JsonSerializer.Deserialize<Dictionary<string, object>>(body, _jsonOptions)
               ?? new Dictionary<string, object>();
    }

    /// <summary>
    /// List unsubscribe groups for a workspace.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<ListUnsubscribeGroupsResponse> ListUnsubscribeGroupsAsync(
        long workspaceId,
        ListUnsubscribeGroupsParams? parameters = null)
    {
        return RequestAsync<ListUnsubscribeGroupsResponse>(
            HttpMethod.Get,
            $"/workspaces/{workspaceId}/unsubscribe-groups",
            query: parameters?.ToQuery());
    }

    /// <summary>
    /// Create an unsubscribe group in a workspace.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public async Task<UnsubscribeGroup> CreateUnsubscribeGroupAsync(long workspaceId, string name)
    {
        var response = await RequestAsync<UnsubscribeGroupResponse>(
            HttpMethod.Post,
            $"/workspaces/{workspaceId}/unsubscribe-groups",
            new { name });
        return response.UnsubscribeGroup;
    }

    /// <summary>
    /// Update an unsubscribe group.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public async Task<UnsubscribeGroup> UpdateUnsubscribeGroupAsync(
        long workspaceId,
        long unsubscribeGroupId,
        string name)
    {
        var response = await RequestAsync<UnsubscribeGroupResponse>(
            HttpMethod.Patch,
            $"/workspaces/{workspaceId}/unsubscribe-groups/{unsubscribeGroupId}",
            new { name });
        return response.UnsubscribeGroup;
    }

    /// <summary>
    /// List sending domains for a workspace.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<ListDomainsResponse> ListDomainsAsync(long workspaceId, ListDomainsParams? parameters = null)
    {
        return RequestAsync<ListDomainsResponse>(
            HttpMethod.Get,
            $"/workspaces/{workspaceId}/domains",
            query: parameters?.ToQuery());
    }

    /// <summary>
    /// Get a single sending domain by name.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<Domain> GetDomainAsync(long workspaceId, string domain)
    {
        return RequestAsync<Domain>(
            HttpMethod.Get,
            $"/workspaces/{workspaceId}/domains/{Uri.EscapeDataString(domain)}");
    }

    /// <summary>
    /// Create a sending domain in a workspace.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<Domain> CreateDomainAsync(long workspaceId, CreateDomainRequest request)
    {
        return RequestAsync<Domain>(HttpMethod.Post, $"/workspaces/{workspaceId}/domains", request);
    }

    /// <summary>
    /// Update a domain's mutable settings (currently the email track).
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<Domain> UpdateDomainAsync(long workspaceId, string domain, UpdateDomainRequest request)
    {
        return RequestAsync<Domain>(
            HttpMethod.Patch,
            $"/workspaces/{workspaceId}/domains/{Uri.EscapeDataString(domain)}",
            request);
    }

    /// <summary>
    /// Trigger DNS verification for a domain. Each of the returned domain's DnsRecords carries a
    /// Status. Once the domain is verified and its tracking CNAME points to Laneful, this also issues
    /// the tracking hostname's HTTPS certificate; if that fails the domain stays verified and an
    /// ApiException is thrown with StatusCode 400 (e.g. a CAA record blocks letsencrypt.org), 429
    /// (rate limited) or 503 (not issued yet). Verify again to retry.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<Domain> VerifyDomainAsync(long workspaceId, string domain)
    {
        return RequestAsync<Domain>(
            HttpMethod.Post,
            $"/workspaces/{workspaceId}/domains/{Uri.EscapeDataString(domain)}/verify");
    }

    /// <summary>
    /// Delete a sending domain from a workspace.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<SuccessResponse> DeleteDomainAsync(long workspaceId, string domain)
    {
        return RequestAsync<SuccessResponse>(
            HttpMethod.Delete,
            $"/workspaces/{workspaceId}/domains/{Uri.EscapeDataString(domain)}");
    }

    /// <summary>
    /// List domains whose spam complaint ratio reached a critical level.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<ListDomainSpamRatioRadarResponse> ListDomainSpamRatioRadarAsync(
        ListDomainSpamRatioRadarParams? parameters = null)
    {
        return RequestAsync<ListDomainSpamRatioRadarResponse>(
            HttpMethod.Get,
            "/analytics/radar/domain-spam-ratio",
            query: parameters?.ToQuery());
    }

    /// <summary>
    /// List daily Google Postmaster Tools spam-rate reports.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<ListGooglePostmasterSpamReportsResponse> ListGooglePostmasterSpamReportsAsync(
        ListGooglePostmasterSpamReportsParams? parameters = null)
    {
        return RequestAsync<ListGooglePostmasterSpamReportsResponse>(
            HttpMethod.Get,
            "/analytics/google-postmaster/spam-reports",
            query: parameters?.ToQuery());
    }

    /// <summary>
    /// List daily Microsoft SNDS reports for the organization's sending IPs.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<ListSndsReportsResponse> ListSndsReportsAsync(ListSndsReportsParams? parameters = null)
    {
        return RequestAsync<ListSndsReportsResponse>(
            HttpMethod.Get,
            "/analytics/microsoft-snds/reports",
            query: parameters?.ToQuery());
    }

    /// <summary>
    /// List the organization's workspaces.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<ListWorkspacesResponse> ListWorkspacesAsync(ListWorkspacesParams? parameters = null)
    {
        return RequestAsync<ListWorkspacesResponse>(HttpMethod.Get, "/workspaces", query: parameters?.ToQuery());
    }

    /// <summary>
    /// Create a workspace.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<Workspace> CreateWorkspaceAsync(string name)
    {
        return RequestAsync<Workspace>(HttpMethod.Post, "/workspaces", new { name });
    }

    /// <summary>
    /// Rename a workspace.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<SuccessResponse> UpdateWorkspaceAsync(long workspaceId, string name)
    {
        return RequestAsync<SuccessResponse>(HttpMethod.Put, "/workspaces", new { workspace_id = workspaceId, name });
    }

    /// <summary>
    /// Delete a workspace. Its API keys, domains and webhooks are deleted immediately; its remaining
    /// data (bounces, unsubscribes, groups, templates, logs, settings) 30 days later.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<SuccessResponse> DeleteWorkspaceAsync(long workspaceId)
    {
        return RequestAsync<SuccessResponse>(HttpMethod.Delete, $"/workspaces/{workspaceId}");
    }

    /// <summary>
    /// List the organization's lanes.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<ListLanesResponse> ListLanesAsync(ListLanesParams? parameters = null)
    {
        return RequestAsync<ListLanesResponse>(HttpMethod.Get, "/lanes", query: parameters?.ToQuery());
    }

    /// <summary>
    /// Create an IP lane (<see cref="CreateLaneRequest.ForIpLane"/>) or a relay lane
    /// (<see cref="CreateLaneRequest.ForRelayLane"/>).
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<CreateLaneResponse> CreateLaneAsync(CreateLaneRequest request)
    {
        return RequestAsync<CreateLaneResponse>(HttpMethod.Post, "/lanes", request);
    }

    /// <summary>
    /// Get a lane.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<Lane> GetLaneAsync(string laneId)
    {
        return RequestAsync<Lane>(HttpMethod.Get, $"/lanes/{Uri.EscapeDataString(laneId)}");
    }

    /// <summary>
    /// Delete a lane. Fails with 400 while the lane is in use.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<SuccessResponse> DeleteLaneAsync(string laneId)
    {
        return RequestAsync<SuccessResponse>(HttpMethod.Delete, $"/lanes/{Uri.EscapeDataString(laneId)}");
    }

    /// <summary>
    /// List the organization's tracks (Limit: default 50, max 100).
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<ListTracksResponse> ListTracksAsync(PageParams? parameters = null)
    {
        return RequestAsync<ListTracksResponse>(HttpMethod.Get, "/tracks", query: parameters?.ToQuery());
    }

    /// <summary>
    /// Create a track, optionally with lanes.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public async Task<Track> CreateTrackAsync(CreateTrackRequest request)
    {
        var response = await RequestAsync<TrackResponse>(HttpMethod.Post, "/tracks", request);
        return response.Track;
    }

    /// <summary>
    /// Get a track.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public async Task<Track> GetTrackAsync(string trackId)
    {
        var response = await RequestAsync<TrackResponse>(HttpMethod.Get, $"/tracks/{Uri.EscapeDataString(trackId)}");
        return response.Track;
    }

    /// <summary>
    /// Rename a track, add or remove lanes, or replace its tags.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public async Task<Track> UpdateTrackAsync(string trackId, UpdateTrackRequest request)
    {
        var response = await RequestAsync<TrackResponse>(HttpMethod.Patch, $"/tracks/{Uri.EscapeDataString(trackId)}", request);
        return response.Track;
    }

    /// <summary>
    /// Delete a track. Fails with 400 while the track is in use.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<SuccessResponse> DeleteTrackAsync(string trackId)
    {
        return RequestAsync<SuccessResponse>(HttpMethod.Delete, $"/tracks/{Uri.EscapeDataString(trackId)}");
    }

    /// <summary>
    /// List a track's lanes.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<ListLanesResponse> ListTrackLanesAsync(string trackId, PageParams? parameters = null)
    {
        return RequestAsync<ListLanesResponse>(HttpMethod.Get, $"/tracks/{Uri.EscapeDataString(trackId)}/lanes", query: parameters?.ToQuery());
    }

    /// <summary>
    /// How many emails the organization sent, per UTC day or month. An email counts as sent when
    /// Laneful accepts the send request.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<EmailUsage> GetEmailUsageAsync(TimeSeriesParams? parameters = null)
    {
        return RequestAsync<EmailUsage>(HttpMethod.Get, "/usage/emails", query: parameters?.ToQuery());
    }

    /// <summary>
    /// Deliveries, bounces, drops, spam complaints, unsubscribes, opens and clicks of the
    /// organization's email, per UTC day or month.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<EmailStats> GetEmailStatsAsync(TimeSeriesParams? parameters = null)
    {
        return RequestAsync<EmailStats>(HttpMethod.Get, "/stats/emails", query: parameters?.ToQuery());
    }

    /// <summary>
    /// List a workspace's webhooks.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public async Task<List<WebhookConfig>> ListWebhooksAsync(long workspaceId)
    {
        var response = await RequestAsync<ListWebhooksResponse>(HttpMethod.Get, $"/workspaces/{workspaceId}/webhooks");
        return response.Webhooks;
    }

    /// <summary>
    /// Create a webhook (at most 5 per workspace) and return it with its signing secret.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<CreateWebhookResponse> CreateWebhookAsync(long workspaceId, WebhookConfigRequest request)
    {
        return RequestAsync<CreateWebhookResponse>(HttpMethod.Post, $"/workspaces/{workspaceId}/webhooks", request);
    }

    /// <summary>
    /// Get a webhook.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public async Task<WebhookConfig> GetWebhookAsync(long workspaceId, long webhookId)
    {
        var response = await RequestAsync<WebhookConfigResponse>(HttpMethod.Get, $"/workspaces/{workspaceId}/webhooks/{webhookId}");
        return response.Webhook;
    }

    /// <summary>
    /// Replace a webhook's configuration; null BatchMode and TransformationType reset to false and
    /// "laneful".
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public async Task<WebhookConfig> UpdateWebhookAsync(long workspaceId, long webhookId, WebhookConfigRequest request)
    {
        var response = await RequestAsync<WebhookConfigResponse>(HttpMethod.Patch, $"/workspaces/{workspaceId}/webhooks/{webhookId}", request);
        return response.Webhook;
    }

    /// <summary>
    /// Delete a webhook.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<SuccessResponse> DeleteWebhookAsync(long workspaceId, long webhookId)
    {
        return RequestAsync<SuccessResponse>(HttpMethod.Delete, $"/workspaces/{workspaceId}/webhooks/{webhookId}");
    }

    /// <summary>
    /// Read a webhook's signing secret. Read Only organization keys can't call this.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public async Task<string> GetWebhookSecretAsync(long workspaceId, long webhookId)
    {
        var response = await RequestAsync<WebhookSecretResponse>(HttpMethod.Get, $"/workspaces/{workspaceId}/webhooks/{webhookId}/secret");
        return response.SigningSecret;
    }

    /// <summary>
    /// List a workspace's bounces.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<ListBouncesResponse> ListBouncesAsync(long workspaceId, ListBouncesParams? parameters = null)
    {
        return RequestAsync<ListBouncesResponse>(HttpMethod.Get, $"/workspaces/{workspaceId}/bounces", query: parameters?.ToQuery());
    }

    /// <summary>
    /// Remove addresses from a workspace's bounce list, so email is sent to them again.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<SuccessResponse> DeleteBouncesAsync(long workspaceId, IEnumerable<string> emails)
    {
        return RequestAsync<SuccessResponse>(HttpMethod.Delete, $"/workspaces/{workspaceId}/bounces", new { emails = emails.ToList() });
    }

    /// <summary>
    /// List a workspace's unsubscribes.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<ListUnsubscribesResponse> ListUnsubscribesAsync(long workspaceId, ListUnsubscribesParams? parameters = null)
    {
        return RequestAsync<ListUnsubscribesResponse>(HttpMethod.Get, $"/workspaces/{workspaceId}/unsubscribes", query: parameters?.ToQuery());
    }

    /// <summary>
    /// Remove addresses from a workspace's unsubscribe list.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<SuccessResponse> DeleteUnsubscribesAsync(long workspaceId, IEnumerable<string> emails)
    {
        return RequestAsync<SuccessResponse>(HttpMethod.Delete, $"/workspaces/{workspaceId}/unsubscribes", new { emails = emails.ToList() });
    }

    /// <summary>
    /// List a workspace's API keys (without their secrets).
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public async Task<List<ApiKey>> ListApiKeysAsync(long workspaceId)
    {
        var response = await RequestAsync<ListApiKeysResponse>(HttpMethod.Get, $"/workspaces/{workspaceId}/api_keys");
        return response.ApiKeys;
    }

    /// <summary>
    /// Create an API key. The returned Key is the only time the secret is returned.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public async Task<ApiKey> CreateApiKeyAsync(long workspaceId, ApiKeyRequest request)
    {
        var response = await RequestAsync<ApiKeyResponse>(HttpMethod.Post, $"/workspaces/{workspaceId}/api_keys", request);
        return response.ApiKey;
    }

    /// <summary>
    /// Get an API key (without its secret).
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public async Task<ApiKey> GetApiKeyAsync(long workspaceId, string apiKeyId)
    {
        var response = await RequestAsync<ApiKeyResponse>(HttpMethod.Get, $"/workspaces/{workspaceId}/api_keys/{Uri.EscapeDataString(apiKeyId)}");
        return response.ApiKey;
    }

    /// <summary>
    /// Change an API key's name, track or allowed IPs.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public async Task<ApiKey> UpdateApiKeyAsync(long workspaceId, string apiKeyId, ApiKeyRequest request)
    {
        var response = await RequestAsync<ApiKeyResponse>(HttpMethod.Patch, $"/workspaces/{workspaceId}/api_keys/{Uri.EscapeDataString(apiKeyId)}", request);
        return response.ApiKey;
    }

    /// <summary>
    /// Delete an API key.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<SuccessResponse> DeleteApiKeyAsync(long workspaceId, string apiKeyId)
    {
        return RequestAsync<SuccessResponse>(HttpMethod.Delete, $"/workspaces/{workspaceId}/api_keys/{Uri.EscapeDataString(apiKeyId)}");
    }

    /// <summary>
    /// Deliverability health of every sending domain, with the evidence behind each assessment.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<ListDomainFleetRadarResponse> ListDomainFleetRadarAsync(ListDomainFleetRadarParams? parameters = null)
    {
        return RequestAsync<ListDomainFleetRadarResponse>(HttpMethod.Get, "/analytics/radar/domain-fleet", query: parameters?.ToQuery());
    }

    /// <summary>
    /// Mail queued for delivery per track and mailbox provider (enterprise only).
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<QueueDepth> GetQueueDepthAsync(string? trackId = null)
    {
        return RequestAsync<QueueDepth>(HttpMethod.Get, "/analytics/queue-depth", query: new QueryBuilder().Add("track_id", trackId).Build());
    }

    /// <summary>
    /// Daily Google Postmaster Tools stats (spam, rejection, authentication and TLS rates).
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<ListGooglePostmasterDomainStatsResponse> ListGooglePostmasterDomainStatsAsync(GooglePostmasterParams? parameters = null)
    {
        return RequestAsync<ListGooglePostmasterDomainStatsResponse>(HttpMethod.Get, "/analytics/google-postmaster/domain-stats", query: parameters?.ToQuery());
    }

    /// <summary>
    /// Google Postmaster Tools verdicts on the Gmail bulk-sender requirements.
    /// Uses the organization API host (https://api.laneful.net).
    /// </summary>
    public Task<ListGooglePostmasterComplianceReportsResponse> ListGooglePostmasterComplianceReportsAsync(GooglePostmasterParams? parameters = null)
    {
        return RequestAsync<ListGooglePostmasterComplianceReportsResponse>(HttpMethod.Get, "/analytics/google-postmaster/compliance-reports", query: parameters?.ToQuery());
    }

    private async Task<T> RequestAsync<T>(
        HttpMethod method,
        string path,
        object? body = null,
        IReadOnlyList<KeyValuePair<string, string>>? query = null)
    {
        var json = await SendRequestAsync(method, path, body, query);
        return JsonSerializer.Deserialize<T>(json, _jsonOptions)
               ?? throw new HttpException("Failed to decode JSON response: empty body", 200);
    }

    private async Task<string> SendRequestAsync(
        HttpMethod method,
        string path,
        object? body = null,
        IReadOnlyList<KeyValuePair<string, string>>? query = null)
    {
        try
        {
            var url = AppendQuery(BuildUrl(path), query);
            var request = new HttpRequestMessage(method, url);

            if (body != null)
            {
                var jsonBody = JsonSerializer.Serialize(body, _jsonOptions);
                _logger?.LogDebug("Request body: {RequestBody}", jsonBody);
                request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            }

            var response = await _httpClient.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();
            return HandleResponse(response, responseBody, url);
        }
        catch (HttpRequestException ex)
        {
            throw new HttpException($"HTTP request failed: {ex.Message}", 0, ex);
        }
    }

    private string BuildUrl(string endpoint)
    {
        var cleanBaseUrl = _baseUrl.EndsWith("/") ? _baseUrl[..^1] : _baseUrl;
        var cleanEndpoint = endpoint.StartsWith("/") ? endpoint : $"/{endpoint}";
        return $"{cleanBaseUrl}/{ApiVersion}{cleanEndpoint}";
    }

    private static string AppendQuery(string url, IReadOnlyList<KeyValuePair<string, string>>? query)
    {
        if (query == null || query.Count == 0)
            return url;

        var parts = query
            .Where(kv => !string.IsNullOrEmpty(kv.Value))
            .Select(kv => $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value)}")
            .ToList();

        return parts.Count == 0 ? url : $"{url}?{string.Join("&", parts)}";
    }

    private static string HandleResponse(HttpResponseMessage response, string responseBody, string url)
    {
        var statusCode = (int)response.StatusCode;

        if (statusCode == 404)
        {
            throw new HttpException(
                $"API endpoint not found (404). Check your base URL. Requested: {url}",
                statusCode
            );
        }

        Dictionary<string, object>? data = null;
        try
        {
            if (!string.IsNullOrWhiteSpace(responseBody))
            {
                data = JsonSerializer.Deserialize<Dictionary<string, object>>(responseBody);
            }
        }
        catch (JsonException ex)
        {
            var truncatedBody = responseBody.Length > 500 ? responseBody[..500] + "..." : responseBody;
            throw new HttpException(
                $"Failed to decode JSON response: {ex.Message}. Response body: {truncatedBody}. URL: {url}",
                statusCode,
                ex
            );
        }

        if (statusCode >= 200 && statusCode < 300)
            return responseBody;

        var errorMessage = data?.GetValueOrDefault("error")?.ToString() ?? "Unknown API error";
        var details = data?.GetValueOrDefault("details")?.ToString();
        var fullError = string.IsNullOrEmpty(details) ? errorMessage : $"{errorMessage} - {details}";

        throw new ApiException(
            $"API request failed ({statusCode}): {fullError}. URL: {url}",
            statusCode,
            fullError
        );
    }

    /// <summary>
    /// Disposes the HTTP client.
    /// </summary>
    public void Dispose()
    {
        _httpClient?.Dispose();
    }
}
