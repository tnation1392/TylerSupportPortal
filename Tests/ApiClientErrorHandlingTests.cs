using System.Net;
using System.Net.Http.Json;
using TylerSupportPortal.Tests.Configuration;
using TylerSupportPortal.Tests.Models;
using TylerSupportPortal.Tests.Services;
using System.Text.Json;

namespace TylerSupportPortal.Tests.Tests;

internal partial class ApiClientTests
{

    private static HttpClient CreateFakeHttpClient(
    HttpStatusCode statusCode,
    string responseBody = "")
    {
        var handler = new FakeHttpMessageHandler(
            statusCode,
            responseBody);

        return new HttpClient(handler)
        {
            BaseAddress = new Uri("https://example.com/")
        };
    }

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

    [Test]
    public async Task GetAsync_ShouldDeserializeErrorResponse()
    {
        // Arrange
        var httpClient = CreateFakeHttpClient(
            HttpStatusCode.NotFound,
            """{"message":"Post not found"}""");

        // Act
        HttpResponseMessage response =
            await httpClient.GetAsync("posts/9999");

        ApiError? error =
            await response.Content.ReadFromJsonAsync<ApiError>();

        // Assert
        Assert.That(error, Is.Not.Null);
        Assert.That(error!.Message, Is.EqualTo("Post not found"));
    }

    [Test]
    public async Task GetAsync_ShouldReturnValidErrorModel()
    {
        // Arrange
        var handler = new FakeHttpMessageHandler(
            HttpStatusCode.BadRequest,
            """{"message":"Invalid request"}""");

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://example.com/")
        };

        // Act
        HttpResponseMessage response =
            await httpClient.GetAsync("posts");

        ApiError? error =
            await response.Content.ReadFromJsonAsync<ApiError>();

        // Assert
        Assert.That(error, Is.Not.Null);
        Assert.That(error!.Message, Is.Not.Null.And.Not.Empty);
        Assert.That(error.Message, Is.EqualTo("Invalid request"));
    }

    // Verifies that GetAsync throws an exception for various error status codes and includes the status code in the exception.
    [TestCase(HttpStatusCode.BadRequest)]
    [TestCase(HttpStatusCode.Unauthorized)]
    [TestCase(HttpStatusCode.Forbidden)]
    [TestCase(HttpStatusCode.NotFound)]
    [TestCase(HttpStatusCode.InternalServerError)]
    public async Task GetAsync_ShouldThrowExceptionForErrorStatusCodes(
    HttpStatusCode statusCode)
    {
        // Arrange
        var handler = new FakeHttpMessageHandler(statusCode);

        var httpClient = new HttpClient(handler);

        var apiClient = new ApiClient(
            httpClient,
            new ApiConfiguration(
                ApiEnvironment.Testing,
                "https://example.com/"));

        // Act & Assert
        HttpRequestException? exception =
            Assert.ThrowsAsync<HttpRequestException>(async () =>
                await apiClient.GetAsync<ApiPost>("posts/1"));

        Assert.That(exception!.StatusCode, Is.EqualTo(statusCode));
    }

    // Verifies that GetAsync correctly deserializes different error messages returned by the API.
    [TestCase("Post not found")]
    [TestCase("Invalid request")]
    [TestCase("Access denied")]
    [TestCase("Internal server error")]
    public async Task GetAsync_ShouldDeserializeDifferentErrorMessages(
    string expectedMessage)
    {
        // Arrange
        string json =
            $$"""{"message":"{{expectedMessage}}"}""";

        var handler = new FakeHttpMessageHandler(
            HttpStatusCode.BadRequest,
            json);

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://example.com/")
        };

        // Act
        HttpResponseMessage response =
            await httpClient.GetAsync("posts/1");

        ApiError? error =
            await response.Content.ReadFromJsonAsync<ApiError>();

        // Assert
        Assert.That(error, Is.Not.Null);
        Assert.That(error!.Message, Is.EqualTo(expectedMessage));
    }

    // Verifies that GetAsync correctly handles error responses that do not contain a message field.
    [Test]
    public async Task GetAsync_ShouldHandleErrorResponseWithoutMessage()
    {
        // Arrange
        var handler = new FakeHttpMessageHandler(
            HttpStatusCode.BadRequest,
            """{"status":400}""");

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://example.com/")
        };

        // Act
        HttpResponseMessage response =
            await httpClient.GetAsync("posts/1");

        ApiError? error =
            await response.Content.ReadFromJsonAsync<ApiError>();

        // Assert
        Assert.That(error, Is.Not.Null);
        Assert.That(error!.Message, Is.Null);
    }

    // Verifies that GetAsync correctly handles error responses that contain an empty message field.
    [Test]
    public async Task GetAsync_ShouldHandleEmptyErrorResponse()
    {
        // Arrange
        var handler = new FakeHttpMessageHandler(
            HttpStatusCode.BadRequest,
            "");

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://example.com/")
        };

        // Act
        HttpResponseMessage response =
            await httpClient.GetAsync("posts/1");

        string responseBody =
            await response.Content.ReadAsStringAsync();

        // Assert
        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.BadRequest));

        Assert.That(responseBody, Is.Empty);
    }

    // Verifies that GetAsync throws a JsonException when the error response is malformed and cannot be deserialized into an ApiError object.
    [Test]
    public void GetAsync_ShouldThrowExceptionForMalformedErrorJson()
    {
        // Arrange
        var handler = new FakeHttpMessageHandler(
            HttpStatusCode.BadRequest,
            """{"message": "Post not found" """);

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://example.com/")
        };

        // Act & Assert
        Assert.ThrowsAsync<JsonException>(async () =>
        {
            HttpResponseMessage response =
                await httpClient.GetAsync("posts/1");

            await response.Content.ReadFromJsonAsync<ApiError>();
        });
    }

    // Verifies that GetAsync correctly handles error responses that have an unexpected JSON structure and cannot be deserialized into an ApiError object.
    [Test]
    public async Task GetAsync_ShouldHandleUnexpectedErrorJsonStructure()
    {
        // Arrange
        var handler = new FakeHttpMessageHandler(
            HttpStatusCode.BadRequest,
            """{"error":{"description":"Invalid request"}}""");

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://example.com/")
        };

        // Act
        HttpResponseMessage response =
            await httpClient.GetAsync("posts/1");

        ApiError? error =
            await response.Content.ReadFromJsonAsync<ApiError>();

        // Assert
        Assert.That(error, Is.Not.Null);
        Assert.That(error!.Message, Is.Null);
    }

    // Verifies that GetAsync correctly validates the error message returned by the API when the status code indicates a bad request.
    [Test]
    public async Task GetAsync_ShouldValidateRequiredErrorMessage()
    {
        // Arrange
        var handler = new FakeHttpMessageHandler(
            HttpStatusCode.BadRequest,
            """{"message":"Invalid request"}""");

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://example.com/")
        };

        // Act
        HttpResponseMessage response =
            await httpClient.GetAsync("posts/1");

        ApiError? error =
            await response.Content.ReadFromJsonAsync<ApiError>();

        // Assert
        Assert.That(error, Is.Not.Null);
        Assert.That(error!.Message, Is.Not.Null.And.Not.Empty);
        Assert.That(error.Message, Does.Contain("Invalid"));
    }
}