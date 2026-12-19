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
    // Verifies that GetPostsByUserId returns posts that match the specified userId.
    [Test]
    public async Task GetPostsByUserId_ShouldReturnMatchingPosts()
    {
        // Arrange
        int userId = 1;

        // Act
        var posts = await _apiClient.GetAsync<ApiPost[]>(
            $"posts?userId={userId}");

        // Assert
        Assert.That(posts, Is.Not.Null);
        Assert.That(posts, Is.Not.Empty);

        Assert.That(
            posts,
            Has.All.Property(nameof(ApiPost.UserId)).EqualTo(userId));
    }

    // Verifies that GetAsync supports multiple query parameters in the request URL.
    [Test]
    public async Task GetAsync_ShouldSupportMultipleQueryParameters()
    {
        // Arrange
        var parameters = new Dictionary<string, string>
    {
        { "userId", "1" },
        { "id", "1" }
    };

        // Act
        var posts = await _apiClient.GetAsync<ApiPost[]>(
            "posts",
            parameters);

        // Assert
        Assert.That(posts, Is.Not.Null);
        Assert.That(posts, Has.Length.EqualTo(1));

        Assert.That(posts![0].UserId, Is.EqualTo(1));
        Assert.That(posts[0].Id, Is.EqualTo(1));
    }

    // Verifies that GetAsync correctly appends query parameters to an endpoint that already contains a query string.
    [Test]
    public async Task GetAsync_ShouldAppendParametersToExistingQueryString()
    {
        // Arrange
        var parameters = new Dictionary<string, string>
    {
        { "id", "1" }
    };

        // Act
        var posts = await _apiClient.GetAsync<ApiPost[]>(
            "posts?userId=1",
            parameters);

        // Assert
        Assert.That(posts, Is.Not.Null);
        Assert.That(posts, Has.Length.EqualTo(1));

        Assert.That(posts![0].UserId, Is.EqualTo(1));
        Assert.That(posts[0].Id, Is.EqualTo(1));
    }

    // Verifies that GetAsync correctly encodes special characters in query parameters.
    [Test]
    public async Task GetAsync_ShouldEncodeSpecialCharactersInQueryParameters()
    {
        // Arrange
        var parameters = new Dictionary<string, string>
    {
        { "title", "Customer Support Ticket" }
    };

        // Act
        var posts = await _apiClient.GetAsync<ApiPost[]>(
            "posts",
            parameters);

        // Assert
        Assert.That(posts, Is.Not.Null);
    }

    // Verifies that GetAsync throws an ArgumentNullException when queryParameters is null.
    [Test]
    public void GetAsync_ShouldThrowWhenQueryParametersAreNull()
    {
        // Arrange
        Dictionary<string, string> parameters = null!;

        // Act & Assert
        Assert.ThrowsAsync<ArgumentNullException>(
            async () => await _apiClient.GetAsync<ApiPost[]>(
                "posts",
                parameters));
    }

    [Test]
    public void GetAsync_ShouldThrowWhenQueryParameterNameIsEmpty()
    {
        var parameters = new Dictionary<string, string>
    {
        { "", "1" }
    };

        Assert.ThrowsAsync<ArgumentException>(
            async () => await _apiClient.GetAsync<ApiPost[]>(
                "posts", parameters));
    }

    // Verifies that GetAsync throws an ArgumentException when a query parameter name consists only of whitespace.
    [TestCase(null)]
    public void GetAsync_ShouldThrowArgumentNullExceptionWhenEndpointIsNull(
string? endpoint)
    {
        Assert.ThrowsAsync<ArgumentNullException>(
            async () => await _apiClient.GetAsync<ApiPost>(endpoint!));
    }

    [TestCase("")]
    [TestCase("   ")]
    public void GetAsync_ShouldThrowArgumentExceptionWhenEndpointIsEmptyOrWhitespace(
        string endpoint)
    {
        Assert.ThrowsAsync<ArgumentException>(
            async () => await _apiClient.GetAsync<ApiPost>(endpoint));
    }

    //
    [Test]
    public async Task GetAsync_ShouldSupportMultipleQueryParameters2()
    {
        var parameters = new Dictionary<string, string>
    {
        { "userId", "1" },
        { "id", "1" }
    };

        var result = await _apiClient.GetAsync<ApiPost[]>(
            "posts", parameters);

        Assert.That(result, Is.Not.Null);
        Assert.That(result, Has.Length.EqualTo(1));
        Assert.That(result![0].UserId, Is.EqualTo(1));
        Assert.That(result[0].Id, Is.EqualTo(1));
    }

    // Verifies that GetAsync can handle query parameters containing spaces.
    [Test]
    public async Task GetAsync_ShouldHandleQueryParametersWithSpaces()
    {
        var parameters = new Dictionary<string, string>
    {
        { "title", "Customer Support Ticket" }
    };

        var result = await _apiClient.GetAsync<ApiPost[]>(
            "posts", parameters);

        Assert.That(result, Is.Not.Null);
    }

    // Verifies that GetAsync throws an ArgumentException when the endpoint is empty or whitespace.
    [Test]
    public void GetAsync_WithQueryParameters_ShouldThrowWhenEndpointIsEmpty()
    {
        var parameters = new Dictionary<string, string>
    {
        { "userId", "1" }
    };

        Assert.ThrowsAsync<ArgumentException>(
            async () => await _apiClient.GetAsync<ApiPost[]>(
                "", parameters));
    }

    // Verifies that GetAsync throws an ArgumentException when the endpoint is whitespace.
    [Test]
    public void GetAsync_WithQueryParameters_ShouldThrowWhenEndpointIsWhitespace()
    {
        var parameters = new Dictionary<string, string>
    {
        { "userId", "1" }
    };

        Assert.ThrowsAsync<ArgumentException>(
            async () => await _apiClient.GetAsync<ApiPost[]>(
                "   ", parameters));
    }

    // Verifies that GetAsync throws an ArgumentException when a query parameter value is null.
    [Test]
    public void GetAsync_ShouldThrowWhenQueryParameterValueIsNull()
    {
        var parameters = new Dictionary<string, string>
    {
        { "userId", null! }
    };

        Assert.ThrowsAsync<ArgumentException>(
            async () => await _apiClient.GetAsync<ApiPost[]>(
                "posts", parameters));
    }
}