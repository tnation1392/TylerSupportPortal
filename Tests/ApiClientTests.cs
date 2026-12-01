using NUnit.Framework.Internal.Execution;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TylerSupportPortal.Tests.Models;
using TylerSupportPortal.Tests.Services;
using TylerSupportPortal.Tests.Configuration;


namespace TylerSupportPortal.Tests.Tests
{
    internal class ApiClientTests
    {
        private HttpClient _httpClient = null!;
        private ApiClient _apiClient = null!;

        [SetUp]
        public void SetUp()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(ApiSettings.BaseUrl)
            };

            _apiClient = new ApiClient(_httpClient);
        }

        [TearDown]
        public void TearDown()
        {
            _httpClient.Dispose();
        }


        // Tests the GetAsync method of the ApiClient class to ensure it returns a successful response and deserializes the response content into an ApiPost object.
        [Test]
        public async Task GetAsync_ShouldReturnSuccessfulResponse()
        {
            var apiPost = await _apiClient.GetAsync<ApiPost>("posts/1");

            Assert.That(apiPost, Is.Not.Null);
            Assert.That(apiPost.UserId, Is.EqualTo(1));
            Assert.That(apiPost.Id, Is.EqualTo(1));
            Assert.That(apiPost.Title, Is.Not.Empty);
            Assert.That(apiPost.Body, Is.Not.Empty);

        }

        [Test]

        // Tests the GetAsync method of the ApiClient class to ensure it returns a user and deserializes the response content into an ApiUser object.
        public async Task Get_Async_ShouldReturnUser()
        {
            var user = await _apiClient.GetAsync<ApiUser>("users/1");

            Assert.That(user, Is.Not.Null);
            Assert.That(user.Id, Is.EqualTo(1));
            Assert.That(user.Name, Is.Not.Empty);
            Assert.That(user.Username, Is.Not.Empty);
            Assert.That(user.Email, Is.Not.Empty);
        }

        // Tests the PostAsync method of the ApiClient class to ensure it creates a new post and returns a successful response with the created post's details.
        [Test]
        public async Task PostAsync_ShouldCreatePost()
        {
            using var httpClient = new HttpClient();

            httpClient.BaseAddress =
                new Uri("https://jsonplaceholder.typicode.com/");

            var apiClient = new ApiClient(httpClient);

            var newPost = new
            {
                title = "My first automated POST",
                body = "Testing API automation with C#",
                userId = 1
            };

            using var response = await apiClient.PostAsync("posts", newPost);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

            var createdPost = await response.Content.ReadFromJsonAsync<ApiPost>();

            Assert.That(createdPost, Is.Not.Null);
            Assert.That(createdPost!.Title, Is.EqualTo(newPost.title));
            Assert.That(createdPost.Body, Is.EqualTo(newPost.body));
            Assert.That(createdPost.UserId, Is.EqualTo(newPost.userId));
            Assert.That(createdPost.Id, Is.GreaterThan(0));
        }

        // Tests the GetAsync method of the ApiClient class to ensure it returns a NotFound response when requesting a non-existent post.
        [Test]
        public async Task GetAsync_ShouldReturnNotFound()
        {
            using var httpClient = new HttpClient();

            httpClient.BaseAddress =
                new Uri("https://jsonplaceholder.typicode.com/");

            var apiClient = new ApiClient(httpClient);

            using var response = await apiClient.HttpClient.GetAsync("posts/999999");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        // Tests the PutAsync method of the ApiClient class to ensure it updates an existing post and returns a successful response with the updated post's details.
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

            using var response = await _apiClient.PutAsync("posts/1", updatedPost);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var result = await response.Content.ReadFromJsonAsync<ApiPost>();

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Id, Is.EqualTo(1));
            Assert.That(result.Title, Is.EqualTo(updatedPost.title));
            Assert.That(result.Body, Is.EqualTo(updatedPost.body));
        }

        // Tests the DeleteAsync method of the ApiClient class to ensure it deletes an existing post and returns a successful response.
        [Test]
        public async Task DeleteAsync_ShouldDeletePost()
        {
            var response = await _apiClient.DeleteAsync("posts/1");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }
        // Tests the EnvironmentName property of the ApiSettings class to ensure it defaults to "Development" when the TEST_ENV environment variable is not set.
        [Test]
        public void EnvironmentName_ShouldDefaultToDevelopment()
        {
            Assert.That(
                ApiSettings.Environment,
                Is.EqualTo(ApiEnvironment.Development));
        }
    }
}
