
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
            Username = _settings.Username,
            Password = _settings.Password
        };

        using var response = await PostAsync(
            "/auth",
            loginRequest,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var loginResponse =
            await response.Content
                .ReadFromJsonAsync<LoginResponse>(
                    cancellationToken: cancellationToken)
                ?? throw new InvalidOperationException(
                    "The authentication endpoint returned an empty response.");

        if (string.IsNullOrWhiteSpace(loginResponse.Token))
        {
            throw new InvalidOperationException(
                "The authentication endpoint returned an empty token.");
        }

        return loginResponse.Token;
    }
}
