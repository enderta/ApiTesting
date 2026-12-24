using System.Globalization;
using Microsoft.Extensions.Configuration;

namespace ApiTesting.Configuration;

public sealed class ApiSettings
{
    private ApiSettings(
        Uri baseAddress,
        TimeSpan requestTimeout,
        string username,
        string password)
    {
        BaseAddress = baseAddress;
        RequestTimeout = requestTimeout;
        Username = username;
        Password = password;
    }

    public Uri BaseAddress { get; }

    public TimeSpan RequestTimeout { get; }

    public string Username { get; }

    public string Password { get; }

    public static ApiSettings FromConfiguration(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var baseUrl = GetRequiredValue(configuration, "ApiSettings:BaseUrl");
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseAddress) ||
            (baseAddress.Scheme != Uri.UriSchemeHttp &&
             baseAddress.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException(
                "Configuration value 'ApiSettings:BaseUrl' must be an absolute HTTP or HTTPS URL.");
        }

        var timeoutValue =
            GetRequiredValue(configuration, "ApiSettings:RequestTimeoutSeconds");
        if (!int.TryParse(
                timeoutValue,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var timeoutSeconds) ||
            timeoutSeconds <= 0)
        {
            throw new InvalidOperationException(
                "Configuration value 'ApiSettings:RequestTimeoutSeconds' must be a positive integer.");
        }

        var username =
            GetRequiredValue(configuration, "Authentication:Username");
        var password =
            GetRequiredValue(configuration, "Authentication:Password");

        return new ApiSettings(
            baseAddress,
            TimeSpan.FromSeconds(timeoutSeconds),
            username,
            password);
    }

    private static string GetRequiredValue(
        IConfiguration configuration,
        string key)
    {
        var value = configuration[key];
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"Required configuration value '{key}' is missing or empty.");
        }

        return value;
    }
}