using System;
using System.Collections.Generic;
using System.Text;

namespace TylerSupportPortal.Tests.Configuration;

public static class ApiSettings
{
    public static string EnvironmentName { get; } =
        Environment.GetEnvironmentVariable("TEST_ENV")
        ?? "Development";

    public static string BaseUrl { get; } =
        Environment.GetEnvironmentVariable("TEST_API_URL")
        ?? EnvironmentName switch
        {
            "Development" => "https://jsonplaceholder.typicode.com/",
            "Testing" => "https://jsonplaceholder.typicode.com/",
            "Staging" => "https://jsonplaceholder.typicode.com/",
            "Production" => "https://jsonplaceholder.typicode.com/",
            _ => throw new InvalidOperationException(
                $"Unknown test environment: {EnvironmentName}")
        };
}