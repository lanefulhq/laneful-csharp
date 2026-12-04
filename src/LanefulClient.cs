using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Laneful.Exceptions;
using Laneful.Models;
using Microsoft.Extensions.Logging;

namespace Laneful;

/// <summary>
/// Client for sending email.
/// Create it with your account's sending host (https://your-endpoint.send.laneful.net) and a
/// send_only or full_access API key. Workspaces, domains, lanes and the other organization
/// resources are on <see cref="LanefulOrgClient"/>.
/// </summary>
public class LanefulClient : LanefulClientBase
{
    /// <summary>
    /// Creates a sending client.
    /// </summary>
    public LanefulClient(string baseUrl, string authToken, HttpClient? httpClient = null, ILogger<LanefulClient>? logger = null)
        : this(baseUrl, authToken, DefaultTimeout, httpClient, logger)
    {
    }

    /// <summary>
    /// Creates a sending client with a custom timeout.
    /// </summary>
    public LanefulClient(string baseUrl, string authToken, TimeSpan timeout, HttpClient? httpClient = null, ILogger<LanefulClient>? logger = null)
        : base(baseUrl, authToken, timeout, httpClient, logger)
    {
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
}
