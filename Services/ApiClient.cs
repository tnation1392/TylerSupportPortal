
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
    // Receives the dependencies required by ApiClient.
    // HttpClient handles communication with the API.
    // ApiConfiguration provides the environment and BaseUrl.
    public ApiClient(
     HttpClient httpClient,
     ApiConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;

        // Apply the configured API URL to HttpClient.
        _httpClient.BaseAddress = new Uri(_configuration.BaseUrl);

        _httpClient.DefaultRequestHeaders.Accept.Add(
        new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(
        "application/json"));
    }

    // Adds a custom HTTP header to all subsequent requests.
    public void AddHeader(string name, string value)
    {
        _httpClient.DefaultRequestHeaders.Add(name, value);
    }

    // GET REQUEST
    // Retrieves data from an API endpoint.
    // Generic type T allows us to deserialize different response models.
    // Example: GetAsync<ApiPost>("posts/1")
    public async Task<T?> GetAsync<T>(string endpoint)
        where T : class
    {
        using var response = await _httpClient.GetAsync(endpoint);

        // Throws an exception if the API returns an unsuccessful status code.
        response.EnsureSuccessStatusCode();

        // Reads the response body as JSON text.
        string json = await response.Content.ReadAsStringAsync();

        // Allows JSON property names to match C# properties
        // regardless of capitalization.
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        // Converts the JSON response into the requested C# model.
        return JsonSerializer.Deserialize<T>(json, options);
    }

    // Sends a GET request with an additional request-specific header.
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

    // Sends a GET request with query parameters.
    public async Task<T?> GetAsync<T>(
    string endpoint,
    Dictionary<string, string> queryParameters)
    where T : class
    {
        using var queryContent =
            new FormUrlEncodedContent(queryParameters);

        string queryString =
            await queryContent.ReadAsStringAsync();

        string separator = endpoint.Contains('?') ? "&" : "?";

        string requestUrl = $"{endpoint}{separator}{queryString}";

        return await GetAsync<T>(requestUrl);
    }

    // POST REQUEST
    // Sends new data to an API endpoint.
    // Generic type T allows us to submit different models or objects.
    // Example: PostAsync("posts", newPost)
    public async Task<HttpResponseMessage> PostAsync<T>(
        string endpoint,
        T content)
    {
        return await _httpClient.PostAsJsonAsync(endpoint, content);
    }

    //Post request with request-specific headers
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
    // Updates an existing resource at an API endpoint.
    // Sends the supplied object as JSON.
    // Example: PutAsync("posts/1", updatedPost)
    public async Task<HttpResponseMessage> PutAsync<T>(
        string endpoint,
        T content)
    {
        return await _httpClient.PutAsJsonAsync(endpoint, content);
    }

    // PUT REQUEST WITH HEADER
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
    // Deletes a resource at an API endpoint.
    // Example: DeleteAsync("posts/1")
    public async Task<HttpResponseMessage> DeleteAsync(
        string endpoint)
    {
        return await _httpClient.DeleteAsync(endpoint);
    }

    // DELETE REQUEST WITH HEADER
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

    // Sets the Authorization header to use a Bearer token for authentication.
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

    // Clears the Authorization header, removing any Bearer token that was previously set.
    public void ClearBearerToken()
    {
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    // Checks if the Authorization header is set with a Bearer token.
    public bool HasBearerToken()
    {
        return _httpClient.DefaultRequestHeaders.Authorization != null;
    }

    public static string? AccessToken { get; } =
    System.Environment.GetEnvironmentVariable("TEST_API_TOKEN");
}