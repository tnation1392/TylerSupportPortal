
using NUnit.Framework;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using TylerSupportPortal.Tests.Models;
using TylerSupportPortal.Tests.Models;
using TylerSupportPortal.Tests.Services;
using TylerSupportPortal.Tests.Configuration;

namespace TylerSupportPortal.Tests.Tests
{
    internal class ApiClientTests
    {
        private HttpClient _httpClient = null!;
        private ApiClient _apiClient = null!;

        // SETUP
        // Creates the configuration, HttpClient, and ApiClient
        // before each test runs.
        [SetUp]
        public void SetUp()
        {
            var configuration = new ApiConfiguration(
                ApiSettings.Environment,
                ApiSettings.BaseUrl);

            _httpClient = new HttpClient();

            _apiClient = new ApiClient(
                _httpClient,
                configuration);

            if (!string.IsNullOrWhiteSpace(ApiSettings.AccessToken))
            {
                _apiClient.SetBearerToken(ApiSettings.AccessToken);
            }


        }

        // TEARDOWN
        // Disposes of HttpClient after each test finishes.
        [TearDown]
        public void TearDown()
        {
            _httpClient.Dispose();
        }


        // GET TEST
        // Verifies that a post can be retrieved
        // and deserialized into an ApiPost object.
        [Test]
        public async Task GetAsync_ShouldReturnSuccessfulResponse()
        {
            var apiPost = await _apiClient.GetAsync<ApiPost>("posts/1");

            Assert.That(apiPost, Is.Not.Null);
            Assert.That(apiPost!.UserId, Is.EqualTo(1));
            Assert.That(apiPost.Id, Is.EqualTo(1));
            Assert.That(apiPost.Title, Is.Not.Empty);
            Assert.That(apiPost.Body, Is.Not.Empty);
        }


        // GET USER TEST
        // Verifies that a user can be retrieved
        // and deserialized into an ApiUser object.
        [Test]
        public async Task Get_Async_ShouldReturnUser()
        {
            var user = await _apiClient.GetAsync<ApiUser>("users/1");

            Assert.That(user, Is.Not.Null);
            Assert.That(user!.Id, Is.EqualTo(1));
            Assert.That(user.Name, Is.Not.Empty);
            Assert.That(user.Username, Is.Not.Empty);
            Assert.That(user.Email, Is.Not.Empty);
        }


        // POST TEST
        // Verifies that a new post can be submitted
        // and that the API returns the created post.
        [Test]
        public async Task PostAsync_ShouldCreatePost()
        {
            var newPost = new
            {
                title = "My first automated POST",
                body = "Testing API automation with C#",
                userId = 1
            };

            using var response = await _apiClient.PostAsync(
                "posts",
                newPost);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.Created));

            var createdPost =
                await response.Content.ReadFromJsonAsync<ApiPost>();

            Assert.That(createdPost, Is.Not.Null);
            Assert.That(createdPost!.Title, Is.EqualTo(newPost.title));
            Assert.That(createdPost.Body, Is.EqualTo(newPost.body));
            Assert.That(createdPost.UserId, Is.EqualTo(newPost.userId));
            Assert.That(createdPost.Id, Is.GreaterThan(0));
        }


        // NEGATIVE GET TEST
        // Verifies that requesting a nonexistent post
        // returns a 404 Not Found response.
        [Test]
        public async Task GetAsync_ShouldReturnNotFound()
        {
            using var response =
                await _httpClient.GetAsync("posts/999999");

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.NotFound));
        }


        // PUT TEST
        // Verifies that an existing post can be updated.
        [Test]
        public async Task PutAsync_ShouldUpdatePost()
        {
            var updatedPost = new
            {
                id = 1,
                title = "Updated support ticket",
                body = "Testing PUT requests with C#",
                userId = 1
            };

            using var response = await _apiClient.PutAsync(
                "posts/1",
                updatedPost);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            var result =
                await response.Content.ReadFromJsonAsync<ApiPost>();

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Id, Is.EqualTo(1));
            Assert.That(result.Title, Is.EqualTo(updatedPost.title));
            Assert.That(result.Body, Is.EqualTo(updatedPost.body));
        }


        // DELETE TEST
        // Verifies that a post can be deleted successfully.
        [Test]
        public async Task DeleteAsync_ShouldDeletePost()
        {
            using var response =
                await _apiClient.DeleteAsync("posts/1");

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));
        }


        // CONFIGURATION TEST
        // Verifies that the environment defaults to Development.
        [Test]
        public void EnvironmentName_ShouldDefaultToDevelopment()
        {
            Assert.That(
                ApiSettings.Environment,
                Is.EqualTo(ApiEnvironment.Development));
        }

        //Testing that ApiClient should use the BaseUrl from configuration
        [Test]
        public void ApiClient_ShouldUseConfiguredBaseUrl()
        {
            // Arrange
            using var httpClient = new HttpClient();

            var configuration = new ApiConfiguration(
                ApiEnvironment.Testing,
                "https://testing-api.example.com/");

            // Act
            var apiClient = new ApiClient(
                httpClient,
                configuration);

            // Assert
            Assert.That(
                httpClient.BaseAddress,
                Is.EqualTo(new Uri("https://testing-api.example.com/")));
        }

        // Verifies that ApiClient automatically configures
        // the Accept header to request JSON responses.
        [Test]
        public void ApiClient_ShouldIncludeJsonAcceptHeader()
        {
            // Arrange & Act
            var acceptHeader = _httpClient.DefaultRequestHeaders.Accept;

            // Assert
            Assert.That(
                acceptHeader.ToString(),
                Does.Contain("application/json"));
        }

        // Verifies that ApiClient can add custom HTTP headers.
        [Test]
        public void ApiClient_ShouldAddCustomHeader()
        {
            // Arrange
            string headerName = "X-Client-Name";
            string headerValue = "TylerQA";

            // Act
            _apiClient.AddHeader(headerName, headerValue);

            // Assert
            Assert.That(
                _httpClient.DefaultRequestHeaders.Contains(headerName),
                Is.True);

            Assert.That(
                _httpClient.DefaultRequestHeaders.GetValues(headerName),
                Does.Contain(headerValue));
        }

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
    }
}
