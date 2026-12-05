using System;
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using TylerSupportPortal.Tests.Configuration;

namespace TylerSupportPortal.Tests.Tests;

/// <summary>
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

    //Test cases for invalid environment names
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

    //Test cases for null, empty, or whitespace environment names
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

    //Test to make sure the BaseUrl returns correctly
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

    //Test showing that BaseUrl prioritizes the custom url given over the default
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

    //Test to show that BaseUrl uses the default when the override is empty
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

    //Test to show the ApiConfiguration stores the correct environment and BaseUrl
    [Test]
    public void ApiConfiguration_ShouldStoreEnvironmentAndBaseUrl()
    {
        // Arrange
        var configuration = new ApiConfiguration(
            ApiEnvironment.Testing,
            "https://testing-api.example.com/");

        // Assert
        Assert.That(
            configuration.Environment,
            Is.EqualTo(ApiEnvironment.Testing));

        Assert.That(
            configuration.BaseUrl,
            Is.EqualTo("https://testing-api.example.com/"));
    }

    //Testing that multiple ApiConfigurations can exist and not cause issues
    [Test]
    public void ApiConfiguration_ShouldSupportMultipleConfigurations()
    {
        // Arrange
        var testingConfig = new ApiConfiguration(
            ApiEnvironment.Testing,
            "https://testing-api.example.com/");

        var stagingConfig = new ApiConfiguration(
            ApiEnvironment.Staging,
            "https://staging-api.example.com/");

        // Assert
        Assert.That(
            testingConfig.Environment,
            Is.EqualTo(ApiEnvironment.Testing));

        Assert.That(
            stagingConfig.Environment,
            Is.EqualTo(ApiEnvironment.Staging));

        Assert.That(
            testingConfig.BaseUrl,
            Is.Not.EqualTo(stagingConfig.BaseUrl));
    }
}


