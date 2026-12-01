using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Net.Http.Json;

namespace TylerSupportPortal.Tests.Services
{
    //Creates an ApiClient class that handles HTTP requests and responses.
    public class ApiClient
    {
        private readonly HttpClient _httpClient;

        // Initializes a new instance of the ApiClient class with the specified HttpClient.
        public ApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Gets the HttpClient instance used by the ApiClient.
        public HttpClient HttpClient => _httpClient;

        // Sends a GET request to the specified endpoint and returns the HttpResponseMessage.
        public async Task<HttpResponseMessage> GetAsync(string endpoint)
        {
            return await _httpClient.GetAsync(endpoint);
        }

        // Sends a GET request to the specified endpoint and deserializes the response content into an object of type T.
        public async Task<T?> GetAsync<T>(string endpoint)
    where T : class
        {
            using var response = await _httpClient.GetAsync(endpoint);

            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<T>(json, options);
        }

        // Sends a POST request to the specified endpoint with the provided content and returns the HttpResponseMessage.
        public async Task<HttpResponseMessage> PostAsync<T>(
        string endpoint,
        T content)
        {
            return await _httpClient.PostAsJsonAsync(endpoint, content);
        }

        // Sends a PUT request to the specified endpoint with the provided content and returns the HttpResponseMessage.
        public async Task<HttpResponseMessage> PutAsync<T>(
        string endpoint,
        T content)
        {
            return await _httpClient.PutAsJsonAsync(endpoint, content);
        }

        // Sends a DELETE request to the specified endpoint and returns the HttpResponseMessage.
        public async Task<HttpResponseMessage> DeleteAsync(string endpoint)
        {
            return await _httpClient.DeleteAsync(endpoint);
        }
    }
}
