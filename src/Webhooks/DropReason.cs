namespace Laneful.Webhooks;

/// <summary>
/// Reasons Laneful gives in the reason field of a drop event. Other strings may be added later, so
/// handle unknown values. Delivery events carry queue_time_sec: seconds from when Laneful accepted
/// the email (or from its send_time, if scheduled) until delivery, including retries.
/// </summary>
public static class DropReason
{
    public const string Suppressed = "suppressed";
    public const string InvalidXLanefulApiHeader = "invalid X-Laneful-API header";
    public const string SmtpLoop = "SMTP loop";
    public const string Unknown = "unknown";
}
