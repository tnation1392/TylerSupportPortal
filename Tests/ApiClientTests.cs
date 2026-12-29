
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
    internal partial class ApiClientTests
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

        // Verifies that GetAsync returns a response with the correct Content-Type header.
        [Test]
        public async Task GetAsync_ShouldReturnJsonContentType()
        {
            // Arrange
            var response = await _httpClient.GetAsync("posts/1");

            // Assert
            Assert.That(response.Content.Headers.ContentType?.MediaType,
                Is.EqualTo("application/json"));
        }

        // Verifies that GetAsync returns a response body that contains expected JSON properties.
        [Test]
        public async Task GetAsync_ShouldReturnResponseBody()
        {
            // Arrange
            var response = await _httpClient.GetAsync("posts/1");

            // Act
            string responseBody =
                await response.Content.ReadAsStringAsync();

            // Assert
            Assert.That(responseBody, Is.Not.Empty);
            Assert.That(responseBody, Does.Contain("userId"));
            Assert.That(responseBody, Does.Contain("title"));
        }

        // Verifies that GetAsync correctly deserializes the response into an ApiPost object.
        [Test]
        public async Task GetAsync_ShouldDeserializeResponseIntoApiPost()
        {
            // Arrange
            var response = await _httpClient.GetAsync("posts/1");

            // Act
            ApiPost? post =
                await response.Content.ReadFromJsonAsync<ApiPost>();

            // Assert
            Assert.That(post, Is.Not.Null);
            Assert.That(post!.Id, Is.EqualTo(1));
            Assert.That(post.UserId, Is.EqualTo(1));
            Assert.That(post.Title, Is.Not.Empty);
            Assert.That(post.Body, Is.Not.Empty);
        }

        // Verifies that GetAsync returns a deserialized ApiPost object with expected property values.
        [Test]
        public async Task GetAsync_ShouldReturnDeserializedApiPost()
        {
            // Act
            ApiPost? post = await _apiClient.GetAsync<ApiPost>("posts/1");

            // Assert
            Assert.That(post, Is.Not.Null);
            Assert.That(post!.Id, Is.EqualTo(1));
            Assert.That(post.UserId, Is.EqualTo(1));
            Assert.That(post.Title, Is.Not.Empty);
            Assert.That(post.Body, Is.Not.Empty);
        }

        [Test]
        public async Task GetAsync_ShouldReturnExpectedPostTitle()
        {
            // Act
            ApiPost? post = await _apiClient.GetAsync<ApiPost>("posts/1");

            // Assert
            Assert.That(post, Is.Not.Null);
            Assert.That(
                post!.Title,
                Is.EqualTo("sunt aut facere repellat provident occaecati excepturi optio reprehenderit"));
        }

        // Verifies that GetAsync returns a list of posts and checks the count and IDs of the first few posts.
        [Test]
        public async Task GetAsync_ShouldReturnListOfApiPosts()
        {
            // Act
            List<ApiPost>? posts =
                await _apiClient.GetAsync<List<ApiPost>>("posts");

            // Assert
            Assert.That(posts, Is.Not.Null);
            Assert.That(posts, Is.Not.Empty);
            Assert.That(posts!.Count, Is.EqualTo(100));
            Assert.That(posts[0].Id, Is.EqualTo(1));
            Assert.That(posts[1].Id, Is.EqualTo(2));
            Assert.That(posts[2].Id, Is.EqualTo(3));
        }

        // Verifies that GetAsync returns only posts for user with ID 1 and checks the count and UserId of the returned posts.
        [Test]
        public async Task GetAsync_ShouldReturnOnlyPostsForUserOne()
        {
            // Arrange
            List<ApiPost>? posts =
                await _apiClient.GetAsync<List<ApiPost>>("posts");

            // Act
            var userOnePosts = posts!
                .Where(post => post.UserId == 1)
                .ToList();

            // Assert
            Assert.That(userOnePosts, Is.Not.Empty);
            Assert.That(userOnePosts.Count, Is.EqualTo(10));

            Assert.That(
                userOnePosts.All(post => post.UserId == 1),
                Is.True);
        }

        // Verifies that GetAsync returns a list of posts and checks if a post with ID 5 exists in the list.
        [Test]
        public async Task GetAsync_ShouldContainPostWithIdFive()
        {
            // Arrange
            List<ApiPost>? posts =
                await _apiClient.GetAsync<List<ApiPost>>("posts");

            // Act
            bool postExists = posts!.Any(post => post.Id == 5);

            // Assert
            Assert.That(postExists, Is.True);
        }

        // Verifies that GetAsync returns only posts for user with ID 5 and checks the UserId of the returned posts.
        [Test]
        public async Task GetAsync_ShouldReturnSinglePostWithIdFive()
        {
            // Arrange
            List<ApiPost>? posts =
                await _apiClient.GetAsync<List<ApiPost>>("posts");

            // Act
            ApiPost? post = posts!.SingleOrDefault(post => post.Id == 5);

            // Assert
            Assert.That(post, Is.Not.Null);
            Assert.That(post!.Id, Is.EqualTo(5));
        }

        // Verifies that GetAsync supports query parameters in the request URL.
        [Test]
        public async Task GetAsync_ShouldReturnPostTitles()
        {
            // Arrange
            List<ApiPost>? posts =
                await _apiClient.GetAsync<List<ApiPost>>("posts");

            // Act
            var postTitles = posts!
                .Select(post => post.Title)
                .ToList();

            // Assert
            Assert.That(postTitles, Has.Count.EqualTo(100));
            Assert.That(postTitles, Does.Contain(
                "sunt aut facere repellat provident occaecati excepturi optio reprehenderit"));
        }

        // Verifies that GetAsync supports OrderBy query parameters in the request URL.
        [Test]
        public async Task GetAsync_ShouldSortPostsByIdAscending()
        {
            // Arrange
            List<ApiPost>? posts =
                await _apiClient.GetAsync<List<ApiPost>>("posts");

            // Act
            var sortedPosts = posts!
                .OrderBy(post => post.Id)
                .ToList();

            // Assert
            Assert.That(sortedPosts.First().Id, Is.EqualTo(1));
            Assert.That(sortedPosts.Last().Id, Is.EqualTo(100));
        }

        // Verifies that GetAsync supports Count query parameters in the request URL.
        [Test]
        public async Task GetAsync_ShouldReturnExpectedPostCountForUserOne()
        {
            // Arrange
            List<ApiPost>? posts =
                await _apiClient.GetAsync<List<ApiPost>>("posts");

            // Act
            int userOnePostCount =
                posts!.Count(post => post.UserId == 1);

            // Assert
            Assert.That(userOnePostCount, Is.EqualTo(10));
        }

        // Verifies that GetAsync returns the expected minimum and maximum post IDs from the list of posts.
        [Test]
        public async Task GetAsync_ShouldReturnExpectedMinimumAndMaximumPostIds()
        {
            // Arrange
            List<ApiPost>? posts =
                await _apiClient.GetAsync<List<ApiPost>>("posts");

            // Act
            int minimumId = posts!.Min(post => post.Id);
            int maximumId = posts.Max(post => post.Id);

            // Assert
            Assert.That(minimumId, Is.EqualTo(1));
            Assert.That(maximumId, Is.EqualTo(100));
        }

        // Verifies that GetAsync returns the expected average post ID from the list of posts.
        [Test]
        public async Task GetAsync_ShouldReturnExpectedAveragePostId()
        {
            // Arrange
            List<ApiPost>? posts =
                await _apiClient.GetAsync<List<ApiPost>>("posts");

            // Act
            double averageId = posts!.Average(post => post.Id);

            // Assert
            Assert.That(averageId, Is.EqualTo(50.5));
        }

        // Verifies that GetAsync returns the expected average post ID for user with ID 1 from the list of posts.
        [Test]
        public async Task GetAsync_ShouldReturnExpectedAveragePostIdForUserOne()
        {
            // Arrange
            List<ApiPost>? posts =
                await _apiClient.GetAsync<List<ApiPost>>("posts");

            // Act
            double averageId = posts!
                .Where(post => post.UserId == 1)
                .Average(post => post.Id);

            // Assert
            Assert.That(averageId, Is.EqualTo(5.5));
        }

        // Verifies that GetAsync returns a list of posts without any null records.
        [Test]
        public async Task GetAsync_ShouldReturnPostsWithoutNullRecords()
        {
            // Arrange
            List<ApiPost>? posts =
                await _apiClient.GetAsync<List<ApiPost>>("posts");

            // Act
            bool containsNullPosts = posts!.Any(post => post == null);

            // Assert
            Assert.That(containsNullPosts, Is.False);
        }

        // Verifies that GetAsync returns posts that have non-empty titles.
        [Test]
        public async Task GetAsync_ShouldReturnPostsWithTitles()
        {
            // Arrange
            List<ApiPost>? posts =
                await _apiClient.GetAsync<List<ApiPost>>("posts");

            // Act
            bool allPostsHaveTitles = posts!
                .All(post => !string.IsNullOrWhiteSpace(post.Title));

            // Assert
            Assert.That(allPostsHaveTitles, Is.True);
        }

        // Verifies that GetAsync returns posts that have non-empty bodies.
        [Test]
        public async Task GetAsync_ShouldReturnPostsWithBodies()
        {
            // Arrange
            List<ApiPost>? posts =
                await _apiClient.GetAsync<List<ApiPost>>("posts");

            // Act
            bool allPostsHaveBodies = posts!
                .All(post => !string.IsNullOrWhiteSpace(post.Body));

            // Assert
            Assert.That(allPostsHaveBodies, Is.True);
        }

        // Verifies that GetAsync returns NotFound for a post that does not exist.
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

        // Verifies that GetAsync throws an exception for a post that does not exist.
        [Test]
        public void GetAsync_ShouldThrowExceptionForInvalidPostId()
        {
            // Act & Assert
            Assert.ThrowsAsync<HttpRequestException>(async () =>
                await _apiClient.GetAsync<ApiPost>("posts/9999"));
        }
    }
}
