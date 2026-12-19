
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using TylerSupportPortal.Tests.Configuration;

namespace TylerSupportPortal.Tests.Services;

public class ApiClient
{
    // Stores the HttpClient used to send HTTP requests.
    private readonly HttpClient _httpClient;

    // Stores the configuration associated with this API client.
    private readonly ApiConfiguration _configuration;

    // CONSTRUCTOR
    public ApiClient(
        HttpClient httpClient,
        ApiConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;

        // Apply the configured API URL to HttpClient.
        _httpClient.BaseAddress = new Uri(_configuration.BaseUrl);

        // Set the default response format to JSON.
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }

    // Adds a custom HTTP header to all subsequent requests.
    public void AddHeader(string name, string value)
    {
        _httpClient.DefaultRequestHeaders.Add(name, value);
    }

    // GET REQUEST
    public async Task<T?> GetAsync<T>(string endpoint)
        where T : class
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);



        using var response = await _httpClient.GetAsync(endpoint);

        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        return JsonSerializer.Deserialize<T>(json, options);
    }

    // GET REQUEST WITH REQUEST-SPECIFIC HEADER
    public async Task<HttpResponseMessage> GetWithHeaderAsync(
        string endpoint,
        string headerName,
        string headerValue)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            endpoint);

        request.Headers.Add(headerName, headerValue);

        return await _httpClient.SendAsync(request);
    }

    // GET REQUEST WITH QUERY PARAMETERS
    public async Task<T?> GetAsync<T>(
        string endpoint,
        Dictionary<string, string> queryParameters)
        where T : class
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
        ArgumentNullException.ThrowIfNull(queryParameters);

        // Reject null values in the query parameters.
        if (queryParameters.Values.Any(value => value == null))
        {
            throw new ArgumentException(
                "Query parameter values cannot be null.",
                nameof(queryParameters));
        }

        // Reject empty or whitespace-only parameter names.
        if (queryParameters.Keys.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException(
                "Query parameter names cannot be empty.",
                nameof(queryParameters));
        }

        // If no parameters were supplied, use the regular GET method.
        if (queryParameters.Count == 0)
        {
            return await GetAsync<T>(endpoint);
        }

        // Encode the query parameters for use in a URL.
        using var queryContent =
            new FormUrlEncodedContent(queryParameters);

        string queryString =
            await queryContent.ReadAsStringAsync();

        // Choose ? or & depending on whether the endpoint
        // already contains query parameters.
        string separator = endpoint.Contains('?') ? "&" : "?";

        string requestUrl = $"{endpoint}{separator}{queryString}";

        return await GetAsync<T>(requestUrl);
    }

    // POST REQUEST
    public async Task<HttpResponseMessage> PostAsync<T>(
        string endpoint,
        T content)
    {
        return await _httpClient.PostAsJsonAsync(endpoint, content);
    }

    // POST REQUEST WITH REQUEST-SPECIFIC HEADER
    public async Task<HttpResponseMessage> PostWithHeaderAsync<T>(
        string endpoint,
        T content,
        string headerName,
        string headerValue)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            endpoint);

        request.Content = JsonContent.Create(content);
        request.Headers.Add(headerName, headerValue);

        return await _httpClient.SendAsync(request);
    }

    // PUT REQUEST
    public async Task<HttpResponseMessage> PutAsync<T>(
        string endpoint,
        T content)
    {
        return await _httpClient.PutAsJsonAsync(endpoint, content);
    }

    // PUT REQUEST WITH REQUEST-SPECIFIC HEADER
    public async Task<HttpResponseMessage> PutWithHeaderAsync<T>(
        string endpoint,
        T content,
        string headerName,
        string headerValue)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Put,
            endpoint);

        request.Content = JsonContent.Create(content);
        request.Headers.Add(headerName, headerValue);

        return await _httpClient.SendAsync(request);
    }

    // DELETE REQUEST
    public async Task<HttpResponseMessage> DeleteAsync(
        string endpoint)
    {
        return await _httpClient.DeleteAsync(endpoint);
    }

    // DELETE REQUEST WITH REQUEST-SPECIFIC HEADER
    public async Task<HttpResponseMessage> DeleteWithHeaderAsync(
        string endpoint,
        string headerName,
        string headerValue)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Delete,
            endpoint);

        request.Headers.Add(headerName, headerValue);

        return await _httpClient.SendAsync(request);
    }

    // Sets the Authorization header to use a Bearer token.
    public void SetBearerToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new ArgumentException(
                "Bearer token cannot be empty.",
                nameof(token));
        }

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    // Removes the previously configured Bearer token.
    public void ClearBearerToken()
    {
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    // Checks whether an Authorization header is configured.
    public bool HasBearerToken()
    {
        return _httpClient.DefaultRequestHeaders.Authorization != null;
    }
}
