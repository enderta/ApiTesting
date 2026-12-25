
using System.Net.Http.Json;
using ApiTesting.Configuration;
using ApiTesting.Models;

namespace ApiTesting.Clients;

public sealed class AuthClient : BaseApiClient
{
    private readonly ApiSettings _settings;

    public AuthClient(IApiClient apiClient, ApiSettings settings)
        : base(apiClient)
    {
        _settings = settings;
    }

    public async Task<string> LoginAsync(
        CancellationToken cancellationToken = default)
    {
        var loginRequest = new LoginRequest
        {
            Email = _settings.Username,
            Password = _settings.Password
        };

        using var response = await PostAsync(
            "auth/login",
            loginRequest,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var loginResponse =
            await response.Content
                .ReadFromJsonAsync<LoginResponse>(
                    cancellationToken: cancellationToken)
                ?? throw new InvalidOperationException(
                    "The authentication endpoint returned an empty response.");

        var accessToken = loginResponse.Data?.AccessToken;

        if (string.IsNullOrWhiteSpace(accessToken))
        {
            throw new InvalidOperationException(
                "The authentication endpoint did not return a JWT access token.");
        }

        return accessToken;
    }
}
