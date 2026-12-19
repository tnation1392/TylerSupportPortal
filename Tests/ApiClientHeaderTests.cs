using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using TylerSupportPortal.Tests.Models;
using TylerSupportPortal.Tests.Services;
using TylerSupportPortal.Tests.Configuration;

namespace TylerSupportPortal.Tests.Tests;

internal partial class ApiClientTests
{
    [Test]
    public async Task GetWithHeaderAsync_ShouldReturnSuccessfulResponse()
    {
        // Arrange
        string endpoint = "posts/1";
        string headerName = "X-Client-Name";
        string headerValue = "TylerQA";

        // Act
        using var response = await _apiClient.GetWithHeaderAsync(
            endpoint,
            headerName,
            headerValue);

        // Assert
        Assert.That(
            response.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task GetWithHeaderAsync_ShouldNotAddHeaderToDefaultHeaders()
    {
        // Arrange
        string headerName = "X-Client-Name";
        string headerValue = "TylerQA";

        // Act
        using var response = await _apiClient.GetWithHeaderAsync(
            "posts/1",
            headerName,
            headerValue);

        // Assert
        Assert.That(
            _httpClient.DefaultRequestHeaders.Contains(headerName),
            Is.False);
    }

    [Test]
    public async Task PostWithHeaderAsync_ShouldReturnCreatedResponse()
    {
        // Arrange
        var newPost = new
        {
            Title = "Testing custom headers",
            Body = "Testing POST requests with headers.",
            UserId = 1
        };

        // Act
        using var response = await _apiClient.PostWithHeaderAsync(
            "posts",
            newPost,
            "X-Client-Name",
            "TylerQA");

        // Assert
        Assert.That(
            response.StatusCode,
            Is.EqualTo(HttpStatusCode.Created));
    }

    [Test]
    public async Task PostWithHeaderAsync_ShouldNotAddHeaderToDefaultHeaders()
    {
        // Arrange
        string headerName = "X-Post-Client";
        string headerValue = "TylerQA";

        var newPost = new
        {
            Title = "Header isolation test",
            Body = "Testing request-specific headers.",
            UserId = 1
        };

        // Act
        using var response = await _apiClient.PostWithHeaderAsync(
            "posts",
            newPost,
            headerName,
            headerValue);

        // Assert
        Assert.That(
            _httpClient.DefaultRequestHeaders.Contains(headerName),
            Is.False);
    }

    // Verifies that the custom header is included in the request sent by PostWithHeaderAsync.
    [Test]
    public async Task PostWithHeaderAsync_ShouldIncludeCustomHeader()
    {
        // Arrange
        string headerName = "X-Post-Client";
        string headerValue = "TylerQA";

        var newPost = new
        {
            Title = "Testing headers",
            Body = "Verifying custom header transmission.",
            UserId = 1
        };

        // Act
        using var response = await _apiClient.PostWithHeaderAsync(
            "posts",
            newPost,
            headerName,
            headerValue);

        // Assert
        Assert.That(
            response.RequestMessage!.Headers.Contains(headerName),
            Is.True);

        Assert.That(
            response.RequestMessage.Headers.GetValues(headerName),
            Does.Contain(headerValue));
    }

    [Test]
    public async Task PutWithHeaderAsync_ShouldReturnSuccessfulResponse()
    {
        // Arrange
        var updatedPost = new
        {
            Id = 1,
            Title = "Updated with custom header",
            Body = "Testing PUT requests with headers.",
            UserId = 1
        };

        // Act
        using var response = await _apiClient.PutWithHeaderAsync(
            "posts/1",
            updatedPost,
            "X-Update-Client",
            "TylerQA");

        // Assert
        Assert.That(
            response.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));
    }

    // Verifies that the custom header is included in the request sent by DeleteWithHeaderAsync.
    [Test]
    public async Task DeleteWithHeaderAsync_ShouldIncludeCustomHeader()
    {
        // Arrange
        string headerName = "X-Delete-Client";
        string headerValue = "TylerQA";

        // Act
        using var response = await _apiClient.DeleteWithHeaderAsync(
            "posts/1",
            headerName,
            headerValue);

        // Assert
        Assert.That(
            response.RequestMessage!.Headers.Contains(headerName),
            Is.True);

    }
}
