using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Laneful.Exceptions;
using Laneful.Models;
using Microsoft.Extensions.Logging;

namespace Laneful;

/// <summary>
/// Shared HTTP handling for <see cref="LanefulClient"/> and <see cref="LanefulOrgClient"/>.
/// </summary>
public abstract class LanefulClientBase
{
    private const string ApiVersion = "v1";
    private const string UserAgent = "laneful-csharp/2.0.0";
    protected static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);

    private readonly string _baseUrl;
    private readonly string _authToken;
    private readonly HttpClient _httpClient;
    private readonly ILogger? _logger;
    protected readonly JsonSerializerOptions _jsonOptions;

    /// <summary>
    /// Creates a client for baseUrl.
    /// </summary>
    protected LanefulClientBase(string baseUrl, string authToken, TimeSpan timeout, HttpClient? httpClient, ILogger? logger)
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

    protected async Task<T> RequestAsync<T>(
        HttpMethod method,
        string path,
        object? body = null,
        IReadOnlyList<KeyValuePair<string, string>>? query = null)
    {
        var json = await SendRequestAsync(method, path, body, query);
        return JsonSerializer.Deserialize<T>(json, _jsonOptions)
               ?? throw new HttpException("Failed to decode JSON response: empty body", 200);
    }

    protected async Task<string> SendRequestAsync(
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
            if (statusCode == 404)
            {
                throw new HttpException(
                    $"API endpoint not found (404). Check your base URL. Requested: {url}",
                    statusCode
                );
            }

            var truncatedBody = responseBody.Length > 500 ? responseBody[..500] + "..." : responseBody;
            throw new HttpException(
                $"Failed to decode JSON response: {ex.Message}. Response body: {truncatedBody}. URL: {url}",
                statusCode,
                ex
            );
        }

        if (statusCode >= 200 && statusCode < 300)
            return responseBody;

        var apiMessage = ApiErrorMessage(data);
        if (statusCode == 404 && apiMessage == null)
        {
            throw new HttpException(
                $"API endpoint not found (404). Check your base URL. Requested: {url}",
                statusCode
            );
        }

        var errorMessage = apiMessage ?? "Unknown API error";
        var details = data?.GetValueOrDefault("details")?.ToString();
        var fullError = string.IsNullOrEmpty(details) ? errorMessage : $"{errorMessage} - {details}";

        throw new ApiException(
            $"API request failed ({statusCode}): {fullError}. URL: {url}",
            statusCode,
            fullError
        );
    }

    /// <summary>
    /// Reads the message of an error body. Most errors are {"error": "..."}; request-validation
    /// errors and unknown routes on the organization API are {"message": "..."}; a failed lane
    /// creation has both, an error code and a message.
    /// </summary>
    internal static string? ApiErrorMessage(Dictionary<string, object>? data)
    {
        static string? Text(Dictionary<string, object> d, string key)
        {
            if (!d.TryGetValue(key, out var value) || value is null)
                return null;
            var text = value is JsonElement { ValueKind: JsonValueKind.String } element
                ? element.GetString()
                : value is string str ? str : null;
            return string.IsNullOrEmpty(text) ? null : text;
        }

        if (data == null)
            return null;
        var error = Text(data, "error");
        var message = Text(data, "message");
        if (error != null && message != null && error != message)
            return $"{error}: {message}";
        return error ?? message;
    }

    /// <summary>
    /// Disposes the HTTP client.
    /// </summary>
    public void Dispose()
    {
        _httpClient?.Dispose();
    }
}
