using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace TylerSupportPortal.Tests.Services;

public class FakeHttpMessageHandler : HttpMessageHandler
{
    private readonly HttpStatusCode _statusCode;
    private readonly string _responseBody;

    public FakeHttpMessageHandler(
    HttpStatusCode statusCode,
    string responseBody = "")
    {
        _statusCode = statusCode;
        _responseBody = responseBody;
    }

    protected override Task<HttpResponseMessage> SendAsync(
    HttpRequestMessage request,
    CancellationToken cancellationToken)
    {
        var response = new HttpResponseMessage(_statusCode)
        {
            Content = new StringContent(
                _responseBody,
                System.Text.Encoding.UTF8,
                "application/json")
        };

        return Task.FromResult(response);
    }
}