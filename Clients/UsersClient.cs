using ApiTesting.Models;

namespace ApiTesting.Clients;

public sealed class UsersClient : BaseApiClient
{
    public UsersClient(IApiClient apiClient)
        : base(apiClient)
    {
    }

    public async Task<HttpResponseMessage> CreateUserAsync(
        UsersRequest user,
        CancellationToken cancellationToken = default)
    {
        return await PostAsync(
            "users",
            user,
            cancellationToken);
    }

    public async Task<HttpResponseMessage> GetUserAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await GetAsync(
            $"users/{userId}",
            cancellationToken);
    }
    public async Task<HttpResponseMessage> GetAllUsersAsync(
        CancellationToken cancellationToken = default)
    {
        return await GetAsync(
            "users",
            cancellationToken);
    }

    public async Task<HttpResponseMessage> UpdateUserAsync(
        int userId,
        UsersRequest user,
        CancellationToken cancellationToken = default)
    {
        return await PutAsync(
            $"users/{userId}",
            user,
            cancellationToken);
    }

    public async Task<HttpResponseMessage> DeleteUserAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await DeleteAsync(
            $"users/{userId}",
            cancellationToken);
    }


}