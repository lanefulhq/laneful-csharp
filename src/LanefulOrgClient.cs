using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Laneful.Exceptions;
using Laneful.Models;
using Microsoft.Extensions.Logging;

namespace Laneful;

/// <summary>
/// Client for the organization API: workspaces, lanes, tracks, domains, unsubscribe groups,
/// webhooks, bounces and unsubscribes, API keys, usage and deliverability analytics.
/// It needs an api_only, read_only or full_access API key. A key scoped to one workspace can only call
/// that workspace's endpoints.
/// </summary>
public class LanefulOrgClient : LanefulClientBase
{
    /// <summary>
    /// Host of the organization API.
    /// </summary>
    public const string DefaultBaseUrl = "https://api.laneful.net";

    /// <summary>
    /// Creates an organization API client. Pass baseUrl only to point it at another host, such as a test server.
    /// </summary>
    public LanefulOrgClient(string authToken, HttpClient? httpClient = null, ILogger<LanefulOrgClient>? logger = null, string baseUrl = DefaultBaseUrl)
        : this(authToken, DefaultTimeout, httpClient, logger, baseUrl)
    {
    }

    /// <summary>
    /// Creates an organization API client with a custom timeout.
    /// </summary>
    public LanefulOrgClient(string authToken, TimeSpan timeout, HttpClient? httpClient = null, ILogger<LanefulOrgClient>? logger = null, string baseUrl = DefaultBaseUrl)
        : base(baseUrl, authToken, timeout, httpClient, logger)
    {
    }

    /// <summary>
    /// List unsubscribe groups for a workspace.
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
    /// </summary>
    public Task<Domain> GetDomainAsync(long workspaceId, string domain)
    {
        return RequestAsync<Domain>(
            HttpMethod.Get,
            $"/workspaces/{workspaceId}/domains/{Uri.EscapeDataString(domain)}");
    }

    /// <summary>
    /// Create a sending domain in a workspace.
    /// </summary>
    public Task<Domain> CreateDomainAsync(long workspaceId, CreateDomainRequest request)
    {
        return RequestAsync<Domain>(HttpMethod.Post, $"/workspaces/{workspaceId}/domains", request);
    }

    /// <summary>
    /// Update a domain's mutable settings (currently the email track).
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
    /// </summary>
    public Task<Domain> VerifyDomainAsync(long workspaceId, string domain)
    {
        return RequestAsync<Domain>(
            HttpMethod.Post,
            $"/workspaces/{workspaceId}/domains/{Uri.EscapeDataString(domain)}/verify");
    }

    /// <summary>
    /// Delete a sending domain from a workspace.
    /// </summary>
    public Task<SuccessResponse> DeleteDomainAsync(long workspaceId, string domain)
    {
        return RequestAsync<SuccessResponse>(
            HttpMethod.Delete,
            $"/workspaces/{workspaceId}/domains/{Uri.EscapeDataString(domain)}");
    }

    /// <summary>
    /// List domains whose spam complaint ratio reached a critical level.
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
    /// </summary>
    public Task<ListWorkspacesResponse> ListWorkspacesAsync(ListWorkspacesParams? parameters = null)
    {
        return RequestAsync<ListWorkspacesResponse>(HttpMethod.Get, "/workspaces", query: parameters?.ToQuery());
    }

    /// <summary>
    /// Create a workspace.
    /// </summary>
    public Task<Workspace> CreateWorkspaceAsync(string name)
    {
        return RequestAsync<Workspace>(HttpMethod.Post, "/workspaces", new { name });
    }

    /// <summary>
    /// Rename a workspace.
    /// </summary>
    public Task<SuccessResponse> UpdateWorkspaceAsync(long workspaceId, string name)
    {
        return RequestAsync<SuccessResponse>(HttpMethod.Put, "/workspaces", new { workspace_id = workspaceId, name });
    }

    /// <summary>
    /// Delete a workspace. Its API keys, domains and webhooks are deleted immediately; its remaining
    /// data (bounces, unsubscribes, groups, templates, logs, settings) 30 days later.
    /// </summary>
    public Task<SuccessResponse> DeleteWorkspaceAsync(long workspaceId)
    {
        return RequestAsync<SuccessResponse>(HttpMethod.Delete, $"/workspaces/{workspaceId}");
    }

    /// <summary>
    /// List the organization's lanes.
    /// </summary>
    public Task<ListLanesResponse> ListLanesAsync(ListLanesParams? parameters = null)
    {
        return RequestAsync<ListLanesResponse>(HttpMethod.Get, "/lanes", query: parameters?.ToQuery());
    }

    /// <summary>
    /// Create an IP lane (<see cref="CreateLaneRequest.ForIpLane"/>) or a relay lane
    /// (<see cref="CreateLaneRequest.ForRelayLane"/>).
    /// </summary>
    public Task<CreateLaneResponse> CreateLaneAsync(CreateLaneRequest request)
    {
        return RequestAsync<CreateLaneResponse>(HttpMethod.Post, "/lanes", request);
    }

    /// <summary>
    /// Get a lane.
    /// </summary>
    public Task<Lane> GetLaneAsync(string laneId)
    {
        return RequestAsync<Lane>(HttpMethod.Get, $"/lanes/{Uri.EscapeDataString(laneId)}");
    }

    /// <summary>
    /// Delete a lane. Fails with 400 while the lane is in use.
    /// </summary>
    public Task<SuccessResponse> DeleteLaneAsync(string laneId)
    {
        return RequestAsync<SuccessResponse>(HttpMethod.Delete, $"/lanes/{Uri.EscapeDataString(laneId)}");
    }

    /// <summary>
    /// List the organization's tracks (Limit: default 50, max 100).
    /// </summary>
    public Task<ListTracksResponse> ListTracksAsync(PageParams? parameters = null)
    {
        return RequestAsync<ListTracksResponse>(HttpMethod.Get, "/tracks", query: parameters?.ToQuery());
    }

    /// <summary>
    /// Create a track, optionally with lanes.
    /// </summary>
    public async Task<Track> CreateTrackAsync(CreateTrackRequest request)
    {
        var response = await RequestAsync<TrackResponse>(HttpMethod.Post, "/tracks", request);
        return response.Track;
    }

    /// <summary>
    /// Get a track.
    /// </summary>
    public async Task<Track> GetTrackAsync(string trackId)
    {
        var response = await RequestAsync<TrackResponse>(HttpMethod.Get, $"/tracks/{Uri.EscapeDataString(trackId)}");
        return response.Track;
    }

    /// <summary>
    /// Rename a track, add or remove lanes, or replace its tags.
    /// </summary>
    public async Task<Track> UpdateTrackAsync(string trackId, UpdateTrackRequest request)
    {
        var response = await RequestAsync<TrackResponse>(HttpMethod.Patch, $"/tracks/{Uri.EscapeDataString(trackId)}", request);
        return response.Track;
    }

    /// <summary>
    /// Delete a track. Fails with 400 while the track is in use.
    /// </summary>
    public Task<SuccessResponse> DeleteTrackAsync(string trackId)
    {
        return RequestAsync<SuccessResponse>(HttpMethod.Delete, $"/tracks/{Uri.EscapeDataString(trackId)}");
    }

    /// <summary>
    /// List a track's lanes.
    /// </summary>
    public Task<ListLanesResponse> ListTrackLanesAsync(string trackId, PageParams? parameters = null)
    {
        return RequestAsync<ListLanesResponse>(HttpMethod.Get, $"/tracks/{Uri.EscapeDataString(trackId)}/lanes", query: parameters?.ToQuery());
    }

    /// <summary>
    /// How many emails the organization sent, per UTC day or month. An email counts as sent when
    /// Laneful accepts the send request.
    /// </summary>
    public Task<EmailUsage> GetEmailUsageAsync(TimeSeriesParams? parameters = null)
    {
        return RequestAsync<EmailUsage>(HttpMethod.Get, "/usage/emails", query: parameters?.ToQuery());
    }

    /// <summary>
    /// Deliveries, bounces, drops, spam complaints, unsubscribes, opens and clicks of the
    /// organization's email, per UTC day or month.
    /// </summary>
    public Task<EmailStats> GetEmailStatsAsync(TimeSeriesParams? parameters = null)
    {
        return RequestAsync<EmailStats>(HttpMethod.Get, "/stats/emails", query: parameters?.ToQuery());
    }

    /// <summary>
    /// List a workspace's webhooks.
    /// </summary>
    public async Task<List<WebhookConfig>> ListWebhooksAsync(long workspaceId)
    {
        var response = await RequestAsync<ListWebhooksResponse>(HttpMethod.Get, $"/workspaces/{workspaceId}/webhooks");
        return response.Webhooks;
    }

    /// <summary>
    /// Create a webhook (at most 5 per workspace) and return it with its signing secret.
    /// </summary>
    public Task<CreateWebhookResponse> CreateWebhookAsync(long workspaceId, WebhookConfigRequest request)
    {
        return RequestAsync<CreateWebhookResponse>(HttpMethod.Post, $"/workspaces/{workspaceId}/webhooks", request);
    }

    /// <summary>
    /// Get a webhook.
    /// </summary>
    public async Task<WebhookConfig> GetWebhookAsync(long workspaceId, long webhookId)
    {
        var response = await RequestAsync<WebhookConfigResponse>(HttpMethod.Get, $"/workspaces/{workspaceId}/webhooks/{webhookId}");
        return response.Webhook;
    }

    /// <summary>
    /// Replace a webhook's configuration; null BatchMode and TransformationType reset to false and
    /// "laneful".
    /// </summary>
    public async Task<WebhookConfig> UpdateWebhookAsync(long workspaceId, long webhookId, WebhookConfigRequest request)
    {
        var response = await RequestAsync<WebhookConfigResponse>(HttpMethod.Patch, $"/workspaces/{workspaceId}/webhooks/{webhookId}", request);
        return response.Webhook;
    }

    /// <summary>
    /// Delete a webhook.
    /// </summary>
    public Task<SuccessResponse> DeleteWebhookAsync(long workspaceId, long webhookId)
    {
        return RequestAsync<SuccessResponse>(HttpMethod.Delete, $"/workspaces/{workspaceId}/webhooks/{webhookId}");
    }

    /// <summary>
    /// Read a webhook's signing secret. Read Only organization keys can't call this.
    /// </summary>
    public async Task<string> GetWebhookSecretAsync(long workspaceId, long webhookId)
    {
        var response = await RequestAsync<WebhookSecretResponse>(HttpMethod.Get, $"/workspaces/{workspaceId}/webhooks/{webhookId}/secret");
        return response.SigningSecret;
    }

    /// <summary>
    /// List a workspace's bounces.
    /// </summary>
    public Task<ListBouncesResponse> ListBouncesAsync(long workspaceId, ListBouncesParams? parameters = null)
    {
        return RequestAsync<ListBouncesResponse>(HttpMethod.Get, $"/workspaces/{workspaceId}/bounces", query: parameters?.ToQuery());
    }

    /// <summary>
    /// Remove addresses from a workspace's bounce list, so email is sent to them again.
    /// </summary>
    public Task<SuccessResponse> DeleteBouncesAsync(long workspaceId, IEnumerable<string> emails)
    {
        return RequestAsync<SuccessResponse>(HttpMethod.Delete, $"/workspaces/{workspaceId}/bounces", new { emails = emails.ToList() });
    }

    /// <summary>
    /// List a workspace's unsubscribes.
    /// </summary>
    public Task<ListUnsubscribesResponse> ListUnsubscribesAsync(long workspaceId, ListUnsubscribesParams? parameters = null)
    {
        return RequestAsync<ListUnsubscribesResponse>(HttpMethod.Get, $"/workspaces/{workspaceId}/unsubscribes", query: parameters?.ToQuery());
    }

    /// <summary>
    /// Remove addresses from a workspace's unsubscribe list.
    /// </summary>
    public Task<SuccessResponse> DeleteUnsubscribesAsync(long workspaceId, IEnumerable<string> emails)
    {
        return RequestAsync<SuccessResponse>(HttpMethod.Delete, $"/workspaces/{workspaceId}/unsubscribes", new { emails = emails.ToList() });
    }

    /// <summary>
    /// List a workspace's API keys (without their secrets).
    /// </summary>
    public async Task<List<ApiKey>> ListApiKeysAsync(long workspaceId)
    {
        var response = await RequestAsync<ListApiKeysResponse>(HttpMethod.Get, $"/workspaces/{workspaceId}/api_keys");
        return response.ApiKeys;
    }

    /// <summary>
    /// Create an API key. The returned Key is the only time the secret is returned.
    /// </summary>
    public async Task<ApiKey> CreateApiKeyAsync(long workspaceId, ApiKeyRequest request)
    {
        var response = await RequestAsync<ApiKeyResponse>(HttpMethod.Post, $"/workspaces/{workspaceId}/api_keys", request);
        return response.ApiKey;
    }

    /// <summary>
    /// Get an API key (without its secret).
    /// </summary>
    public async Task<ApiKey> GetApiKeyAsync(long workspaceId, string apiKeyId)
    {
        var response = await RequestAsync<ApiKeyResponse>(HttpMethod.Get, $"/workspaces/{workspaceId}/api_keys/{Uri.EscapeDataString(apiKeyId)}");
        return response.ApiKey;
    }

    /// <summary>
    /// Change an API key's name, track or allowed IPs.
    /// </summary>
    public async Task<ApiKey> UpdateApiKeyAsync(long workspaceId, string apiKeyId, ApiKeyRequest request)
    {
        var response = await RequestAsync<ApiKeyResponse>(HttpMethod.Patch, $"/workspaces/{workspaceId}/api_keys/{Uri.EscapeDataString(apiKeyId)}", request);
        return response.ApiKey;
    }

    /// <summary>
    /// Delete an API key.
    /// </summary>
    public Task<SuccessResponse> DeleteApiKeyAsync(long workspaceId, string apiKeyId)
    {
        return RequestAsync<SuccessResponse>(HttpMethod.Delete, $"/workspaces/{workspaceId}/api_keys/{Uri.EscapeDataString(apiKeyId)}");
    }

    /// <summary>
    /// Deliverability health of every sending domain, with the evidence behind each assessment.
    /// </summary>
    public Task<ListDomainFleetRadarResponse> ListDomainFleetRadarAsync(ListDomainFleetRadarParams? parameters = null)
    {
        return RequestAsync<ListDomainFleetRadarResponse>(HttpMethod.Get, "/analytics/radar/domain-fleet", query: parameters?.ToQuery());
    }

    /// <summary>
    /// Mail queued for delivery per track and mailbox provider (enterprise only).
    /// </summary>
    public Task<QueueDepth> GetQueueDepthAsync(string? trackId = null)
    {
        return RequestAsync<QueueDepth>(HttpMethod.Get, "/analytics/queue-depth", query: new QueryBuilder().Add("track_id", trackId).Build());
    }

    /// <summary>
    /// Daily Google Postmaster Tools stats (spam, rejection, authentication and TLS rates).
    /// </summary>
    public Task<ListGooglePostmasterDomainStatsResponse> ListGooglePostmasterDomainStatsAsync(GooglePostmasterParams? parameters = null)
    {
        return RequestAsync<ListGooglePostmasterDomainStatsResponse>(HttpMethod.Get, "/analytics/google-postmaster/domain-stats", query: parameters?.ToQuery());
    }

    /// <summary>
    /// Google Postmaster Tools verdicts on the Gmail bulk-sender requirements.
    /// </summary>
    public Task<ListGooglePostmasterComplianceReportsResponse> ListGooglePostmasterComplianceReportsAsync(GooglePostmasterParams? parameters = null)
    {
        return RequestAsync<ListGooglePostmasterComplianceReportsResponse>(HttpMethod.Get, "/analytics/google-postmaster/compliance-reports", query: parameters?.ToQuery());
    }
}
