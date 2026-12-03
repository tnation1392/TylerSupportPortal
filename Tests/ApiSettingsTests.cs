using System;
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using TylerSupportPortal.Tests.Configuration;

namespace TylerSupportPortal.Tests.Tests;

public class ApiSettingsTests
{
    [TestCase("Development", ApiEnvironment.Development)]
    [TestCase("Testing", ApiEnvironment.Testing)]
    [TestCase("Staging", ApiEnvironment.Staging)]
    [TestCase("Production", ApiEnvironment.Production)]
    public void ParseEnvironment_ShouldReturnCorrectEnvironment(
        string environmentName,
        ApiEnvironment expectedEnvironment)
    {
        // Arrange & Act
        var result = ApiSettings.ParseEnvironment(environmentName);

        // Assert
        Assert.That(result, Is.EqualTo(expectedEnvironment));
    }

    [TestCase("Testng")]
    [TestCase("RandomValue")]
    [TestCase("99")]
    [TestCase("-1")]
    public void ParseEnvironment_ShouldThrowExceptionForInvalidEnvironment(
    string environmentName)
    {
        // Arrange & Act
        var exception = Assert.Throws<InvalidOperationException>(
            () => ApiSettings.ParseEnvironment(environmentName));

        // Assert
        Assert.That(
            exception!.Message,
            Does.Contain(environmentName));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void ParseEnvironment_ShouldDefaultToDevelopment(
    string? environmentName)
    {
        // Arrange & Act
        var result = ApiSettings.ParseEnvironment(environmentName);

        // Assert
        Assert.That(
            result,
            Is.EqualTo(ApiEnvironment.Development));
    }

    [TestCase(ApiEnvironment.Development)]
    [TestCase(ApiEnvironment.Testing)]
    [TestCase(ApiEnvironment.Staging)]
    [TestCase(ApiEnvironment.Production)]
    public void GetBaseUrl_ShouldReturnCorrectUrl(
    ApiEnvironment environment)
    {
        // Arrange
        string expectedUrl =
            "https://jsonplaceholder.typicode.com/";

        // Act
        string result = ApiSettings.GetBaseUrl(environment, null);

        // Assert
        Assert.That(result, Is.EqualTo(expectedUrl));
    }

    [TestCase(ApiEnvironment.Development)]
    [TestCase(ApiEnvironment.Testing)]
    [TestCase(ApiEnvironment.Staging)]
    [TestCase(ApiEnvironment.Production)]
    public void GetBaseUrl_ShouldPrioritizeCustomUrl(
    ApiEnvironment environment)
    {
        // Arrange
        string customUrl = "https://custom-api.example.com/";

        // Act
        string result = ApiSettings.GetBaseUrl(
            environment,
            customUrl);

        // Assert
        Assert.That(result, Is.EqualTo(customUrl));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void GetBaseUrl_ShouldUseDefaultWhenOverrideIsEmpty(
    string? apiUrlOverride)
    {
        // Arrange
        string expectedUrl =
            "https://jsonplaceholder.typicode.com/";

        // Act
        string result = ApiSettings.GetBaseUrl(
            ApiEnvironment.Testing,
            apiUrlOverride);

        // Assert
        Assert.That(result, Is.EqualTo(expectedUrl));
    }
}


