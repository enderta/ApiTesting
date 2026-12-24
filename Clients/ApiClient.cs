
using System.Net.Http.Json;
using System.Net.Http.Headers;

namespace ApiTesting.Clients;

public class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;

    public ApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<HttpResponseMessage> GetAsync(
        string endpoint,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetAsync(endpoint, cancellationToken);
    }

    public async Task<HttpResponseMessage> PostAsync<T>(
        string endpoint,
        T data,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.PostAsJsonAsync(
            endpoint,
            data,
            cancellationToken);
    }

    public async Task<HttpResponseMessage> PutAsync<T>(
        string endpoint,
        T data,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.PutAsJsonAsync(
            endpoint,
            data,
            cancellationToken);
    }

    public async Task<HttpResponseMessage> DeleteAsync(
        string endpoint,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.DeleteAsync(endpoint, cancellationToken);
    }

    public void SetAuthenticationToken(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);

        _httpClient.DefaultRequestHeaders.Remove("Cookie");
        _httpClient.DefaultRequestHeaders.Add(
            "Cookie",
            $"token={token}");
    }
}
