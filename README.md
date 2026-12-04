# Laneful C# SDK

A C# client library for the Laneful email API, built with modern C# features and .NET 9.

## Requirements

- .NET 9.0 or higher
- C# 12.0 or higher

## Installation

### NuGet Package

```bash
dotnet add package Laneful.CSharp
```

### Building from Source

```bash
git clone https://github.com/lanefulhq/laneful-csharp.git
cd laneful-csharp
dotnet build
```

## Two clients

Laneful has two APIs on different hosts, and each takes its own kind of API key, so the SDK has two clients:

| Client | Host | API key type | Use it for |
| --- | --- | --- | --- |
| `LanefulClient` | your account's sending host, e.g. `https://your-endpoint.send.laneful.net` | `send_only` or `full_access` | sending email |
| `LanefulOrgClient` | `https://api.laneful.net` | `api_only`, `read_only` or `full_access` | workspaces, lanes, tracks, domains, unsubscribe groups, webhooks, suppressions, API keys, usage and analytics |

Only a `full_access` key works with both. An organization API key scoped to one workspace can only call that
workspace's endpoints; the organization-wide ones (workspaces, lanes, tracks, usage and analytics) need a key for
the whole organization.

A `read_only` key can call only the methods that read (GET), and can't read a webhook's signing
secret; anything else is rejected with a 403.

```csharp
var client = new LanefulClient(sendingBaseUrl, sendKey);
var org = new LanefulOrgClient(orgKey); // https://api.laneful.net
```

### Upgrading from 1.x

2.0 moves every organization method (domains, unsubscribe groups, analytics and the rest) from `LanefulClient` to
`LanefulOrgClient`. Sending is unchanged. Replace `new LanefulClient("https://api.laneful.net", key)` with
`new LanefulOrgClient(key)`.

## Quick Start

```csharp
using Laneful;
using Laneful.Models;

// Create client
var client = new LanefulClient(
    "https://your-endpoint.send.laneful.net",
    "your-auth-token"
);

// Create email
var email = new Email.Builder()
    .From(new Address("sender@example.com", "Your Name"))
    .To(new Address("recipient@example.com", "Recipient Name"))
    .Subject("Hello from Laneful C# SDK")
    .TextContent("This is a test email.")
    .HtmlContent("<h1>This is a test email.</h1>")
    .Build();

// Send email
try
{
    var response = await client.SendEmailAsync(email);
    Console.WriteLine("Email sent successfully");
}
catch (Exception ex)
{
    Console.WriteLine($"Failed to send email: {ex.Message}");
}
```

## Features

- Send single or multiple emails
- Plain text and HTML content
- Email templates with dynamic data
- File attachments
- Email tracking (opens, clicks, unsubscribes)
- Custom headers and reply-to addresses
- Visible `from_header` and request-level `mail_settings`
- Scheduled sending
- Webhook signature verification
- Domain management (list, create, verify, update email track, delete)
- Unsubscribe groups
- Deliverability analytics (spam-ratio radar, Google Postmaster, Microsoft SNDS)
- Modern .NET 9 features (records, pattern matching, etc.)
- Async/await support
- Comprehensive error handling
- Logging support

## Examples

### Template Email

```csharp
var email = new Email.Builder()
    .From(new Address("sender@example.com"))
    .To(new Address("user@example.com"))
    .Subject("Welcome!") // Required, also for template emails
    .TemplateId("welcome-template")
    .TemplateData(new Dictionary<string, object>
    {
        ["name"] = "John Doe",
        ["company"] = "Acme Corp"
    })
    .Build();

var response = await client.SendEmailAsync(email);
```

### Email with Attachments

```csharp
// Create attachment from file
var attachment = Attachment.FromFile("/path/to/document.pdf");

var email = new Email.Builder()
    .From(new Address("sender@example.com"))
    .To(new Address("user@example.com"))
    .Subject("Document Attached")
    .TextContent("Please find the document attached.")
    .Attachment(attachment)
    .Build();

var response = await client.SendEmailAsync(email);
```

### Email with Tracking

```csharp
var tracking = new TrackingSettings(opens: true, clicks: true, unsubscribes: true);

var email = new Email.Builder()
    .From(new Address("sender@example.com"))
    .To(new Address("user@example.com"))
    .Subject("Tracked Email")
    .HtmlContent("<p>This email is tracked.</p>")
    .Tracking(tracking)
    .Build();

var response = await client.SendEmailAsync(email);
```

### Multiple Recipients

```csharp
var email = new Email.Builder()
    .From(new Address("sender@example.com"))
    .To(new Address("user1@example.com"))
    .To(new Address("user2@example.com", "User Two"))
    .Cc(new Address("cc@example.com"))
    .Bcc(new Address("bcc@example.com"))
    .Subject("Multiple Recipients")
    .TextContent("This email has multiple recipients.")
    .Build();

var response = await client.SendEmailAsync(email);
```

### Scheduled Email

```csharp
// Schedule for 24 hours from now
var sendTime = DateTimeOffset.UtcNow.AddHours(24).ToUnixTimeSeconds();

var email = new Email.Builder()
    .From(new Address("sender@example.com"))
    .To(new Address("user@example.com"))
    .Subject("Scheduled Email")
    .TextContent("This email was scheduled.")
    .SendTime(sendTime)
    .Build();

var response = await client.SendEmailAsync(email);
```

### Multiple Emails

```csharp
var emails = new[]
{
    new Email.Builder()
        .From(new Address("sender@example.com"))
        .To(new Address("user1@example.com"))
        .Subject("Email 1")
        .TextContent("First email content.")
        .Build(),
    new Email.Builder()
        .From(new Address("sender@example.com"))
        .To(new Address("user2@example.com"))
        .Subject("Email 2")
        .TextContent("Second email content.")
        .Build()
};

var response = await client.SendEmailsAsync(emails);
```

### Visible From header

```csharp
var email = new Email.Builder()
    .From(new Address("sender@example.com", "Your Name"))
    .To(new Address("user@example.com"))
    .Subject("Hello")
    .TextContent("Hello")
    .FromHeader(new Address("newsletter@example.com", "Newsletter"))
    .Build();
```

### Mail settings (sandbox and message IDs)

```csharp
var response = await client.SendEmailAsync(
    email,
    new MailSettings(sandboxMode: true, returnMessageIds: true)
);
// response["message_ids"] is present when returnMessageIds is true
```

Set `SkipSuppressions` to send even to addresses on the workspace's bounce and unsubscribe suppression lists, for senders that keep their own suppression list. Sandbox mode skips validation of the emails and the API key, and returning message IDs needs exactly one recipient per email. A send that fails with HTTP 408 may already have been partly accepted: retry it with the same idempotency key.


### Duplicate send protection

Set an idempotency key (1 to 36 bytes) and reuse it when you retry a send, for example after a timeout. The client does not retry on its own.

```csharp
var response = await client.SendEmailAsync(
    email,
    new MailSettings { IdempotencyKey = $"order-{orderId}" }
);
```

Laneful remembers a key per organization for one hour. A repeated request with the same key gets status `accepted` with no message IDs and sends nothing, even if the emails differ, so use a new key for every distinct send. Detection is best effort. A request that fails with HTTP 500 doesn't keep its key, so a retry with it is processed as a new request: before resending after a 500, check your webhook events (a `request` event means Laneful accepted the email). Sandbox mode requests are not deduplicated. A key outside 1 to 36 bytes throws `ValidationException`.

### Tracking with an unsubscribe group

```csharp
var tracking = new TrackingSettings(
    opens: true,
    clicks: true,
    unsubscribes: true,
    unsubscribeGroupId: 123,
    // ignored if unsubscribeGroupId is set
    unsubscribeGroupName: "Newsletters"
);
```

### Custom Timeout

```csharp
var client = new LanefulClient(
    "https://your-endpoint.send.laneful.net",
    "your-auth-token",
    TimeSpan.FromSeconds(60) // 60 second timeout
);
```

### With Logging

```csharp
using Microsoft.Extensions.Logging;

var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
var logger = loggerFactory.CreateLogger<LanefulClient>();

var client = new LanefulClient(
    "https://your-endpoint.send.laneful.net",
    "your-auth-token",
    logger: logger
);
```

## Webhook Verification

```csharp
using Laneful.Webhooks;

// In your webhook handler
using var reader = new StreamReader(request.Body);
var payload = await reader.ReadToEndAsync(); // Get the raw request body
var signature = request.Headers["x-webhook-signature"].FirstOrDefault();
var secret = "your-webhook-secret";

if (WebhookVerifier.VerifySignature(secret, payload, signature))
{
    var webhookData = WebhookVerifier.ParseWebhookPayload(payload);
    foreach (var evt in webhookData.Events)
    {
        switch (evt.GetValueOrDefault("event")?.ToString())
        {
            case "request":
                // Handle send request accepted
                break;
            case "delivery":
                // Handle email delivered
                break;
            // Add other event types as needed
        }
    }
}
else
{
    // Invalid signature
    return BadRequest();
}
```

Each parsed event contains every field Laneful sends. Every event has `id`, `event`, `email`, `message_id`, `lane_id`, `tag`, `timestamp` and `metadata` (the `WebhookData` sent with the email); `lane_id` is empty on `request` events. Event-specific fields such as `url`, `client_ip`, `is_machine`, `code`, `is_hard`, `classification`, `reason` and `mx_host` are included too. `id` is unique per event and stays the same when Laneful delivers the event again on retry or in a batch, so use it to skip events you have already processed. Events of types the SDK doesn't list are kept rather than rejecting the payload, so skip the ones you don't handle.

See [`examples/WebhookReceiverExample.cs`](examples/WebhookReceiverExample.cs) for a runnable HTTP receiver (`LANEFUL_WEBHOOK_SECRET=... dotnet run --project examples -- WebhookReceiverExample`).

## Error Handling

```csharp
try
{
    var response = await client.SendEmailAsync(email);
    Console.WriteLine("Email sent successfully");
}
catch (ValidationException ex)
{
    // Invalid input data
    Console.WriteLine($"Validation error: {ex.Message}");
}
catch (ApiException ex)
{
    // API returned an error
    Console.WriteLine($"API error: {ex.Message}");
    Console.WriteLine($"Status code: {ex.StatusCode}");
    Console.WriteLine($"Error message: {ex.ErrorMessage}");
}
catch (HttpException ex)
{
    // Network or HTTP-level error
    Console.WriteLine($"HTTP error: {ex.Message}");
    Console.WriteLine($"Status code: {ex.StatusCode}");
}
catch (Exception ex)
{
    // Other unexpected errors
    Console.WriteLine($"Unexpected error: {ex.Message}");
}
```

## API Reference

### LanefulClient

#### Constructors

- `LanefulClient(string baseUrl, string authToken, HttpClient? httpClient = null, ILogger<LanefulClient>? logger = null)` - Creates client with default timeout (30 seconds)
- `LanefulClient(string baseUrl, string authToken, TimeSpan timeout, HttpClient? httpClient = null, ILogger<LanefulClient>? logger = null)` - Creates client with custom timeout

To pass only a logger, name the argument: `new LanefulClient(baseUrl, authToken, logger: logger)`.

#### Methods

- `Task<Dictionary<string, object>> SendEmailAsync(Email email, MailSettings? settings = null)` - Sends a single email
- `Task<Dictionary<string, object>> SendEmailsAsync(IEnumerable<Email> emails, MailSettings? settings = null)` - Sends multiple emails
- `void Dispose()` - Disposes the HTTP client

### LanefulOrgClient

#### Constructors

- `LanefulOrgClient(string authToken, HttpClient? httpClient = null, ILogger<LanefulOrgClient>? logger = null, string baseUrl = "https://api.laneful.net")` - Creates client with default timeout (30 seconds)
- `LanefulOrgClient(string authToken, TimeSpan timeout, HttpClient? httpClient = null, ILogger<LanefulOrgClient>? logger = null, string baseUrl = "https://api.laneful.net")` - Creates client with custom timeout

Pass `baseUrl` only to point the client at another host, such as a test server.

#### Methods

Everything in [Domain, unsubscribe groups, and analytics](#domain-unsubscribe-groups-and-analytics), including:

- `Task<ListUnsubscribeGroupsResponse> ListUnsubscribeGroupsAsync(long workspaceId, ListUnsubscribeGroupsParams? parameters = null)`
- `Task<UnsubscribeGroup> CreateUnsubscribeGroupAsync(long workspaceId, string name)`
- `Task<UnsubscribeGroup> UpdateUnsubscribeGroupAsync(long workspaceId, long unsubscribeGroupId, string name)`
- `Task<ListDomainsResponse> ListDomainsAsync(long workspaceId, ListDomainsParams? parameters = null)`
- `Task<Domain> GetDomainAsync(long workspaceId, string domain)`
- `Task<Domain> CreateDomainAsync(long workspaceId, CreateDomainRequest request)`
- `Task<Domain> UpdateDomainAsync(long workspaceId, string domain, UpdateDomainRequest request)`
- `Task<Domain> VerifyDomainAsync(long workspaceId, string domain)`
- `Task<SuccessResponse> DeleteDomainAsync(long workspaceId, string domain)`
- `Task<ListDomainSpamRatioRadarResponse> ListDomainSpamRatioRadarAsync(ListDomainSpamRatioRadarParams? parameters = null)`
- `Task<ListGooglePostmasterSpamReportsResponse> ListGooglePostmasterSpamReportsAsync(ListGooglePostmasterSpamReportsParams? parameters = null)`
- `Task<ListSndsReportsResponse> ListSndsReportsAsync(ListSndsReportsParams? parameters = null)`
- Workspaces, lanes, tracks, usage and stats, webhooks, bounces and unsubscribes, API keys, the domain fleet radar,
  queue depth and Google Postmaster domain stats and compliance reports
- `void Dispose()` - Disposes the HTTP client

### Email.Builder

#### Required Fields

- `From(Address from)` - Sender address

#### Optional Fields

- `To(Address to)` / `To(string email, string? name)` - Recipient addresses
- `Cc(Address cc)` / `Cc(string email, string? name)` - CC addresses
- `Bcc(Address bcc)` / `Bcc(string email, string? name)` - BCC addresses
- `Subject(string subject)` - Email subject
- `TextContent(string? textContent)` - Plain text content
- `HtmlContent(string? htmlContent)` - HTML content
- `TemplateId(string? templateId)` - Template ID
- `TemplateData(Dictionary<string, object>? templateData)` - Template data
- `Attachment(Attachment attachment)` - File attachments
- `Headers(Dictionary<string, string>? headers)` - Custom headers
- `ReplyTo(Address? replyTo)` / `ReplyTo(string email, string? name)` - Reply-to address
- `SendTime(long? sendTime)` - Scheduled send time (Unix timestamp)
- `WebhookData(Dictionary<string, string>? webhookData)` - Webhook data
- `Tag(string? tag)` - Email tag
- `Tracking(TrackingSettings? tracking)` - Tracking settings
- `FromHeader(Address? fromHeader)` / `FromHeader(string email, string? name)` - Visible From header

### Address

- `Address(string email, string? name)` - Creates address with email and optional name

### Attachment

- `Attachment.FromFile(string filePath)` - Creates attachment from file
- `Attachment(string filename, string contentType, string content)` - Creates attachment from raw data

### TrackingSettings

- `TrackingSettings(bool opens, bool clicks, bool unsubscribes, long? unsubscribeGroupId = null, string? unsubscribeGroupName = null)` - Creates tracking settings

### MailSettings

- `MailSettings(bool? sandboxMode = null, bool? returnMessageIds = null)` - Request-level send options
- `string? IdempotencyKey { get; init; }` - Duplicate send protection key (1 to 36 bytes)

## Domain, unsubscribe groups, and analytics

These endpoints are on `LanefulOrgClient`, which calls the organization API host with an `api_only`, `read_only` or
`full_access` key:

```csharp
var org = new LanefulOrgClient("your-org-api-key");
```

### Unsubscribe groups

```csharp
var groups = await org.ListUnsubscribeGroupsAsync(42, new ListUnsubscribeGroupsParams { Limit = 50 });
var created = await org.CreateUnsubscribeGroupAsync(42, "Newsletters");
var updated = await org.UpdateUnsubscribeGroupAsync(42, created.UnsubscribeGroupId, "Weekly Newsletters");
```

### Domains

```csharp
var list = await org.ListDomainsAsync(42, new ListDomainsParams { Limit = 50 });
var domain = await org.CreateDomainAsync(42, new CreateDomainRequest(
    "mydomain.com",
    "tracking",
    "return-path"));
domain = await org.GetDomainAsync(42, "mydomain.com");
domain = await org.VerifyDomainAsync(42, "mydomain.com");

// Set the email track; pass "" to clear it, or omit EmailTrackId to leave it unchanged
domain = await org.UpdateDomainAsync(
    42,
    "mydomain.com",
    new UpdateDomainRequest("e59f0a35-05bc-4516-b585-c06f69c3e67e"));

await org.DeleteDomainAsync(42, "mydomain.com");
```

### Deliverability analytics

```csharp
var radar = await org.ListDomainSpamRatioRadarAsync(new ListDomainSpamRatioRadarParams
{
    WorkspaceIds = new[] { 1L, 2L },
    Domain = "example.com",
    StartDate = "2026-09-01",
    EndDate = "2026-09-08"
});

var postmaster = await org.ListGooglePostmasterSpamReportsAsync(
    new ListGooglePostmasterSpamReportsParams { Domain = "example.com" });

var snds = await org.ListSndsReportsAsync(new ListSndsReportsParams { Ip = "203.0.113.5" });
```

### WebhookVerifier

- `bool VerifySignature(string secret, string payload, string signature)` - Verifies webhook signature
- `string GenerateSignature(string secret, string payload)` - Generates webhook signature
- `WebhookData ParseWebhookPayload(string payload)` - Parses a single event or a batch; each event has every field Laneful sent

### Workspaces, lanes, tracks, webhooks, suppressions and API keys

`LanefulOrgClient` covers the whole Organization API. Lanes are sending paths (a dedicated IP or your own SMTP relay), tracks group lanes, and an API key sends through a track. Webhooks are limited to 5 per workspace; creating one returns its signing secret, and updating one replaces it whole, so a batch mode or transformation type you leave out resets to `false` and `laneful`. A new API key's secret is only returned when it is created. For a relay lane, TLS on means TLS from the start of the connection (implicit TLS, usually port 465); leave it off for STARTTLS (usually port 587).

```csharp
var ws = await org.CreateWorkspaceAsync("Marketing");

var lane = await org.CreateLaneAsync(new CreateLaneRequest
{
    Title = "Relay",
    RelayLane = new CreateRelayLane { Hostname = "smtp.example.com", Username = "user", Password = "secret", Port = 465, UseTls = true },
});
var track = await org.CreateTrackAsync(new CreateTrackRequest { Title = "Transactional", LaneIds = new() { lane.LaneId } });

var hook = await org.CreateWebhookAsync(ws.WorkspaceId, new WebhookConfigRequest
{
    WebhookUrl = "https://example.com/hooks/laneful",
    EventTypes = new() { "bounce", "drop" },
});
Console.WriteLine(hook.SigningSecret); // verify payloads with it

var key = await org.CreateApiKeyAsync(ws.WorkspaceId, new ApiKeyRequest { Name = "Backend", TrackId = track.TrackId });
Console.WriteLine(key.Key); // only returned now

await org.DeleteBouncesAsync(ws.WorkspaceId, new[] { "user@example.com" });
await org.DeleteUnsubscribesAsync(ws.WorkspaceId, new[] { "user@example.com" });

var stats = await org.GetEmailStatsAsync(new TimeSeriesParams { Granularity = "day" });
var fleet = await org.ListDomainFleetRadarAsync();
var depth = await org.GetQueueDepthAsync();
var reports = await org.ListGooglePostmasterComplianceReportsAsync(new GooglePostmasterParams { LatestOnly = true });
```

Email stats count events on the UTC day they happened, so a day can show more deliveries than sends. The domain fleet radar ranks every sending domain by deliverability health (worst first), and queue depth (enterprise only) shows mail waiting for delivery per track and mailbox provider. `VerifyDomainAsync` now returns each required DNS record with its status (`verified`, `missing`, `invalid` or `multiple_records`); it fails with 429 when checks are rate limited and 503 when DNS lookups are unavailable, so retry those later.


## Exception Types

- `ValidationException` - Thrown when input validation fails
- `ApiException` - Thrown when the API returns an error response
- `HttpException` - Thrown when HTTP communication fails
- `LanefulException` - Base exception class for all SDK exceptions

## .NET 9 Features Used

- **Records** - Immutable data classes with automatic methods
- **Pattern Matching** - Switch expressions and enhanced control flow
- **Nullable Reference Types** - Compile-time null safety
- **Async/Await** - Modern asynchronous programming
- **System.Text.Json** - High-performance JSON serialization
- **Top-level Statements** - Simplified program entry points
- **File Scoped Namespaces** - Cleaner namespace declarations
- **Global Using** - Simplified imports

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
