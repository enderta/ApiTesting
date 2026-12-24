
namespace ApiTesting.Clients;

public abstract class BaseApiClient
{
    protected readonly IApiClient Api;

    protected BaseApiClient(IApiClient apiClient)
    {
        Api = apiClient;
    }

    protected Task<HttpResponseMessage> GetAsync(
        string endpoint,
        CancellationToken cancellationToken = default)
    {
        return Api.GetAsync(endpoint, cancellationToken);
    }

    protected Task<HttpResponseMessage> PostAsync<T>(
        string endpoint,
        T data,
        CancellationToken cancellationToken = default)
    {
        return Api.PostAsync(endpoint, data, cancellationToken);
    }

    protected Task<HttpResponseMessage> PutAsync<T>(
        string endpoint,
        T data,
        CancellationToken cancellationToken = default)
    {
        return Api.PutAsync(endpoint, data, cancellationToken);
    }

    protected Task<HttpResponseMessage> DeleteAsync(
        string endpoint,
        CancellationToken cancellationToken = default)
    {
        return Api.DeleteAsync(endpoint, cancellationToken);
    }
}
