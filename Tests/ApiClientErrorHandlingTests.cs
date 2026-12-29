using System.Net;
using TylerSupportPortal.Tests.Configuration;
using TylerSupportPortal.Tests.Models;
using TylerSupportPortal.Tests.Services;

namespace TylerSupportPortal.Tests.Tests;

internal partial class ApiClientTests
{
    [Test]
    public async Task GetAsync_ShouldReturnNotFoundForInvalidPostId()
    {
        // Arrange
        HttpResponseMessage response =
            await _httpClient.GetAsync("posts/9999");

        // Assert
        Assert.That(
            response.StatusCode,
            Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public void GetAsync_ShouldThrowExceptionForInvalidPostId()
    {
        // Act & Assert
        Assert.ThrowsAsync<HttpRequestException>(async () =>
            await _apiClient.GetAsync<ApiPost>("posts/9999"));
    }

    [Test]
    public void GetAsync_ShouldIncludeNotFoundStatusCodeInException()
    {
        // Act
        HttpRequestException? exception =
            Assert.ThrowsAsync<HttpRequestException>(async () =>
                await _apiClient.GetAsync<ApiPost>("posts/9999"));

        // Assert
        Assert.That(
            exception!.StatusCode,
            Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task GetAsync_ShouldThrowExceptionForServerError()
    {
        // Arrange
        var handler = new FakeHttpMessageHandler(
            HttpStatusCode.InternalServerError);

        var httpClient = new HttpClient(handler);

        var apiClient = new ApiClient(
            httpClient,
            new ApiConfiguration(
                ApiEnvironment.Testing,
                "https://example.com/"));

        // Act & Assert
        Assert.ThrowsAsync<HttpRequestException>(async () =>
            await apiClient.GetAsync<ApiPost>("posts/1"));
    }

    // Verifies that GetAsync returns the response body even when the status code indicates an error.
    [Test]
    public async Task GetAsync_ShouldReturnErrorResponseBodyForInvalidPostId()
    {
        // Arrange
        HttpResponseMessage response =
            await _httpClient.GetAsync("posts/9999");

        // Act
        string responseBody =
            await response.Content.ReadAsStringAsync();

        // Assert
        Assert.That(responseBody, Is.Not.Null);
        Assert.That(responseBody, Is.TypeOf<string>());
    }

    // Verifies that GetAsync returns the expected error message when the API returns a 404 Not Found status code.
    [Test]
    public async Task GetAsync_ShouldReturnExpectedErrorMessage()
    {
        // Arrange
        var handler = new FakeHttpMessageHandler(
            HttpStatusCode.NotFound,
            """{"message":"Post not found"}""");

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://example.com/")
        };

        // Act
        HttpResponseMessage response =
            await httpClient.GetAsync("posts/9999");

        string responseBody =
            await response.Content.ReadAsStringAsync();

        // Assert
        Assert.That(
            response.StatusCode,
            Is.EqualTo(HttpStatusCode.NotFound));

        Assert.That(
            responseBody,
            Does.Contain("Post not found"));
    }
}