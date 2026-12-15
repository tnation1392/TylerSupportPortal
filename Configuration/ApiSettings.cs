
using System;
using System.Collections.Generic;
using System.Text;

namespace TylerSupportPortal.Tests.Configuration;

public static class ApiSettings
{
    public static ApiEnvironment Environment { get; } =
        ParseEnvironment(
            System.Environment.GetEnvironmentVariable("TEST_ENV"));

    public static string BaseUrl { get; } =
        GetBaseUrl(
            Environment,
            System.Environment.GetEnvironmentVariable("TEST_API_URL"));

    // Lesson 76: Authentication configuration
    public static string? AccessToken { get; } =
        System.Environment.GetEnvironmentVariable("TEST_API_TOKEN");

    internal static string GetBaseUrl(
        ApiEnvironment environment,
        string? apiUrlOverride)
    {
        if (!string.IsNullOrWhiteSpace(apiUrlOverride))
        {
            return apiUrlOverride;
        }

        return environment switch
        {
            ApiEnvironment.Development =>
                "https://jsonplaceholder.typicode.com/",

            ApiEnvironment.Testing =>
                "https://jsonplaceholder.typicode.com/",

            ApiEnvironment.Staging =>
                "https://jsonplaceholder.typicode.com/",

            ApiEnvironment.Production =>
                "https://jsonplaceholder.typicode.com/",

            _ => throw new InvalidOperationException(
                $"Unknown test environment: {environment}")
        };
    }

    internal static ApiEnvironment ParseEnvironment(
        string? environmentName)
    {
        if (string.IsNullOrWhiteSpace(environmentName))
        {
            return ApiEnvironment.Development;
        }

        if (Enum.TryParse(
            environmentName,
            ignoreCase: true,
            out ApiEnvironment environment)
            && Enum.IsDefined(environment))
        {
            return environment;
        }

        throw new InvalidOperationException(
            $"Unknown test environment: {environmentName}");
    }
}
