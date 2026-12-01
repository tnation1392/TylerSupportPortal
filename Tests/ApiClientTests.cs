using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TylerSupportPortal.Tests.Models;
using TylerSupportPortal.Tests.Services;


namespace TylerSupportPortal.Tests.Tests
{
    internal class ApiClientTests
    {
        [Test]
        public async Task GetAsync_ShouldReturnSuccessfulResponse()
        {
            using var httpClient = new HttpClient();

            httpClient.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");

            var apiClient = new ApiClient(httpClient);

            var apiPost = await apiClient.GetAsync<ApiPost>("posts/1");
        
            Assert.That(apiPost, Is.Not.Null);
            Assert.That(apiPost.UserId, Is.EqualTo(1));
            Assert.That(apiPost.Id, Is.EqualTo(1));
            Assert.That(apiPost.Title, Is.Not.Empty);
            Assert.That(apiPost.Body, Is.Not.Empty);

        }

        [Test]

        public async Task Get_Async_ShouldReturnUser()
                    {
            using var httpClient = new HttpClient();

            httpClient.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");

            var apiClient = new ApiClient(httpClient);

            var user = await apiClient.GetAsync<ApiUser>("users/1");

            Assert.That(user, Is.Not.Null);
            Assert.That(user.Id, Is.EqualTo(1));
            Assert.That(user.Name, Is.Not.Empty);
            Assert.That(user.Username, Is.Not.Empty);
            Assert.That(user.Email, Is.Not.Empty);
        }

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
    }
}
