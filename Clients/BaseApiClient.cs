
namespace ApiTesting.Clients;

public abstract class BaseApiClient
{
    protected readonly IApiClient Api;

    protected BaseApiClient(IApiClient apiClient)
{
    Api = apiClient;
}

    protected Task<HttpResponseMessage> GetAsync(
        string endpoint)
    {
        return Api.GetAsync(endpoint);
    }

    protected Task<HttpResponseMessage> PostAsync<T>(
        string endpoint,
        T data)
    {
        return Api.PostAsync(endpoint, data);
    }

    protected Task<HttpResponseMessage> PutAsync<T>(
        string endpoint,
        T data)
    {
        return Api.PutAsync(endpoint, data);
    }

    protected Task<HttpResponseMessage> DeleteAsync(
        string endpoint)
    {
        return Api.DeleteAsync(endpoint);
    }
}
