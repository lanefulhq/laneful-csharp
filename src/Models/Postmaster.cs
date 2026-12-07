using System.Text.Json.Serialization;

namespace Laneful.Models;

/// <summary>
/// Daily Google Postmaster Tools stats for a domain. Rates are percentages (0.05 = 0.05%).
/// </summary>
public sealed class GooglePostmasterDomainStats
{
    [JsonPropertyName("workspace_id")]
    public long WorkspaceId { get; init; }

    [JsonPropertyName("domain")]
    public string Domain { get; init; } = string.Empty;

    [JsonPropertyName("date")]
    public string Date { get; init; } = string.Empty;

    [JsonPropertyName("spam_rate")]
    public double SpamRate { get; init; }

    [JsonPropertyName("delivery_error_rate")]
    public double DeliveryErrorRate { get; init; }

    [JsonPropertyName("reject_low_ip_reputation_rate")]
    public double RejectLowIpReputationRate { get; init; }

    [JsonPropertyName("reject_low_domain_reputation_rate")]
    public double RejectLowDomainReputationRate { get; init; }

    [JsonPropertyName("reject_ip_in_rbls_rate")]
    public double RejectIpInRblsRate { get; init; }

    [JsonPropertyName("reject_spammy_content_rate")]
    public double RejectSpammyContentRate { get; init; }

    [JsonPropertyName("reject_bad_ptr_record_rate")]
    public double RejectBadPtrRecordRate { get; init; }

    [JsonPropertyName("reject_bad_attachment_rate")]
    public double RejectBadAttachmentRate { get; init; }

    [JsonPropertyName("reject_stamp_policy_rate")]
    public double RejectStampPolicyRate { get; init; }

    [JsonPropertyName("reject_other_rate")]
    public double RejectOtherRate { get; init; }

    [JsonPropertyName("temp_fail_anomalous_traffic_rate")]
    public double TempFailAnomalousTrafficRate { get; init; }

    [JsonPropertyName("temp_fail_other_rate")]
    public double TempFailOtherRate { get; init; }

    [JsonPropertyName("spf_success_rate")]
    public double SpfSuccessRate { get; init; }

    [JsonPropertyName("dkim_success_rate")]
    public double DkimSuccessRate { get; init; }

    [JsonPropertyName("dmarc_success_rate")]
    public double DmarcSuccessRate { get; init; }

    [JsonPropertyName("tls_outbound_rate")]
    public double TlsOutboundRate { get; init; }
}

/// <summary>
/// Paginated list of Google Postmaster domain stats.
/// </summary>
public sealed class ListGooglePostmasterDomainStatsResponse
{
    [JsonPropertyName("domain_stats")]
    public List<GooglePostmasterDomainStats> DomainStats { get; init; } = new();

    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }
}

/// <summary>
/// Google's verdict on one Gmail bulk-sender requirement for a domain, as named by Google (e.g.
/// DMARC_POLICY, COMPLIANT); the overall verdict is the DELIVERABILITY_STATUS requirement.
/// </summary>
public sealed class GooglePostmasterComplianceReport
{
    [JsonPropertyName("workspace_id")]
    public long WorkspaceId { get; init; }

    [JsonPropertyName("domain")]
    public string Domain { get; init; } = string.Empty;

    [JsonPropertyName("date")]
    public string Date { get; init; } = string.Empty;

    [JsonPropertyName("requirement")]
    public string Requirement { get; init; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    [JsonPropertyName("reason")]
    public string Reason { get; init; } = string.Empty;
}

/// <summary>
/// Paginated list of Google Postmaster compliance reports.
/// </summary>
public sealed class ListGooglePostmasterComplianceReportsResponse
{
    [JsonPropertyName("compliance_reports")]
    public List<GooglePostmasterComplianceReport> ComplianceReports { get; init; } = new();

    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }
}
