using System.Net;
using System.Net.Http.Json;
using ApiTesting.Clients;
using ApiTesting.Fixtures;
using ApiTesting.Helpers;
using ApiTesting.Models;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Xunit.Abstractions;

namespace ApiTesting.Tests;

public class UsersTest : IClassFixture<ApiTestFixture>, IDisposable

{
    private readonly IServiceScope _scope;
    private readonly UsersClient _userClient;
    private readonly TokenManager _tokenManager;
    private readonly ITestOutputHelper _helper;

    public UsersTest(ApiTestFixture fixture, ITestOutputHelper helper)
    {
        _scope = fixture.CreateScope();

        var services = _scope.ServiceProvider;
        _userClient = services.GetRequiredService<UsersClient>();
        _tokenManager = services.GetRequiredService<TokenManager>();
        _helper = helper;
    }

    [Fact]
    public async Task Users()
    {
        await _tokenManager.GetTokenAsync();

        using var allUsersRes = await _userClient.GetAllUsersAsync();
      //  allUsersRes.StatusCode.Should().Be(HttpStatusCode.Created);

        var users = await allUsersRes.Content.ReadFromJsonAsync<UsersResponse>()
            ?? throw new InvalidOperationException(
                "The users endpoint returned an empty response.");

        users.Data.Should().NotBeEmpty();
        _helper.WriteLine($"Retrieved {users.Data[users.Data.Count-1].FirstName} users.");

        var userBody = new UsersRequest
        {
            FirstName = "Ada",
            LastName = "Lovelace",
            Email = "ada@qalabs.dev",
            Role = "engineer"
        };

        var createAUser = await _userClient.CreateUserAsync(userBody);
        createAUser.StatusCode.Should().Be(HttpStatusCode.Created);

        var getResNew = await createAUser.Content.ReadFromJsonAsync<SingleUserResponse>();
        getResNew?.Data.Should().NotBeNull();

        var userId = getResNew!.Data!.Id;
        userId.Should().BeGreaterThan(0);

        _helper.WriteLine(userId.ToString());

        var getNewUser = await _userClient.GetUserAsync(userId);

    

        _helper.WriteLine(getResNew.Data.FirstName.ToString());

    }

    public void Dispose()
    {
         _scope.Dispose();
    }
}