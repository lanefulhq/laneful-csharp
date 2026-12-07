using System.Text.Json.Serialization;

namespace Laneful.Models;

/// <summary>
/// A webhook endpoint of a workspace, managed with the Organization API. TransformationType is
/// laneful, mailgun or sendgrid; an empty EventTypes subscribes to all events.
/// </summary>
public sealed class WebhookConfig
{
    [JsonPropertyName("webhook_id")]
    public long WebhookId { get; init; }

    [JsonPropertyName("workspace_id")]
    public long WorkspaceId { get; init; }

    [JsonPropertyName("webhook_url")]
    public string WebhookUrl { get; init; } = string.Empty;

    [JsonPropertyName("event_types")]
    public List<string> EventTypes { get; init; } = new();

    [JsonPropertyName("batch_mode")]
    public bool BatchMode { get; init; }

    [JsonPropertyName("transformation_type")]
    public string TransformationType { get; init; } = string.Empty;

    [JsonPropertyName("created_at")]
    public long CreatedAt { get; init; }
}

/// <summary>
/// Creates or replaces a webhook. WebhookUrl must use https:// and be publicly reachable;
/// EventTypes may hold request, delivery, open, click, drop, spam_complaint, unsubscribe and bounce
/// (empty subscribes to all). UpdateWebhookAsync replaces the whole configuration: null BatchMode and
/// TransformationType reset to false and "laneful".
/// </summary>
public sealed class WebhookConfigRequest
{
    [JsonPropertyName("webhook_url")]
    public required string WebhookUrl { get; init; }

    [JsonPropertyName("event_types")]
    public required List<string> EventTypes { get; init; }

    [JsonPropertyName("batch_mode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? BatchMode { get; init; }

    [JsonPropertyName("transformation_type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TransformationType { get; init; }
}

/// <summary>
/// A single webhook.
/// </summary>
public sealed class WebhookConfigResponse
{
    [JsonPropertyName("webhook")]
    public WebhookConfig Webhook { get; init; } = new();
}

/// <summary>
/// A workspace's webhooks.
/// </summary>
public sealed class ListWebhooksResponse
{
    [JsonPropertyName("webhooks")]
    public List<WebhookConfig> Webhooks { get; init; } = new();
}

/// <summary>
/// A new webhook and its signing secret, which only CreateWebhookAsync and GetWebhookSecretAsync
/// return.
/// </summary>
public sealed class CreateWebhookResponse
{
    [JsonPropertyName("webhook")]
    public WebhookConfig Webhook { get; init; } = new();

    [JsonPropertyName("signing_secret")]
    public string SigningSecret { get; init; } = string.Empty;
}

/// <summary>
/// A webhook's signing secret.
/// </summary>
public sealed class WebhookSecretResponse
{
    [JsonPropertyName("signing_secret")]
    public string SigningSecret { get; init; } = string.Empty;
}
