using ApiTesting.Clients;
using ApiTesting.Fixtures;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace ApiTesting.Tests;

public class ApiTestFixtureTests : IClassFixture<ApiTestFixture>
{
    private readonly ApiTestFixture _fixture;

    public ApiTestFixtureTests(ApiTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void SeparateScopes_ResolveIndependentApiClients()
    {
        using var firstScope = _fixture.CreateScope();
        using var secondScope = _fixture.CreateScope();

        var firstClient = firstScope.ServiceProvider
            .GetRequiredService<IApiClient>();
        var secondClient = secondScope.ServiceProvider
            .GetRequiredService<IApiClient>();

        firstClient.Should().NotBeSameAs(secondClient);
    }
}
