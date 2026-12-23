
using System.Net.Http.Json;
using ApiTesting.Models;

namespace ApiTesting.Clients;

public class AuthClient(IApiClient apiClient) : BaseApiClient(apiClient)
{


    public async Task<string> LoginAsync()
    {
        var loginRequest = new LoginRequest
        {
            Username = "admin",
            Password = "password123"
        };

        var response = await PostAsync(
            "/auth",
            loginRequest
        );

        response.EnsureSuccessStatusCode();

        var loginResponse =
            await response.Content
                .ReadFromJsonAsync<LoginResponse>();

        return loginResponse!.Token;
    }
}
