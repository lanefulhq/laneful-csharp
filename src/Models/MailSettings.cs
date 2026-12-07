using System.Text;
using System.Text.Json.Serialization;
using Laneful.Exceptions;

namespace Laneful.Models;

/// <summary>
/// Request-level mail settings (sandbox mode, message IDs, duplicate-send protection and
/// suppression-list bypass).
/// </summary>
public sealed class MailSettings
{
    private readonly string? _idempotencyKey;

    /// <summary>
    /// When enabled, the request is accepted without validating the emails or the API key, and
    /// nothing is stored or sent.
    /// </summary>
    [JsonPropertyName("sandbox_mode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? SandboxMode { get; }

    /// <summary>
    /// When enabled, the response includes message IDs, one per email in request order. Every email
    /// must then have exactly one recipient across to, cc and bcc.
    /// </summary>
    [JsonPropertyName("return_message_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ReturnMessageIds { get; }

    /// <summary>
    /// Key for duplicate send protection, 1 to 36 bytes. Laneful accepts a key once per
    /// organization for one hour: a repeated request with the same key is answered with status
    /// "accepted" (and no message IDs) and sends nothing. The body isn't compared, so use a new key
    /// for every distinct request; after a timeout (HTTP 408) retry with the same key.
    /// </summary>
    /// <exception cref="ValidationException">If the key is not 1 to 36 bytes long</exception>
    [JsonPropertyName("idempotency_key")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IdempotencyKey
    {
        get => _idempotencyKey;
        init
        {
            if (value != null)
            {
                var length = Encoding.UTF8.GetByteCount(value);
                if (length < 1 || length > 36)
                    throw new ValidationException("IdempotencyKey must contain between 1 and 36 bytes");
            }
            _idempotencyKey = value;
        }
    }

    /// <summary>
    /// When enabled, every email in the request is sent even to recipients on the suppression list
    /// (hard bounces and unsubscribes, global or from the email's unsubscribe group). Use it only for
    /// mail the recipient must get regardless, such as password resets or legal notices: it can hurt
    /// sender reputation, and sending marketing mail to unsubscribed addresses can break anti-spam
    /// laws. The suppression list itself doesn't change, and unsubscribe links and headers still
    /// follow the tracking settings.
    /// </summary>
    [JsonPropertyName("skip_suppressions")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? SkipSuppressions { get; init; }

    public MailSettings(bool? sandboxMode = null, bool? returnMessageIds = null)
    {
        SandboxMode = sandboxMode;
        ReturnMessageIds = returnMessageIds;
    }
}
