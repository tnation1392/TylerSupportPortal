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
    // Verifies that the Authorization header is set correctly when using SetBearerToken.
    [Test]
    public void SetBearerToken_ShouldConfigureAuthorizationHeader()
    {
        // Arrange
        string token = "abc123xyz";

        // Act
        _apiClient.SetBearerToken(token);

        // Assert
        Assert.That(
            _httpClient.DefaultRequestHeaders.Authorization,
            Is.Not.Null);

        Assert.That(
            _httpClient.DefaultRequestHeaders.Authorization!.Scheme,
            Is.EqualTo("Bearer"));

        Assert.That(
            _httpClient.DefaultRequestHeaders.Authorization.Parameter,
            Is.EqualTo(token));
    }


    [Test]
    public async Task GetAsync_ShouldIncludeBearerToken()
    {
        // Arrange
        string token = "abc123xyz";

        _apiClient.SetBearerToken(token);

        // Act
        using var response = await _httpClient.GetAsync("posts/1");

        // Assert
        Assert.That(
            response.RequestMessage!.Headers.Authorization,
            Is.Not.Null);

        Assert.That(
            response.RequestMessage.Headers.Authorization!.Scheme,
            Is.EqualTo("Bearer"));

        Assert.That(
            response.RequestMessage.Headers.Authorization.Parameter,
            Is.EqualTo(token));
    }

    // Verifies that the Authorization header is cleared when using ClearBearerToken.
    [Test]
    public void ClearBearerToken_ShouldRemoveAuthorizationHeader()
    {
        // Arrange
        string token = "abc123xyz";

        _apiClient.SetBearerToken(token);

        // Act
        _apiClient.ClearBearerToken();

        // Assert
        Assert.That(
            _httpClient.DefaultRequestHeaders.Authorization,
            Is.Null);
    }

    // Verifies that the Authorization header is not included in requests after calling ClearBearerToken.
    [Test]
    public async Task GetAsync_ShouldNotIncludeBearerTokenAfterClearing()
    {
        // Arrange
        _apiClient.SetBearerToken("abc123xyz");

        // Act
        _apiClient.ClearBearerToken();

        using var response = await _httpClient.GetAsync("posts/1");

        // Assert
        Assert.That(
            response.RequestMessage!.Headers.Authorization,
            Is.Null);
    }

    // Verifies that SetBearerToken throws an exception when given an invalid token (null, empty, or whitespace).
    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void SetBearerToken_ShouldRejectInvalidTokens(string? token)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(
            () => _apiClient.SetBearerToken(token!));

        Assert.That(
            exception!.Message,
            Does.Contain("Bearer token cannot be empty."));
    }

    // Verifies that calling SetBearerToken multiple times replaces the existing token with the new one.
    [Test]
    public void SetBearerToken_ShouldReplaceExistingToken()
    {
        // Arrange
        _apiClient.SetBearerToken("admin-token");

        // Act
        _apiClient.SetBearerToken("user-token");

        // Assert
        Assert.That(
            _httpClient.DefaultRequestHeaders.Authorization!.Scheme,
            Is.EqualTo("Bearer"));

        Assert.That(
            _httpClient.DefaultRequestHeaders.Authorization.Parameter,
            Is.EqualTo("user-token"));
    }

    // Verifies that HasBearerToken returns true when a token is set and false when no token is set.
    [Test]
    public void HasBearerToken_ShouldReturnTrueWhenTokenExists()
    {
        // Arrange
        _apiClient.SetBearerToken("abc123xyz");

        // Act
        bool result = _apiClient.HasBearerToken();

        // Assert
        Assert.That(result, Is.True);
    }

    // Verifies that HasBearerToken returns false when no token is set.
    [Test]
    public void HasBearerToken_ShouldReturnFalseWhenNoTokenExists()
    {
        // Arrange
        _apiClient.ClearBearerToken();

        // Act
        bool result = _apiClient.HasBearerToken();

        // Assert
        Assert.That(result, Is.False);
    }

    // Verifies that PostAsync includes the Bearer token in the Authorization header when a token is set.
    [Test]
    public async Task PostAsync_ShouldIncludeBearerToken()
    {
        // Arrange
        string token = "abc123xyz";

        _apiClient.SetBearerToken(token);

        var newPost = new
        {
            Title = "Authentication test",
            Body = "Testing POST with Bearer authentication.",
            UserId = 1
        };

        // Act
        using var response = await _apiClient.PostAsync(
            "posts",
            newPost);

        // Assert
        Assert.That(
            response.RequestMessage!.Headers.Authorization,
            Is.Not.Null);

        Assert.That(
            response.RequestMessage.Headers.Authorization!.Scheme,
            Is.EqualTo("Bearer"));

        Assert.That(
            response.RequestMessage.Headers.Authorization.Parameter,
            Is.EqualTo(token));
    }

    // Verifies that PutAsync includes the Bearer token in the Authorization header when a token is set.
    [Test]
    public async Task PutAsync_ShouldIncludeBearerToken()
    {
        // Arrange
        string token = "abc123xyz";

        _apiClient.SetBearerToken(token);

        var updatedPost = new
        {
            Id = 1,
            Title = "Authenticated update",
            Body = "Testing PUT with Bearer authentication.",
            UserId = 1
        };

        // Act
        using var response = await _apiClient.PutAsync(
            "posts/1",
            updatedPost);

        // Assert
        Assert.That(
            response.RequestMessage!.Headers.Authorization,
            Is.Not.Null);

        Assert.That(
            response.RequestMessage.Headers.Authorization!.Scheme,
            Is.EqualTo("Bearer"));

        Assert.That(
            response.RequestMessage.Headers.Authorization.Parameter,
            Is.EqualTo(token));
    }

    // Verifies that DeleteAsync includes the Bearer token in the Authorization header when a token is set.
    [Test]
    public async Task DeleteAsync_ShouldIncludeBearerToken()
    {
        // Arrange
        string token = "abc123xyz";

        _apiClient.SetBearerToken(token);

        // Act
        using var response = await _apiClient.DeleteAsync("posts/1");

        // Assert
        Assert.That(
            response.RequestMessage!.Headers.Authorization,
            Is.Not.Null);

        Assert.That(
            response.RequestMessage.Headers.Authorization!.Scheme,
            Is.EqualTo("Bearer"));

        Assert.That(
            response.RequestMessage.Headers.Authorization.Parameter,
            Is.EqualTo(token));
    }

    // Verifies that the SetUp method applies the configured access token from ApiSettings to the HttpClient.
    [Test]
    public void SetUp_ShouldApplyConfiguredAccessToken()
    {
        // Arrange
        string? accessToken = ApiSettings.AccessToken;

        if (string.IsNullOrWhiteSpace(accessToken))
        {
            Assert.Ignore("No API access token is configured.");
        }

        // Assert
        Assert.That(
            _httpClient.DefaultRequestHeaders.Authorization,
            Is.Not.Null);

        Assert.That(
            _httpClient.DefaultRequestHeaders.Authorization!.Scheme,
            Is.EqualTo("Bearer"));

        Assert.That(
            _httpClient.DefaultRequestHeaders.Authorization.Parameter,
            Is.EqualTo(accessToken));
    }
}