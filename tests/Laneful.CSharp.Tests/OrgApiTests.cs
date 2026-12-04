using System.Net;
using System.Text.Json;
using Laneful.Exceptions;
using Laneful.Models;
using Xunit;

namespace Laneful.Tests;

public class OrgApiTests
{
    public static IEnumerable<object?[]> Requests()
    {
        object?[] Case(string name, Func<LanefulOrgClient, Task> call, string method, string pathAndQuery, string? body) =>
            new object?[] { name, call, method, pathAndQuery, body };

        yield return Case("ListWorkspaces", c => c.ListWorkspacesAsync(new ListWorkspacesParams { Limit = 10, FilterName = "prod" }), "GET", "/v1/workspaces?limit=10&filter%5Bname%5D=prod", null);
        yield return Case("CreateWorkspace", c => c.CreateWorkspaceAsync("w"), "POST", "/v1/workspaces", """{"name":"w"}""");
        yield return Case("UpdateWorkspace", c => c.UpdateWorkspaceAsync(3, "w"), "PUT", "/v1/workspaces", """{"workspace_id":3,"name":"w"}""");
        yield return Case("DeleteWorkspace", c => c.DeleteWorkspaceAsync(3), "DELETE", "/v1/workspaces/3", null);
        yield return Case("ListLanes", c => c.ListLanesAsync(new ListLanesParams { Type = "relay" }), "GET", "/v1/lanes?type=relay", null);
        yield return Case("CreateLane ip", c => c.CreateLaneAsync(CreateLaneRequest.ForIpLane("t")), "POST", "/v1/lanes", """{"title":"t","ip_lane":{}}""");
        yield return Case("CreateLane relay", c => c.CreateLaneAsync(CreateLaneRequest.ForRelayLane("t", new CreateRelayLane { Hostname = "h", Username = "u", Password = "p", Port = 465, UseTls = true })), "POST", "/v1/lanes", """{"title":"t","relay_lane":{"hostname":"h","username":"u","password":"p","port":465,"use_tls":true}}""");
        yield return Case("GetLane", c => c.GetLaneAsync("l1"), "GET", "/v1/lanes/l1", null);
        yield return Case("DeleteLane", c => c.DeleteLaneAsync("l1"), "DELETE", "/v1/lanes/l1", null);
        yield return Case("ListTracks", c => c.ListTracksAsync(new PageParams { Cursor = "c" }), "GET", "/v1/tracks?cursor=c", null);
        yield return Case("CreateTrack", c => c.CreateTrackAsync(new CreateTrackRequest { Title = "t", LaneIds = new() { "l1" } }), "POST", "/v1/tracks", """{"title":"t","lane_ids":["l1"]}""");
        yield return Case("GetTrack", c => c.GetTrackAsync("t1"), "GET", "/v1/tracks/t1", null);
        yield return Case("UpdateTrack", c => c.UpdateTrackAsync("t1", new UpdateTrackRequest { AddLaneIds = new() { "l2" }, Tags = new() }), "PATCH", "/v1/tracks/t1", """{"add_lane_ids":["l2"],"tags":[]}""");
        yield return Case("DeleteTrack", c => c.DeleteTrackAsync("t1"), "DELETE", "/v1/tracks/t1", null);
        yield return Case("ListTrackLanes", c => c.ListTrackLanesAsync("t1", new PageParams { Limit = 5 }), "GET", "/v1/tracks/t1/lanes?limit=5", null);
        yield return Case("GetEmailUsage", c => c.GetEmailUsageAsync(new TimeSeriesParams { WorkspaceIds = new long[] { 1, 2 }, StartDate = "2026-11-01", Granularity = "month" }), "GET", "/v1/usage/emails?workspace_ids=1&workspace_ids=2&start_date=2026-11-01&granularity=month", null);
        yield return Case("GetEmailStats", c => c.GetEmailStatsAsync(), "GET", "/v1/stats/emails", null);
        yield return Case("ListWebhooks", c => c.ListWebhooksAsync(1), "GET", "/v1/workspaces/1/webhooks", null);
        yield return Case("CreateWebhook", c => c.CreateWebhookAsync(1, new WebhookConfigRequest { WebhookUrl = "https://x", EventTypes = new() }), "POST", "/v1/workspaces/1/webhooks", """{"webhook_url":"https://x","event_types":[]}""");
        yield return Case("GetWebhook", c => c.GetWebhookAsync(1, 9), "GET", "/v1/workspaces/1/webhooks/9", null);
        yield return Case("UpdateWebhook", c => c.UpdateWebhookAsync(1, 9, new WebhookConfigRequest { WebhookUrl = "https://x", EventTypes = new() { "bounce" }, BatchMode = true, TransformationType = "sendgrid" }), "PATCH", "/v1/workspaces/1/webhooks/9", """{"webhook_url":"https://x","event_types":["bounce"],"batch_mode":true,"transformation_type":"sendgrid"}""");
        yield return Case("DeleteWebhook", c => c.DeleteWebhookAsync(1, 9), "DELETE", "/v1/workspaces/1/webhooks/9", null);
        yield return Case("GetWebhookSecret", c => c.GetWebhookSecretAsync(1, 9), "GET", "/v1/workspaces/1/webhooks/9/secret", null);
        yield return Case("ListBounces", c => c.ListBouncesAsync(1, new ListBouncesParams { Email = "a@b.c" }), "GET", "/v1/workspaces/1/bounces?email=a%40b.c", null);
        yield return Case("DeleteBounces", c => c.DeleteBouncesAsync(1, new[] { "a@b.c" }), "DELETE", "/v1/workspaces/1/bounces", """{"emails":["a@b.c"]}""");
        yield return Case("ListUnsubscribes", c => c.ListUnsubscribesAsync(1, new ListUnsubscribesParams { UnsubscribeGroupId = 4 }), "GET", "/v1/workspaces/1/unsubscribes?unsubscribe_group_id=4", null);
        yield return Case("DeleteUnsubscribes", c => c.DeleteUnsubscribesAsync(1, new[] { "a@b.c" }), "DELETE", "/v1/workspaces/1/unsubscribes", """{"emails":["a@b.c"]}""");
        yield return Case("ListApiKeys", c => c.ListApiKeysAsync(1), "GET", "/v1/workspaces/1/api_keys", null);
        yield return Case("CreateApiKey", c => c.CreateApiKeyAsync(1, new ApiKeyRequest { Name = "k", TrackId = "t1" }), "POST", "/v1/workspaces/1/api_keys", """{"name":"k","track_id":"t1"}""");
        yield return Case("GetApiKey", c => c.GetApiKeyAsync(1, "k1"), "GET", "/v1/workspaces/1/api_keys/k1", null);
        yield return Case("UpdateApiKey", c => c.UpdateApiKeyAsync(1, "k1", new ApiKeyRequest { AllowedIps = new() }), "PATCH", "/v1/workspaces/1/api_keys/k1", """{"allowed_ips":[]}""");
        yield return Case("DeleteApiKey", c => c.DeleteApiKeyAsync(1, "k1"), "DELETE", "/v1/workspaces/1/api_keys/k1", null);
        yield return Case("ListDomainFleetRadar", c => c.ListDomainFleetRadarAsync(new ListDomainFleetRadarParams { Days = 7 }), "GET", "/v1/analytics/radar/domain-fleet?days=7", null);
        yield return Case("GetQueueDepth", c => c.GetQueueDepthAsync("t1"), "GET", "/v1/analytics/queue-depth?track_id=t1", null);
        yield return Case("ListGooglePostmasterDomainStats", c => c.ListGooglePostmasterDomainStatsAsync(new GooglePostmasterParams { Domain = "example.com", EndDate = "2026-11-01" }), "GET", "/v1/analytics/google-postmaster/domain-stats?domain=example.com&end_date=2026-11-01", null);
        yield return Case("ListGooglePostmasterComplianceReports", c => c.ListGooglePostmasterComplianceReportsAsync(new GooglePostmasterParams { LatestOnly = true }), "GET", "/v1/analytics/google-postmaster/compliance-reports?latest_only=true", null);
    }

    [Theory]
    [MemberData(nameof(Requests))]
    public async Task SendsTheRightRequest(string name, Func<LanefulOrgClient, Task> call, string method, string pathAndQuery, string? body)
    {
        var json = name switch
        {
            "CreateTrack" or "GetTrack" or "UpdateTrack" => """{"track":{}}""",
            "GetWebhook" or "UpdateWebhook" => """{"webhook":{}}""",
            "CreateApiKey" or "GetApiKey" or "UpdateApiKey" => """{"api_key":{}}""",
            _ => "{}"
        };
        var (client, handler) = TestClient.CreateOrg(json);
        await call(client);

        Assert.Equal(method, handler.LastRequest!.Method.Method);
        Assert.Equal(pathAndQuery, handler.LastRequest.RequestUri!.PathAndQuery);
        if (body == null)
            Assert.Null(handler.LastBody);
        else
            Assert.True(JsonElement.DeepEquals(JsonDocument.Parse(body).RootElement, JsonDocument.Parse(handler.LastBody!).RootElement), handler.LastBody);
    }

    [Fact]
    public async Task DecodesNewResponses()
    {
        var (client, _) = TestClient.CreateOrg("""{"domain":"example.com","dns_records":[{"purpose":"dmarc","type":"TXT","name":"_dmarc.example.com.","value":"v=DMARC1;p=none;","required":true,"verified":true,"status":"verified","reports_to_laneful":false}]}""");
        var record = (await client.VerifyDomainAsync(1, "example.com")).DnsRecords[0];
        Assert.Equal("verified", record.Status);
        Assert.False(record.ReportsToLaneful);

        (client, _) = TestClient.CreateOrg("""{"webhook":{"webhook_id":9,"webhook_url":"https://x"},"signing_secret":"s3cr3t"}""");
        var created = await client.CreateWebhookAsync(1, new WebhookConfigRequest { WebhookUrl = "https://x", EventTypes = new() });
        Assert.Equal("s3cr3t", created.SigningSecret);
        Assert.Equal(9, created.Webhook.WebhookId);

        (client, _) = TestClient.CreateOrg("""{"start_date":"2026-11-01","end_date":"2026-11-01","granularity":"day","total":{"sent":5,"delivered":4},"stats":[{"start_date":"2026-11-01","end_date":"2026-11-01","opens":2}]}""");
        var stats = await client.GetEmailStatsAsync();
        Assert.Equal(4, stats.Total.Delivered);
        Assert.Equal(2, stats.Stats[0].Opens);

        (client, _) = TestClient.CreateOrg("""{"enabled":true,"complete":false,"tracks":{"t1":{"total":120,"isp":{"Gmail":80}}}}""");
        var depth = await client.GetQueueDepthAsync();
        Assert.Equal(80, depth.Tracks["t1"].Isp["Gmail"]);

        (client, _) = TestClient.CreateOrg("""{"domains":[{"domain":"example.com","workspace_id":null,"health":"critical"}],"next_cursor":"n"}""");
        var fleet = await client.ListDomainFleetRadarAsync();
        Assert.Null(fleet.Domains[0].WorkspaceId);
        Assert.Equal("n", fleet.NextCursor);

        (client, _) = TestClient.CreateOrg("""{"signing_secret":"abc"}""");
        Assert.Equal("abc", await client.GetWebhookSecretAsync(1, 9));
    }

    [Fact]
    public async Task VerifyDomain_ExposesStatusCode()
    {
        var handler = new ScriptedHandler("""{"error":"not issued yet"}""", HttpStatusCode.ServiceUnavailable);
        var client = new LanefulOrgClient("token", new HttpClient(handler), baseUrl: "https://api.example.com");
        var ex = await Assert.ThrowsAsync<ApiException>(() => client.VerifyDomainAsync(1, "example.com"));
        Assert.Equal(503, ex.StatusCode);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, """{"message":"request body has an error"}""", "request body has an error")]
    [InlineData(HttpStatusCode.BadRequest, """{"error":"relay_auth_failed","message":"SMTP authentication failed"}""", "relay_auth_failed: SMTP authentication failed")]
    [InlineData(HttpStatusCode.NotFound, """{"code":404,"error":"Workspace not found"}""", "Workspace not found")]
    public async Task ApiError_ReadsErrorAndMessage(HttpStatusCode status, string body, string expected)
    {
        var handler = new ScriptedHandler(body, status);
        var client = new LanefulOrgClient("token", new HttpClient(handler), baseUrl: "https://api.example.com");
        var ex = await Assert.ThrowsAsync<ApiException>(() => client.DeleteWorkspaceAsync(9));
        Assert.Equal((int)status, ex.StatusCode);
        Assert.Equal(expected, ex.ErrorMessage);
    }

    [Fact]
    public async Task NotFoundWithoutBody_PointsAtBaseUrl()
    {
        var handler = new ScriptedHandler("Not Found", HttpStatusCode.NotFound);
        var client = new LanefulOrgClient("token", new HttpClient(handler), baseUrl: "https://api.example.com");
        var ex = await Assert.ThrowsAsync<HttpException>(() => client.DeleteWorkspaceAsync(9));
        Assert.Contains("Check your base URL", ex.Message);
    }

    [Fact]
    public async Task SendEmail_IncludesSkipSuppressions()
    {
        var (client, handler) = TestClient.Create("""{"status":"accepted"}""");
        await client.SendEmailAsync(TestClient.SampleEmail(), new MailSettings { SkipSuppressions = true });
        Assert.Contains("\"skip_suppressions\":true", handler.LastBody);
    }

    [Fact]
    public async Task OrgClient_DefaultsToOrganizationHost()
    {
        var handler = new ScriptedHandler("""{"workspaces":[]}""");
        var client = new LanefulOrgClient("token", new HttpClient(handler));
        await client.ListWorkspacesAsync();
        Assert.Equal("https://api.laneful.net/v1/workspaces", handler.LastRequest!.RequestUri!.ToString());
        Assert.Equal("https://api.laneful.net", LanefulOrgClient.DefaultBaseUrl);
    }

    [Fact]
    public void Clients_KeepTheirOwnMethods()
    {
        Assert.Null(typeof(LanefulClient).GetMethod("ListDomainsAsync"));
        Assert.Null(typeof(LanefulOrgClient).GetMethod("SendEmailAsync"));
    }
}
