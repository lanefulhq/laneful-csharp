using Laneful;
using Laneful.Models;
using Laneful.Exceptions;

namespace Laneful.Examples;

/// <summary>
/// Deliverability analytics against the organization API host.
/// </summary>
public class AnalyticsExample
{
    public static async Task RunExample(string[] args)
    {
        Console.WriteLine("📊 Analytics Example");
        Console.WriteLine("====================\n");

        var baseUrl = Environment.GetEnvironmentVariable("LANEFUL_ORG_BASE_URL") ?? LanefulOrgClient.DefaultBaseUrl;
        var authToken = Environment.GetEnvironmentVariable("LANEFUL_ORG_AUTH_TOKEN")
            ?? throw new InvalidOperationException("LANEFUL_ORG_AUTH_TOKEN environment variable is required");

        try
        {
            var org = new LanefulOrgClient(authToken, baseUrl: baseUrl);

            var radar = await org.ListDomainSpamRatioRadarAsync(new ListDomainSpamRatioRadarParams
            {
                StartDate = DateTime.UtcNow.AddDays(-7).ToString("yyyy-MM-dd"),
                EndDate = DateTime.UtcNow.ToString("yyyy-MM-dd")
            });
            foreach (var entry in radar.Radar)
                Console.WriteLine($"{entry.Date} {entry.Domain} @{entry.Esp}: {entry.SpamRatio}%");

            var postmaster = await org.ListGooglePostmasterSpamReportsAsync(
                new ListGooglePostmasterSpamReportsParams { Domain = "example.com" });
            foreach (var report in postmaster.SpamReports)
                Console.WriteLine($"{report.Date} {report.Domain}: {report.SpamRatio}%");

            var snds = await org.ListSndsReportsAsync();
            foreach (var report in snds.SndsReports)
                Console.WriteLine($"{report.Date} {report.Ip}: filter={report.FilterResult} complaint={report.ComplaintRate}%");
        }
        catch (ApiException ex)
        {
            Console.WriteLine($"❌ API error: {ex.Message}");
        }
        catch (HttpException ex)
        {
            Console.WriteLine($"❌ HTTP error: {ex.Message}");
        }
    }
}
