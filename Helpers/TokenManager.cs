using ApiTesting.Clients;

namespace ApiTesting.Helpers;

public sealed class TokenManager : IDisposable
{
    private readonly AuthClient _authClient;
    private readonly IApiClient _apiClient;
    private readonly SemaphoreSlim _authenticationLock = new(1, 1);
    private string? _token;

    public TokenManager(
        AuthClient authClient,
        IApiClient apiClient)
    {
        _authClient = authClient;
        _apiClient = apiClient;
    }

    public async Task<string> GetTokenAsync(
        CancellationToken cancellationToken = default)
    {
        await _authenticationLock.WaitAsync(cancellationToken);

        try
        {
            _token ??= await _authClient.LoginAsync(cancellationToken);
            _apiClient.SetAuthenticationToken(_token);

            return _token;
        }
        finally
        {
            _authenticationLock.Release();
        }
    }

    public void Dispose()
    {
        _authenticationLock.Dispose();
    }
}
