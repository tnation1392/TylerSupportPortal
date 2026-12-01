using System;
using System.Collections.Generic;
using System.Text;

namespace TylerSupportPortal.Tests.Configuration;

public static class ApiSettings
{
    public static ApiEnvironment Environment { get; } =
        GetEnvironment();

    public static string BaseUrl { get; } =
        System.Environment.GetEnvironmentVariable("TEST_API_URL")
        ?? Environment switch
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
                $"Unknown test environment: {Environment}")
        };

    private static ApiEnvironment GetEnvironment()
    {
        string? environmentName =
            System.Environment.GetEnvironmentVariable("TEST_ENV");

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
