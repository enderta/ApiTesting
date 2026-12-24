using System.Text;
using System.Text.Json;
using ApiTesting.Configuration;
using Microsoft.Extensions.Configuration;
using AwesomeAssertions;

namespace ApiTesting.Tests;

public class ApiSettingsTests
{
    [Fact]
    public void FromConfiguration_WithValidValues_CreatesSettings()
    {
        var configuration = CreateConfiguration(
            "https://api.example.test",
            "15",
            "test-user",
            "test-password");

        var settings = ApiSettings.FromConfiguration(configuration);

        settings.BaseAddress.Should().Be(new Uri("https://api.example.test"));
        settings.RequestTimeout.Should().Be(TimeSpan.FromSeconds(15));
        settings.Username.Should().Be("test-user");
        settings.Password.Should().Be("test-password");
    }

    [Fact]
    public void FromConfiguration_WhenBaseUrlIsMissing_ThrowsHelpfulError()
    {
        var configuration = CreateConfiguration(
            null,
            "15",
            "test-user",
            "test-password");

        var act = () => ApiSettings.FromConfiguration(configuration);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*ApiSettings:BaseUrl*");
    }

    [Fact]
    public void FromConfiguration_WhenPasswordIsMissing_ThrowsHelpfulError()
    {
        var configuration = CreateConfiguration(
            "https://api.example.test",
            "15",
            "test-user",
            null);

        var act = () => ApiSettings.FromConfiguration(configuration);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Authentication:Password*");
    }

    [Theory]
    [InlineData("not-a-url")]
    [InlineData("ftp://api.example.test")]
    public void FromConfiguration_WhenBaseUrlIsInvalid_ThrowsHelpfulError(
        string baseUrl)
    {
        var configuration = CreateConfiguration(
            baseUrl,
            "15",
            "test-user",
            "test-password");

        var act = () => ApiSettings.FromConfiguration(configuration);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*ApiSettings:BaseUrl*");
    }

    [Fact]
    public void FromConfiguration_WhenTimeoutIsNotPositive_ThrowsHelpfulError()
    {
        var configuration = CreateConfiguration(
            "https://api.example.test",
            "0",
            "test-user",
            "test-password");

        var act = () => ApiSettings.FromConfiguration(configuration);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*RequestTimeoutSeconds*");
    }

    private static IConfiguration CreateConfiguration(
        string? baseUrl,
        string? timeoutSeconds,
        string? username,
        string? password)
    {
        var json = JsonSerializer.Serialize(new
        {
            ApiSettings = new
            {
                BaseUrl = baseUrl,
                RequestTimeoutSeconds = timeoutSeconds
            },
            Authentication = new
            {
                Username = username,
                Password = password
            }
        });
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));

        return new ConfigurationBuilder()
            .AddJsonStream(stream)
            .Build();
    }
}
