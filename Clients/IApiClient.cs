
namespace ApiTesting.Clients;

public interface IApiClient
{
    Task<HttpResponseMessage> GetAsync(
        string endpoint,
        CancellationToken cancellationToken = default);

    Task<HttpResponseMessage> PostAsync<T>(
        string endpoint,
        T data,
        CancellationToken cancellationToken = default);

    Task<HttpResponseMessage> PutAsync<T>(
        string endpoint,
        T data,
        CancellationToken cancellationToken = default);

    Task<HttpResponseMessage> DeleteAsync(
        string endpoint,
        CancellationToken cancellationToken = default);

    void SetAuthenticationToken(string token);
}
