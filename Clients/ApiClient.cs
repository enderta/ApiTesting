
using System.Net.Http.Json;

namespace ApiTesting.Clients;

public class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;

    public ApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;

        // Tell the API we expect JSON responses
        _httpClient.DefaultRequestHeaders.Accept.Clear();

        _httpClient.DefaultRequestHeaders.Accept.Add(
            new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(
                "application/json"
            )
        );
    }

    public async Task<HttpResponseMessage> GetAsync(
        string endpoint)
    {
        return await _httpClient.GetAsync(endpoint);
    }

    public async Task<HttpResponseMessage> PostAsync<T>(
        string endpoint,
        T data)
    {
        return await _httpClient.PostAsJsonAsync(endpoint, data);
    }

    public async Task<HttpResponseMessage> PutAsync<T>(
        string endpoint,
        T data)
    {
        return await _httpClient.PutAsJsonAsync(endpoint, data);
    }

    public async Task<HttpResponseMessage> DeleteAsync(
        string endpoint)
    {
        return await _httpClient.DeleteAsync(endpoint);
    }

    public void SetAuthenticationToken(string token)
    {
        _httpClient.DefaultRequestHeaders.Remove("Cookie");

        _httpClient.DefaultRequestHeaders.Add(
            "Cookie",
            $"token={token}"
        );
    }
}
